import crypto from 'node:crypto';

import cfg from './config.ts';
import * as data from './data.ts';
import * as log from './log.ts';
import * as store from './profile.ts';
import * as economy from './economy.ts';
import * as stash from './stash.ts';
import type { ActionBody, ActionHandler, Envelope, Inventory, InventoryItem, ItemLocation, MovingResult, Note } from './types.ts';

export function genId(): string {
	return crypto.randomBytes(12).toString('hex');
}

function isRotated(loc: InventoryItem['location']): boolean {
	if (!loc || typeof loc !== 'object') return false;
	const cell = loc as ItemLocation;
	return cell.r === 1 || cell.r === 'Vertical' || cell.rotation === 1 || cell.rotation === 'Vertical';
}

export interface Size {
	width: number;
	height: number;
}

/**
 * Footprint of an item including the extra size its attachments add
 * (a long barrel or a stock makes a weapon occupy more cells).
 */
export function sizeOf(tpl: string, id: string, items: InventoryItem[]): Size | null {
	const base = data.item(tpl);
	if (!base || !base._props) {
		log.warn(`sizeOf: unknown template ${tpl}`);
		return null;
	}
	let left = 0;
	let right = 0;
	let up = 0;
	let down = 0;
	const queue: string[] = [id];
	const visited = new Set<string>();
	while (queue.length) {
		const parent = queue.shift()!;
		if (visited.has(parent)) continue;
		visited.add(parent);
		let l = 0;
		let r = 0;
		let u = 0;
		let d = 0;
		for (const it of items) {
			if (it.parentId !== parent) continue;
			queue.push(it._id);
			const childTpl = data.item(it._tpl);
			if (!childTpl || !childTpl._props) {
				log.warn(`sizeOf: unknown child template ${it._tpl}`);
				continue;
			}
			const p = childTpl._props;
			l = Math.max(l, p.ExtraSizeLeft ?? 0);
			r = Math.max(r, p.ExtraSizeRight ?? 0);
			u = Math.max(u, p.ExtraSizeUp ?? 0);
			d = Math.max(d, p.ExtraSizeDown ?? 0);
		}
		left += l;
		right += r;
		up += u;
		down += d;
	}
	return {
		width: (base._props.Width ?? 1) + left + right,
		height: (base._props.Height ?? 1) + up + down
	};
}

/** Occupancy map of the stash: 1 = taken. */
/**
 * Which cells of the stash are taken. Takes an inventory so a tool can lay
 * items out in a profile that is not the live one - the seed in
 * data/list.json, for instance.
 */
export function stashGrid(inv: Inventory = store.inventory()): number[][] {
	// From the stash item's own template, because that is the only size the
	// client knows about - see src/stash.ts.
	const { width, height } = stash.size(inv);
	const grid: number[][] = Array.from({ length: height }, () => new Array<number>(width).fill(0));
	for (const it of inv.items) {
		if (it.parentId !== inv.stash || !it.location || typeof it.location !== 'object') continue;
		const size = sizeOf(it._tpl, it._id, inv.items);
		if (!size) continue;
		const rotated = isRotated(it.location);
		const w = rotated ? size.height : size.width;
		const h = rotated ? size.width : size.height;
		const cell = it.location as ItemLocation;
		const x0 = cell.x | 0;
		const y0 = cell.y | 0;
		for (let y = y0; y < y0 + h; y++) {
			if (y < 0 || y >= height) continue;
			for (let x = x0; x < x0 + w; x++) {
				if (x < 0 || x >= width) continue;
				grid[y][x] = 1;
			}
		}
	}
	return grid;
}

export function findFreeSlot(grid: number[][], w: number, h: number): { x: number; y: number } | null {
	const rows = grid.length;
	const cols = grid[0].length;
	for (let y = 0; y + h <= rows; y++) {
		for (let x = 0; x + w <= cols; x++) {
			let free = true;
			for (let dy = 0; dy < h && free; dy++) {
				for (let dx = 0; dx < w; dx++) {
					if (grid[y + dy][x + dx]) {
						free = false;
						break;
					}
				}
			}
			if (free) return { x, y };
		}
	}
	return null;
}

