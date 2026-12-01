/**
 * Lays the starting money out in the stash, in cells that are actually free.
 *
 * Placing it by hand went wrong once in a way worth keeping a tool for: the
 * occupied cells were worked out from each item's top-left corner alone, so
 * four of the five stacks landed under a rifle and the client refused them -
 *
 *   Could not add item item 5449016a4bdc2d6f028b456f (id: alphats000money0001)
 *   to container grid hideout in item 566abbc34bdc2d...
 *
 * - and the player silently started with a tenth of the money, with a pistol
 * displaced for good measure. This uses the server's own stash grid, which
 * knows an item's width, height and rotation.
 *
 *   node tools/seed-money.ts [amount]       default 250000
 */

import fs from 'node:fs';
import path from 'node:path';

import cfg from '../src/config.ts';
import * as data from '../src/data.ts';
import { stashGrid, findFreeSlot, genId } from '../src/inventory.ts';
import type { Inventory, InventoryItem, ProfileDocument } from '../src/types.ts';

const ROUBLES = '5449016a4bdc2d6f028b456f';
const AMOUNT = Number(process.argv[2] ?? 250000);

function stackMax(): number {
	return Number(data.item(ROUBLES)?._props?.StackMaxSize ?? 50000);
}

function seed(file: string, label: string): void {
	if (!fs.existsSync(file)) {
		console.log(`${label}: not there, skipped`);
		return;
	}
	const doc = JSON.parse(fs.readFileSync(file, 'utf8')) as ProfileDocument;
	const profile = doc.data[0];
	const inv: Inventory = profile.Inventory;

	const before = inv.items.filter(
		(it) => it._tpl === ROUBLES && it.parentId === inv.stash
	);
	const had = before.reduce((sum, it) => sum + Number(it.upd?.StackObjectsCount ?? 0), 0);
	const gone = new Set(before.map((it) => it._id));
	inv.items = inv.items.filter((it) => !gone.has(it._id));

	const max = stackMax();
	let left = AMOUNT;
	let placed = 0;
	while (left > 0) {
		// Rebuilt each time: the stack just placed takes a cell too.
		const slot = findFreeSlot(stashGrid(inv), 1, 1);
		if (!slot) {
			console.log(`${label}: stash full, ${left} roubles could not be placed`);
			break;
		}
		const amount = Math.min(max, left);
		const item: InventoryItem = {
			_id: genId(),
			_tpl: ROUBLES,
			parentId: inv.stash,
			slotId: 'hideout',
			location: { x: slot.x, y: slot.y, r: 0 },
			upd: { StackObjectsCount: amount }
		};
		inv.items.push(item);
		left -= amount;
		placed++;
	}

	fs.writeFileSync(file, JSON.stringify(doc, null, 2), 'utf8');
	console.log(
		`${label}: ${had.toLocaleString('en-US')} -> ${(AMOUNT - left).toLocaleString('en-US')} RUB in ${placed} stack(s)`
	);
}

seed(path.join(cfg.ROOT, 'data', 'list.json'), 'data/list.json  ');
seed(path.join(cfg.ROOT, 'profiles', 'profile.json'), 'profiles/profile');
