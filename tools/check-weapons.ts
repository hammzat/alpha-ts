/**
 * Which weapons can actually be taken into a raid.
 *
 * `Firearms._E1F2` builds the first-person weapon when the player equips it,
 * and the first thing it does is find one child transform by name and read its
 * position (`EFT/Firearms.cs:123`):
 *
 *     this.m__E004 = _E5BB._E015(this.m__E00B, "shellport");
 *     this.m__E00C = this.m__E004.localPosition;
 *
 * `_E015` returns null when nothing matches, and nothing checks. That transform
 * is where the spent case is spawned and ejected from, scaled by how far it has
 * travelled (`m__E004.localPosition - m__E00C`, used three times further down),
 * with ShellExtractionData for the rest.
 *
 * Of the weapons in this build exactly one prefab has no `shellport`: the
 * MR-43E-1C has `shellport_0001` and `shellport_002` instead, one per barrel,
 * and inconsistently numbered at that. Equipping it throws inside the raid's
 * own start coroutine (EFT.LocalGame+.MoveNext), so the raid stops half-built:
 * the player is in the world with a HUD, and the deploy screen never goes away.
 *
 * This reads the real prefabs rather than trusting that list - run it again
 * after replacing any bundle.
 *
 *     npm run check-weapons
 */

import fs from 'node:fs';

import cfg from '../src/config.ts';
import * as data from '../src/data.ts';
import * as store from '../src/profile.ts';
import { bundlePath, hasName, unpack } from './unbundle.ts';

/** The node Firearms looks up and dereferences without a null check. */
const REQUIRED = 'shellport';
const WEAPON = '5422acb9af1c889c16000029';

interface Template {
	_id: string;
	_name?: string;
	_parent?: string;
	_type?: string;
	_props?: { Prefab?: { path?: string } };
}

function isWeapon(templates: Map<string, Template>, id: string): boolean {
	let node = templates.get(id);
	for (let depth = 0; depth < 12 && node; depth++) {
		if (node._id === WEAPON) return true;
		node = node._parent ? templates.get(node._parent) : undefined;
	}
	return false;
}

function main(): void {
	if (!cfg.clientDir) {
		console.error('error: set "clientDir" in config.json to the folder holding the game');
		process.exit(1);
	}

	const templates = data.items() as unknown as Map<string, Template>;
	const broken: Array<{ name: string; id: string }> = [];
	let checked = 0;

	for (const [id, template] of templates) {
		if (template._type !== 'Item' || !isWeapon(templates, id)) continue;
		const relative = template._props?.Prefab?.path;
		const name = template._name ?? id;
		if (!relative) {
			console.log(`?  ${name.padEnd(34)} no prefab path in the template`);
			continue;
		}
		const file = bundlePath(relative);
		if (!fs.existsSync(file)) {
			console.log(`?  ${name.padEnd(34)} bundle missing: ${relative}`);
			continue;
		}
		try {
			const { data: bytes } = unpack(file);
			checked++;
			if (hasName(bytes, REQUIRED)) {
				console.log(`ok ${name.padEnd(34)} ${id}`);
			} else {
				broken.push({ name, id });
				console.log(`NO ${name.padEnd(34)} ${id}  - no "${REQUIRED}" node`);
			}
		} catch (err) {
			console.log(`?  ${name.padEnd(34)} ${(err as Error).message}`);
		}
	}

	console.log('');
	if (!broken.length) {
		console.log(`all ${checked} weapons carry a "${REQUIRED}" node`);
	} else {
		console.log(
			`${broken.length} of ${checked} weapons have no "${REQUIRED}" node and crash the raid's`
		);
		console.log('start coroutine when equipped - the deploy screen then never goes away:');
		for (const w of broken) console.log(`  ${w.name}  ${w.id}`);
	}

	if (store.created()) {
		const held = store
			.inventory()
			.items.find((it) => it.slotId === 'FirstPrimaryWeapon' || it.slotId === 'SecondPrimaryWeapon' || it.slotId === 'Holster');
		if (held) {
			const bad = broken.find((w) => w.id === held._tpl);
			const name = templates.get(held._tpl)?._name ?? held._tpl;
			console.log('');
			console.log(
				bad
					? `the character is carrying ${name}, which is one of them - equip something else`
					: `the character is carrying ${name}, which is fine`
			);
		}
	}
}

main();
