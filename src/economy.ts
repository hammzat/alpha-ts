/**
 * Prices and money.
 *
 * EmuTarkov had no economy at all: every barter_scheme entry in every
 * assortment asked for exactly 1 rouble, and the sell prices it shipped were
 * keyed by the item ids of the starting profile, so anything looted in a raid
 * was worth nothing. Buying also never took the money.
 *
 * The prices here come out of the client's own data rather than being
 * invented. Two sources carry one:
 *
 *   _props.CreditsPrice   the trader price - an AK is 18 100
 *   handbook Price        a flea-market style figure, far higher: 212 898
 *                         for the same rifle
 *
 * So CreditsPrice is preferred and the handbook is the fallback. Of the 533
 * templates, 394 carry a CreditsPrice and 396 appear in the handbook; the 100
 * with neither are category nodes ("Knife", "Backpack"), which are never sold.
 *
 * Nothing in data/ is rewritten for this - the assortments are served with
 * their prices filled in on the way out, and what a trader will pay is worked
 * out from the player's actual inventory each time it is asked for.
 */

import * as data from './data.ts';
import * as log from './log.ts';
import * as store from './profile.ts';
import type { Envelope, InventoryItem } from './types.ts';

/** The rouble template. Prices are quoted in these. */
export const ROUBLES = '5449016a4bdc2d6f028b456f';

/**
 * Roubles, dollars and euros. EmuTarkov's assortments offer these for sale,
 * which means Prapor will sell you one rouble for one rouble; they are
 * dropped from what a trader shows.
 */
const CURRENCIES = new Set([ROUBLES, '5696686a4bdc2da3298b456a', '569668774bdc2da2298b4568']);

/** What a trader keeps on a resale, so selling is not a free round trip. */
const SELL_RATE = 0.4;

/** Roubles stack to 50 000 a cell in this build, so a payout may need several. */
function stackMax(): number {
	return Number(data.item(ROUBLES)?._props?.StackMaxSize ?? 50000);
}

interface HandbookEntry {
	Id: string;
	Price?: number;
}

let handbook: Map<string, number> | null = null;

function handbookPrice(tpl: string): number {
	if (!handbook) {
		const doc = data.json<Envelope<{ Items: HandbookEntry[] }>>('templates.json');
		handbook = new Map(doc.data.Items.map((e) => [e.Id, e.Price ?? 0]));
	}
	return handbook.get(tpl) ?? 0;
}

/** What the trader asks for one of these. 0 means it has no price at all. */
export function buyPrice(tpl: string): number {
	const tpl_ = data.item(tpl);
	const credits = Number(tpl_?._props?.CreditsPrice ?? 0);
	if (credits > 0) return Math.round(credits);
	return Math.round(handbookPrice(tpl));
}

/** What the trader pays for one of these. */
export function sellPrice(tpl: string): number {
	const buy = buyPrice(tpl);
	if (buy <= 0) return 0;
	return Math.max(1, Math.round(buy * SELL_RATE));
}

/** The whole cost of an offer, attachments included. */
export function offerCost(offerId: string, assort: InventoryItem[], count: number): number {
	const ids = new Set<string>([offerId]);
	let grew = true;
	while (grew) {
		grew = false;
		for (const it of assort) {
			if (!ids.has(it._id) && it.parentId !== undefined && ids.has(it.parentId)) {
				ids.add(it._id);
				grew = true;
			}
		}
	}
	let total = 0;
	for (const it of assort) {
		if (ids.has(it._id)) total += buyPrice(it._tpl);
	}
	return total * Math.max(1, count);
}

const pricedCache = new Map<string, string>();

/**
 * An assortment with its barter_scheme rewritten to the real asking price,
 * attachments included - a rifle that comes with a scope costs both.
 */
export function pricedAssort(file: string): string {
	const cached = pricedCache.get(file);
	if (cached) return cached;

	const doc = structuredClone(
		data.json<Envelope<{
			items: InventoryItem[];
			barter_scheme?: Record<string, unknown>;
			loyal_level_items?: Record<string, unknown>;
		}>>(file)
	);
	const scheme: Record<string, Array<Array<{ count: number; _tpl: string }>>> = {};
	const dropped = new Set<string>();
	let unpriced = 0;
	let money = 0;

	for (const it of doc.data.items) {
		if (it.parentId !== 'hideout') continue;
		if (CURRENCIES.has(it._tpl)) {
			dropped.add(it._id);
			money++;
			continue;
		}
		const cost = offerCost(it._id, doc.data.items, 1);
		if (cost <= 0) {
			dropped.add(it._id);
			unpriced++;
			continue;
		}
		scheme[it._id] = [[{ count: cost, _tpl: ROUBLES }]];
	}

	// An offer with no price cannot be bought, so it is taken off the shelf
	// rather than left there to be clicked on.
	if (dropped.size) {
		let grew = true;
		while (grew) {
			grew = false;
			for (const it of doc.data.items) {
				if (!dropped.has(it._id) && it.parentId !== undefined && dropped.has(it.parentId)) {
					dropped.add(it._id);
					grew = true;
				}
			}
		}
		doc.data.items = doc.data.items.filter((it) => !dropped.has(it._id));
		for (const table of [doc.data.loyal_level_items]) {
			if (table) for (const id of dropped) delete table[id];
		}
	}

	doc.data.barter_scheme = scheme;
	if (unpriced || money) {
		log.info(`${file}: ${Object.keys(scheme).length} offers priced, ${unpriced} unpriced and ${money} currency removed`);
	}

	const text = JSON.stringify(doc);
	pricedCache.set(file, text);
	return text;
}

