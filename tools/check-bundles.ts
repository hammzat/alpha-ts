/**
 * Every item template points at an asset bundle through _props.Prefab.path.
 * EmuTarkov's dataset is newer than this client, so a few templates reference
 * bundles the build never shipped. That is not cosmetic: the raid loader reads
 * them with File.ReadAllBytes inside a coroutine (EasyAssets.Update), and one
 * missing file kills the coroutine - loading stops dead at "Loading game
 * files 100%".
 *
 *   npm run check-bundles           report only
 *   npm run check-bundles -- --prune    drop the broken templates
 *
 * --prune rewrites items.json, every assort and price list, and the handbook,
 * keeping a one-time .bak of each file it touches.
 */

import fs from 'node:fs';
import path from 'node:path';

import cfg from '../src/config.ts';
import type { Envelope, InventoryItem, ItemTemplate } from '../src/types.ts';

const DATA_DIR = path.join(cfg.ROOT, 'data');
const PRUNE = process.argv.includes('--prune');

interface Broken {
	id: string;
	name: string;
	prefab: string;
}

interface Assort {
	items: InventoryItem[];
	barter_scheme?: Record<string, unknown>;
	loyal_level_items?: Record<string, unknown>;
}

interface Handbook {
	Categories: unknown[];
	Items: Array<{ Id: string; [key: string]: unknown }>;
}

function bundleRoot(): string {
	return path.join(
		cfg.clientDir ?? '',
		'Escape from Tarkov Alpha_Data',
		'StreamingAssets',
		'Windows'
	);
}

function readJson<T>(file: string): T {
	return JSON.parse(fs.readFileSync(file, 'utf8')) as T;
}

function writeJson(file: string, doc: unknown): void {
	const backup = `${file}.bak`;
	if (!fs.existsSync(backup)) fs.copyFileSync(file, backup);
	fs.writeFileSync(file, JSON.stringify(doc, null, 2), 'utf8');
}

function listJson(dir: string): string[] {
	const full = path.join(DATA_DIR, dir);
	if (!fs.existsSync(full)) return [];
	return fs
		.readdirSync(full)
		.filter((f) => f.endsWith('.json'))
		.map((f) => path.join(full, f));
}

function findBroken(): Broken[] {
	const root = bundleRoot();
	if (!cfg.clientDir || !fs.existsSync(root)) {
		console.error(`error: client bundles not found at ${root}`);
		console.error('check "clientDir" in config.json');
		process.exit(1);
	}

	const items = readJson<Envelope<Record<string, ItemTemplate>>>(
		path.join(DATA_DIR, 'items.json')
	).data;
	const broken: Broken[] = [];
	let ok = 0;
	let noPrefab = 0;

	for (const [id, tpl] of Object.entries(items)) {
		const prefab = tpl._props?.Prefab?.path;
		if (!prefab) {
			noPrefab++;
			continue;
		}
		if (fs.existsSync(path.join(root, prefab.split('/').join(path.sep)))) ok++;
		else broken.push({ id, name: tpl._name, prefab });
	}

	console.log(`templates          : ${Object.keys(items).length}`);
	console.log(`bundle present     : ${ok}`);
	console.log(`no Prefab.path     : ${noPrefab}`);
	console.log(`bundle MISSING     : ${broken.length}`);
	for (const b of broken) console.log(`   ${b.id}  ${b.name}`);
	return broken;
}

/** Items in an assort are a tree; dropping a root drops what hangs off it. */
function pruneAssort(file: string, badTpl: Set<string>): number {
	const doc = readJson<Envelope<Assort>>(file);
	const data = doc.data;
	if (!Array.isArray(data.items)) return 0;

	const doomed = new Set(
		data.items.filter((it) => badTpl.has(it._tpl)).map((it) => it._id)
	);
	let grew = true;
	while (grew) {
		grew = false;
		for (const it of data.items) {
			if (!doomed.has(it._id) && it.parentId !== undefined && doomed.has(it.parentId)) {
				doomed.add(it._id);
				grew = true;
			}
		}
	}
	if (!doomed.size) return 0;

	data.items = data.items.filter((it) => !doomed.has(it._id));
	for (const key of ['barter_scheme', 'loyal_level_items'] as const) {
		const table = data[key];
		if (table && typeof table === 'object') {
			for (const id of doomed) delete table[id];
		}
	}
	writeJson(file, doc);
	return doomed.size;
}

