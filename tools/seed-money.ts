/**
 * Lays the starting money out in the shipped template and the live save.
 *
 *   node tools/seed-money.ts [amount]       default 250000
 *
 * This writes data/list.json as well, which is the point of it being separate
 * from tools/profile.ts: it changes what a brand new character starts with.
 * To change the money a character already has, use
 *
 *   node tools/profile.ts money <amount>
 *
 * The placement itself lives in src/inventory.ts (layMoney) because doing it
 * by eye went wrong once - four of five stacks landed under a rifle and the
 * client silently dropped them.
 */

import fs from 'node:fs';
import path from 'node:path';

import cfg from '../src/config.ts';
import { layMoney } from '../src/inventory.ts';
import type { ProfileDocument } from '../src/types.ts';

const AMOUNT = Number(process.argv[2] ?? 250000);

function seed(file: string, label: string): void {
	if (!fs.existsSync(file)) {
		console.log(`${label}: not there, skipped`);
		return;
	}
	const doc = JSON.parse(fs.readFileSync(file, 'utf8')) as ProfileDocument;
	const { placed, left, had } = layMoney(doc.data[0].Inventory, AMOUNT);

	fs.writeFileSync(file, JSON.stringify(doc, null, 2), 'utf8');
	console.log(
		`${label}: ${had.toLocaleString('en-US')} -> ${(AMOUNT - left).toLocaleString('en-US')} RUB in ${placed} stack(s)`
	);
	if (left > 0) console.log(`${label}: stash full, ${left.toLocaleString('en-US')} RUB did not fit`);
}

seed(path.join(cfg.ROOT, 'data', 'list.json'), 'data/list.json  ');
seed(path.join(cfg.ROOT, 'profiles', 'profile.json'), 'profiles/profile');