/**
 * Replaces the loose money in a stash with `amount` roubles, split into as
 * many stacks as it takes and placed only in cells that are genuinely free.
 *
 * Worth a named function because doing it by eye went wrong once: the occupied
 * cells were worked out from each item's top-left corner alone, four of five
 * stacks landed under a rifle, and the client dropped them with
 * "Could not add item ... to container grid hideout" - so the player started
 * with a tenth of the money and a displaced pistol. The grid is rebuilt after
 * every stack, because the stack just placed takes a cell too.
 */
export function layMoney(
	inv: Inventory,
	amount: number
): { placed: number; left: number; had: number } {
	const roubles = economy.ROUBLES;
	const before = inv.items.filter((it) => it._tpl === roubles && it.parentId === inv.stash);
	const had = before.reduce((sum, it) => sum + Number(it.upd?.StackObjectsCount ?? 0), 0);
	const gone = new Set(before.map((it) => it._id));
	inv.items = inv.items.filter((it) => !gone.has(it._id));

	const max = Number(data.item(roubles)?._props?.StackMaxSize ?? 50000);
	let left = amount;
	let placed = 0;
	while (left > 0) {
		const slot = findFreeSlot(stashGrid(inv), 1, 1);
		if (!slot) break;
		const stack = Math.min(max, left);
		inv.items.push({
			_id: genId(),
			_tpl: roubles,
			parentId: inv.stash,
			slotId: 'hideout',
			location: { x: slot.x, y: slot.y, r: 0 },
			upd: { StackObjectsCount: stack }
		});
		left -= stack;
		placed++;
	}
	return { placed, left, had };
}

function findItem(items: InventoryItem[], id: string | undefined): InventoryItem | null {
	return items.find((it) => it._id === id) ?? null;
}

/** An item plus everything nested inside it. */
function withDescendants(items: InventoryItem[], rootId: string): Set<string> {
	const ids = new Set<string>([rootId]);
	let grew = true;
	while (grew) {
		grew = false;
		for (const it of items) {
			if (!ids.has(it._id) && it.parentId !== undefined && ids.has(it.parentId)) {
				ids.add(it._id);
				grew = true;
			}
		}
	}
	return ids;
}

/** profile.Notes.Notes, created if the profile has never held a note. */
function noteList(): Note[] {
	const profile = store.profile();
	if (!profile.Notes || typeof profile.Notes !== 'object') profile.Notes = { Notes: [] };
	if (!Array.isArray(profile.Notes.Notes)) profile.Notes.Notes = [];
	return profile.Notes.Notes;
}