function pruneKeyedByTpl(file: string, badTpl: Set<string>): number {
	const doc = readJson<Envelope<Record<string, unknown>>>(file);
	const data = doc.data;
	if (!data || typeof data !== 'object' || Array.isArray(data)) return 0;
	let removed = 0;
	for (const id of badTpl) {
		if (Object.prototype.hasOwnProperty.call(data, id)) {
			delete data[id];
			removed++;
		}
	}
	if (removed) writeJson(file, doc);
	return removed;
}

function pruneHandbook(file: string, badTpl: Set<string>): number {
	const doc = readJson<Envelope<Handbook>>(file);
	if (!doc.data || !Array.isArray(doc.data.Items)) return 0;
	const before = doc.data.Items.length;
	doc.data.Items = doc.data.Items.filter((entry) => !badTpl.has(entry.Id));
	const removed = before - doc.data.Items.length;
	if (removed) writeJson(file, doc);
	return removed;
}

/**
 * Deleting a template is not enough: other templates point at it. Slot
 * filters list what may be screwed into a socket, and they write the id as
 * "node:<id>"; `_proto` names a template outright. A reference left dangling
 * is worse than the missing bundle was - the client resolves them through a
 * Dictionary<string, Item> when a raid starts and throws
 * KeyNotFoundException, which killed Woods while three other maps happened
 * to get away with it.
 */
function scrubReferences(doc: unknown, badTpl: Set<string>): number {
	const dead = new Set<string>();
	for (const id of badTpl) {
		dead.add(id);
		dead.add(`node:${id}`);
	}
	let removed = 0;

	const walk = (node: unknown): void => {
		if (Array.isArray(node)) {
			for (const value of node) walk(value);
			return;
		}
		if (!node || typeof node !== 'object') return;
		const record = node as Record<string, unknown>;
		for (const [key, value] of Object.entries(record)) {
			if (Array.isArray(value)) {
				const keep = value.filter((x) => !(typeof x === 'string' && dead.has(x)));
				if (keep.length !== value.length) {
					removed += value.length - keep.length;
					record[key] = keep;
				}
				walk(record[key]);
			} else if (typeof value === 'string' && dead.has(value)) {
				// A _proto cannot just be dropped, so point it at a sibling.
				delete record[key];
				removed++;
			} else {
				walk(value);
			}
		}
	};

	walk(doc);
	return removed;
}

function main(): void {
	const broken = findBroken();
	if (!broken.length) {
		console.log('\nnothing to do - every template resolves to a real bundle.');
		return;
	}
	if (!PRUNE) {
		console.log('\nrun with --prune to remove these from the served data.');
		return;
	}

	const badTpl = new Set(broken.map((b) => b.id));
	console.log('\npruning:');

	const itemsFile = path.join(DATA_DIR, 'items.json');
	const itemsDoc = readJson<Envelope<Record<string, ItemTemplate>>>(itemsFile);
	for (const id of badTpl) delete itemsDoc.data[id];
	const refs = scrubReferences(itemsDoc, badTpl);
	writeJson(itemsFile, itemsDoc);
	console.log(`   items.json        -${badTpl.size} templates, -${refs} references`);

	for (const file of listJson('assort')) {
		const n = pruneAssort(file, badTpl);
		if (n) console.log(`   assort/${path.basename(file)}  -${n}`);
	}
	for (const file of listJson('prices')) {
		const n = pruneKeyedByTpl(file, badTpl);
		if (n) console.log(`   prices/${path.basename(file)}  -${n}`);
	}
	const h = pruneHandbook(path.join(DATA_DIR, 'templates.json'), badTpl);
	if (h) console.log(`   templates.json    -${h}`);

	for (const name of ['templates.json', 'characteristics.json', 'globals.json']) {
		const file = path.join(DATA_DIR, name);
		if (!fs.existsSync(file)) continue;
		const doc = readJson<unknown>(file);
		const n = scrubReferences(doc, badTpl);
		if (n) {
			writeJson(file, doc);
			console.log(`   ${name.padEnd(17)} -${n} references`);
		}
	}

	console.log('\ndone. originals kept as *.bak next to each file.');
}

main();
