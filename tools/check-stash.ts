/**
 * Checks that nothing in the stash overlaps anything else or hangs off the
 * edge. The client simply refuses an item it cannot place -
 *
 *   Could not add item item <tpl> (id: <id>) to container grid hideout
 *
 * - and says so only in its own log, so a bad layout looks like items that
 * quietly are not there. That is exactly how the starting money went wrong:
 * four of five stacks were written under a rifle because the cells they
 * needed had been worked out from top-left corners alone.
 *
 * Uses the server's own sizeOf, so an item's width, height, rotation and the
 * attachments that make it wider are all accounted for.
 *
 *   node tools/check-stash.ts [path to a profile json]
 */

import fs from 'node:fs';
import path from 'node:path';

import cfg from '../src/config.ts';
import * as stash from '../src/stash.ts';
import { sizeOf } from '../src/inventory.ts';
import type { ItemLocation, ProfileDocument } from '../src/types.ts';

function isRotated(loc: ItemLocation): boolean {
	const r = loc.r ?? loc.rotation;
	return r === 1 || r === 'Vertical';
}

function check(file: string, label: string): number {
	if (!fs.existsSync(file)) {
		console.log(`${label}: not there, skipped`);
		return 0;
	}
	const doc = JSON.parse(fs.readFileSync(file, 'utf8')) as ProfileDocument;
	const inv = doc.data[0].Inventory;
	// The real grid, off the stash item's template - which is what the client
	// renders, and is 10x20 on the shipped profile, not the 10x66 config.json
	// used to claim.
	const { width, height } = stash.size(inv);

	const owner: Array<Array<string | null>> = Array.from({ length: height }, () =>
		new Array<string | null>(width).fill(null)
	);
	const problems: string[] = [];

	for (const it of inv.items) {
		if (it.parentId !== inv.stash || !it.location || typeof it.location !== 'object') continue;
		const size = sizeOf(it._tpl, it._id, inv.items);
		if (!size) {
			problems.push(`${it._id} (${it._tpl}): no size, template missing?`);
			continue;
		}
		const cell = it.location as ItemLocation;
		const rotated = isRotated(cell);
		const w = rotated ? size.height : size.width;
		const h = rotated ? size.width : size.height;
		const x0 = cell.x | 0;
		const y0 = cell.y | 0;

		if (x0 < 0 || y0 < 0 || x0 + w > width || y0 + h > height) {
			problems.push(`${it._id} (${it._tpl}): ${w}x${h} at ${x0},${y0} runs off the ${width}x${height} stash`);
			continue;
		}
		for (let y = y0; y < y0 + h; y++) {
			for (let x = x0; x < x0 + w; x++) {
				const taken = owner[y][x];
				if (taken && taken !== it._id) {
					problems.push(`${it._id} (${it._tpl}) overlaps ${taken} at ${x},${y}`);
				}
				owner[y][x] = it._id;
			}
		}
	}

	const placed = inv.items.filter(
		(it) => it.parentId === inv.stash && it.location && typeof it.location === 'object'
	).length;

	if (problems.length) {
		console.log(`FAIL  ${label}: ${problems.length} problem(s) among ${placed} items`);
		for (const p of problems) console.log(`        ${p}`);
	} else {
		console.log(`ok    ${label}: ${placed} items, none overlapping, none off the edge`);
	}
	return problems.length;
}

const target = process.argv[2];
let bad = 0;
if (target) {
	bad += check(target, path.basename(target));
} else {
	bad += check(path.join(cfg.ROOT, 'data', 'list.json'), 'data/list.json');
	bad += check(path.join(cfg.ROOT, 'profiles', 'profile.json'), 'profiles/profile.json');
}
process.exit(bad ? 1 : 0);