const actions: Record<string, ActionHandler> = {
	Move(body) {
		const item = findItem(store.inventory().items, body.item);
		if (!item || !body.to) return false;
		item.parentId = body.to.id;
		item.slotId = body.to.container;
		if (body.to.location) {
			item.location = body.to.location;
		} else if (item.location) {
			delete item.location;
		}
		return true;
	},

	Remove(body, out) {
		const inv = store.inventory();
		if (!body.item) return false;
		const doomed = withDescendants(inv.items, body.item);
		if (!doomed.size) return false;
		for (const id of doomed) out.data.items.del.push({ _id: id });
		inv.items = inv.items.filter((it) => !doomed.has(it._id));
		return true;
	},

	Split(body, out) {
		const items = store.inventory().items;
		const source = findItem(items, body.item);
		if (!source || !body.container) return false;
		source.upd = source.upd ?? {};
		const have = source.upd.StackObjectsCount ?? 1;
		const take = Math.min(body.count ?? 1, have);
		source.upd.StackObjectsCount = have - take;

		const fresh: InventoryItem = {
			_id: genId(),
			_tpl: source._tpl,
			parentId: body.container.id,
			slotId: body.container.container,
			location: body.container.location,
			upd: { StackObjectsCount: take }
		};
		items.push(fresh);
		out.data.items.new.push(fresh);
		return true;
	},

	Merge(body, out) {
		const inv = store.inventory();
		const target = findItem(inv.items, body.with);
		const source = findItem(inv.items, body.item);
		if (!target || !source) return false;
		target.upd = target.upd ?? {};
		const a = target.upd.StackObjectsCount ?? 1;
		const b = source.upd?.StackObjectsCount ?? 1;
		target.upd.StackObjectsCount = a + b;
		out.data.items.del.push({ _id: source._id });
		inv.items = inv.items.filter((it) => it._id !== source._id);
		return true;
	},

	Fold(body) {
		const item = findItem(store.inventory().items, body.item);
		if (!item) return false;
		item.upd = item.upd ?? {};
		item.upd.Foldable = { Folded: Boolean(body.value) };
		return true;
	},

	Toggle(body) {
		const item = findItem(store.inventory().items, body.item);
		if (!item) return false;
		item.upd = item.upd ?? {};
		item.upd.Togglable = { On: Boolean(body.value) };
		return true;
	},

	Examine(body) {
		const profile = store.profile();
		const item = findItem(store.inventory().items, body.item);
		const tpl = item ? item._tpl : body.item;
		if (!tpl) return false;
		profile.Encyclopedia = profile.Encyclopedia ?? {};
		profile.Encyclopedia[tpl] = true;
		return true;
	},

	QuestAccept(body) {
		const profile = store.profile();
		profile.Quests = profile.Quests ?? [];
		// status: 1 unaccepted, 2 accepted, 3 failed, 4 completed
		profile.Quests.push({
			qid: String(body.qid),
			startTime: Math.floor(Date.now() / 1000),
			status: 2
		});
		return true;
	},

	/**
	 * Notes sit at profile.Notes.Notes - a holder object wrapped around the
	 * list, not a bare array. The client sends
	 *   {"Action":"AddNote","note":{"Time":<unix>,"Text":"..."}}
	 * and addresses an existing note by its index in that list for the other
	 * two actions.
	 */
	AddNote(body) {
		const list = noteList();
		const note = body.note ?? {};
		list.push({
			Time: Number(note.Time) || Math.floor(Date.now() / 1000),
			Text: String(note.Text ?? '')
		});
		return true;
	},

	EditNote(body) {
		const list = noteList();
		const i = Number(body.index);
		if (!Number.isInteger(i) || i < 0 || i >= list.length) {
			log.warn(`EditNote: no note at index ${body.index}`);
			return false;
		}
		const note = body.note ?? {};
		list[i] = {
			Time: Number(note.Time) || list[i].Time,
			Text: String(note.Text ?? list[i].Text)
		};
		return true;
	},

	DeleteNote(body) {
		const list = noteList();
		const i = Number(body.index);
		if (!Number.isInteger(i) || i < 0 || i >= list.length) {
			log.warn(`DeleteNote: no note at index ${body.index}`);
			return false;
		}
		list.splice(i, 1);
		return true;
	},

	/**
	 * Buying and selling, with the money actually moving - EmuTarkov took
	 * none, and priced every single offer at one rouble. Prices come from the
	 * client's own data; see src/economy.ts.
	 *
	 * The order matters: find the room first, then take the money, then place
	 * the goods. Charging for something that will not fit would be worse than
	 * refusing it.
	 */
	TradingConfirm(body, out) {
		if (body.type === 'sell_to_trader') {
			const inv = store.inventory();
			const sold = findItem(inv.items, body.item_id);
			if (!sold) {
				log.warn(`sell_to_trader: no item ${body.item_id}`);
				return false;
			}

			// Attachments go with it, and each adds to the price.
			const bundle = withDescendants(inv.items, sold._id);
			let paid = 0;
			for (const it of inv.items) {
				if (!bundle.has(it._id)) continue;
				const stack = Number(it.upd?.StackObjectsCount ?? 1);
				paid += economy.sellPrice(it._tpl) * Math.max(1, stack);
			}

			if (actions.Remove({ Action: 'Remove', item: sold._id }, out) === false) return false;

			const money = economy.give(
				paid,
				() => findFreeSlot(stashGrid(), 1, 1),
				genId
			);
			if (!money) {
				log.warn('sell_to_trader: nowhere to put the money');
				out.data.badRequest.push({ index: 0, err: 1, errmsg: 'No room in stash' });
				return false;
			}
			for (const it of money.changed) out.data.items.change.push(it);
			log.info(`sold ${sold._tpl} for ${economy.format(paid)}`);
			return true;
		}

		if (body.type !== 'buy_from_trader') {
			log.unhandledAction(`TradingConfirm/${body.type}`, body);
			return false;
		}

		const file = `assort/${data.safeName(body.tid)}.json`;
		if (!data.exists(file)) {
			log.warn(`TradingConfirm: no assort file for trader ${body.tid}`);
			return false;
		}
		const assort = data.json<Envelope<{ items: InventoryItem[] }>>(file).data.items;
		const offer = assort.find((it) => it._id === body.item_id);
		if (!offer) {
			log.warn(`TradingConfirm: offer ${body.item_id} not sold by ${body.tid}`);
			return false;
		}

		const size = sizeOf(offer._tpl, offer._id, assort);
		if (!size) return false;
		const slot = findFreeSlot(stashGrid(), size.width, size.height);
		if (!slot) {
			log.warn('TradingConfirm: no room left in stash');
			out.data.badRequest.push({ index: 0, err: 1, errmsg: 'No room in stash' });
			return false;
		}

		const count = body.count ?? 1;
		const cost = economy.offerCost(offer._id, assort, count);
		const money = economy.take(cost);
		if (!money) {
			log.warn(`buy_from_trader: ${economy.format(cost)} needed, ${economy.format(economy.balance())} on hand`);
			out.data.badRequest.push({ index: 0, err: 1, errmsg: 'Not enough roubles' });
			return false;
		}
		for (const it of money.changed) out.data.items.change.push(it);
		for (const id of money.removed) out.data.items.del.push({ _id: id });

		const inv = store.inventory();
		const root: InventoryItem = {
			_id: genId(),
			_tpl: offer._tpl,
			parentId: inv.stash,
			slotId: 'hideout',
			location: { x: slot.x, y: slot.y, r: 0 },
			upd: { StackObjectsCount: count }
		};
		inv.items.push(root);
		out.data.items.new.push(root);

		// Attachments come along, each keeping its own slot.
		const queue: Array<[string, string]> = [[offer._id, root._id]];
		while (queue.length) {
			const [assortParent, ownParent] = queue.shift()!;
			for (const child of assort) {
				if (child.parentId !== assortParent) continue;
				const copy: InventoryItem = {
					_id: genId(),
					_tpl: child._tpl,
					parentId: ownParent,
					slotId: child.slotId
				};
				if (child.location) copy.location = child.location;
				if (child.upd) copy.upd = structuredClone(child.upd);
				inv.items.push(copy);
				out.data.items.new.push(copy);
				queue.push([child._id, copy._id]);
			}
		}
		log.info(`bought ${offer._tpl} x${count} for ${economy.format(cost)}, ${economy.format(economy.balance())} left`);
		return true;
	}
};

function emptyResult(): MovingResult {
	return {
		err: 0,
		errmsg: null,
		data: {
			items: { new: [], change: [], del: [] },
			badRequest: [],
			quests: [],
			ragFairOffers: []
		}
	};
}

/** Runs a /client/game/profile/items/moving batch, persisting once at the end. */
export function apply(requests: ActionBody[] | null | undefined): MovingResult {
	const out = emptyResult();
	let dirty = false;
	for (const body of requests ?? []) {
		const action = body?.Action;
		const handler = action && Object.prototype.hasOwnProperty.call(actions, action)
			? actions[action]
			: null;
		if (!handler) {
			log.unhandledAction(String(action), body);
			continue;
		}
		try {
			if (handler(body, out) !== false) dirty = true;
		} catch (err) {
			log.error(`inventory action ${action} failed: ${(err as Error).stack}`);
			out.data.badRequest.push({ index: 0, err: 1, errmsg: String((err as Error).message) });
		}
	}
	if (dirty) store.save();
	return out;
}