/**
 * What every item the player owns is worth, keyed by its own id - which is
 * what the client asks for and why this cannot be a static file: an item
 * carried out of a raid has an id that did not exist when the server started.
 */
export function sellOffers(): Record<string, Array<Array<{ _tpl: string; count: number }>>> {
	const items = store.inventory().items;

	// children[parent] once, instead of rescanning for every item
	const children = new Map<string, InventoryItem[]>();
	for (const it of items) {
		if (it.parentId === undefined) continue;
		const list = children.get(it.parentId);
		if (list) list.push(it);
		else children.set(it.parentId, [it]);
	}

	const value = (it: InventoryItem): number => {
		const stack = Number(it.upd?.StackObjectsCount ?? 1);
		return sellPrice(it._tpl) * Math.max(1, stack);
	};

	const offers: Record<string, Array<Array<{ _tpl: string; count: number }>>> = {};
	for (const it of items) {
		// Selling takes the attachments with it, so the quote has to include
		// them - otherwise the game shows one number and pays another.
		let total = 0;
		const queue: InventoryItem[] = [it];
		while (queue.length) {
			const current = queue.pop()!;
			total += value(current);
			const kids = children.get(current._id);
			if (kids) queue.push(...kids);
		}
		if (total > 0) offers[it._id] = [[{ _tpl: ROUBLES, count: total }]];
	}
	return offers;
}

// ---------------------------------------------------------------------------
// Money
// ---------------------------------------------------------------------------

/** Every rouble stack sitting loose in the stash. */
function roubleStacks(): InventoryItem[] {
	const inv = store.inventory();
	return inv.items.filter((it) => it._tpl === ROUBLES && it.parentId === inv.stash);
}

export function balance(): number {
	return roubleStacks().reduce((sum, it) => sum + Number(it.upd?.StackObjectsCount ?? 1), 0);
}

export interface MoneyChange {
	changed: InventoryItem[];
	removed: string[];
}

/**
 * Takes `amount` roubles out of the stash, emptying stacks in turn. Returns
 * null and touches nothing when the player cannot afford it.
 */
export function take(amount: number): MoneyChange | null {
	if (amount <= 0) return { changed: [], removed: [] };
	if (balance() < amount) return null;

	const inv = store.inventory();
	const changed: InventoryItem[] = [];
	const removed: string[] = [];
	let left = amount;

	for (const stack of roubleStacks()) {
		if (left <= 0) break;
		const have = Number(stack.upd?.StackObjectsCount ?? 1);
		const spend = Math.min(have, left);
		left -= spend;
		if (spend === have) {
			removed.push(stack._id);
		} else {
			stack.upd = stack.upd ?? {};
			stack.upd.StackObjectsCount = have - spend;
			changed.push(stack);
		}
	}

	if (removed.length) {
		const gone = new Set(removed);
		inv.items = inv.items.filter((it) => !gone.has(it._id));
	}
	return { changed, removed };
}

/**
 * Pays `amount` roubles into the stash, topping up a stack that is already
 * there rather than scattering new ones. Returns null when the stash is full
 * and there is nothing to top up.
 */
export function give(
	amount: number,
	freeSlot: () => { x: number; y: number } | null,
	newId: () => string
): MoneyChange | null {
	if (amount <= 0) return { changed: [], removed: [] };

	const max = stackMax();
	const inv = store.inventory();
	const changed: InventoryItem[] = [];
	let left = amount;

	// Top up what is already there before taking another cell.
	for (const stack of roubleStacks()) {
		if (left <= 0) break;
		const have = Number(stack.upd?.StackObjectsCount ?? 1);
		const room = max - have;
		if (room <= 0) continue;
		const add = Math.min(room, left);
		stack.upd = stack.upd ?? {};
		stack.upd.StackObjectsCount = have + add;
		left -= add;
		changed.push(stack);
	}

	while (left > 0) {
		const slot = freeSlot();
		if (!slot) {
			// Partial payment is worse than none: the caller rolls back.
			return null;
		}
		const add = Math.min(max, left);
		const fresh: InventoryItem = {
			_id: newId(),
			_tpl: ROUBLES,
			parentId: inv.stash,
			slotId: 'hideout',
			location: { x: slot.x, y: slot.y, r: 0 },
			upd: { StackObjectsCount: add }
		};
		inv.items.push(fresh);
		changed.push(fresh);
		left -= add;
	}

	return { changed, removed: [] };
}

/** Formatted for a log line, the way the game writes money. */
export function format(amount: number): string {
	return `${amount.toLocaleString('en-US').replace(/,/g, ' ')} RUB`;
}
