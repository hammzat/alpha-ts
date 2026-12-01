'use strict';

/**
 * Every item template points at an asset bundle through _props.Prefab.path.
 * EmuTarkov's dataset is newer than this client, so a few templates reference
 * bundles the build never shipped. That is not cosmetic: the raid loader reads
 * them with File.ReadAllBytes inside a coroutine (EasyAssets.Update), and one
 * missing file kills the coroutine - loading stops dead at "Loading game
 * files 100%".
 *
 *   node tools/check-bundles.js            report only
 *   node tools/check-bundles.js --prune    drop the broken templates
 *
 * --prune rewrites items.json, every assort and price list, and the handbook,
 * keeping a one-time .bak of each file it touches.
 */

const fs = require('fs');
const path = require('path');

const cfg = require(path.join(__dirname, '..', 'src', 'config'));

const DATA_DIR = path.join(cfg.ROOT, 'data');
const PRUNE = process.argv.includes('--prune');

function bundleRoot() {
	return path.join(cfg.clientDir, 'Escape from Tarkov Alpha_Data', 'StreamingAssets', 'Windows');
}

function readJson(file) {
	return JSON.parse(fs.readFileSync(file, 'utf8'));
}

function writeJson(file, doc) {
	const backup = `${file}.bak`;
	if (!fs.existsSync(backup)) fs.copyFileSync(file, backup);
	fs.writeFileSync(file, JSON.stringify(doc, null, 2), 'utf8');
}

function listJson(dir) {
	const full = path.join(DATA_DIR, dir);
	if (!fs.existsSync(full)) return [];
	return fs.readdirSync(full).filter((f) => f.endsWith('.json')).map((f) => path.join(full, f));
}

function findBroken() {
	const root = bundleRoot();
	if (!fs.existsSync(root)) {
		console.error(`error: client bundles not found at ${root}`);
		console.error('check "clientDir" in config.json');
		process.exit(1);
	}

	const items = readJson(path.join(DATA_DIR, 'items.json')).data;
	const broken = [];
	let ok = 0;
	let noPrefab = 0;

	for (const [id, tpl] of Object.entries(items)) {
		const prefab = tpl._props && tpl._props.Prefab && tpl._props.Prefab.path;
		if (!prefab) { noPrefab++; continue; }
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
function pruneAssort(file, badTpl) {
	const doc = readJson(file);
	const data = doc.data;
	if (!Array.isArray(data.items)) return 0;

	const doomed = new Set(data.items.filter((it) => badTpl.has(it._tpl)).map((it) => it._id));
	let grew = true;
	while (grew) {
		grew = false;
		for (const it of data.items) {
			if (!doomed.has(it._id) && doomed.has(it.parentId)) { doomed.add(it._id); grew = true; }
		}
	}
	if (!doomed.size) return 0;

	data.items = data.items.filter((it) => !doomed.has(it._id));
	for (const key of ['barter_scheme', 'loyal_level_items']) {
		if (data[key] && typeof data[key] === 'object') {
			for (const id of doomed) delete data[key][id];
		}
	}
	writeJson(file, doc);
	return doomed.size;
}

function pruneKeyedByTpl(file, badTpl) {
	const doc = readJson(file);
	const data = doc.data;
	if (!data || typeof data !== 'object' || Array.isArray(data)) return 0;
	let removed = 0;
	for (const id of badTpl) {
		if (Object.prototype.hasOwnProperty.call(data, id)) { delete data[id]; removed++; }
	}
	if (removed) writeJson(file, doc);
	return removed;
}

function pruneHandbook(file, badTpl) {
	const doc = readJson(file);
	if (!doc.data || !Array.isArray(doc.data.Items)) return 0;
	const before = doc.data.Items.length;
	doc.data.Items = doc.data.Items.filter((entry) => !badTpl.has(entry.Id));
	const removed = before - doc.data.Items.length;
	if (removed) writeJson(file, doc);
	return removed;
}

function main() {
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
	const itemsDoc = readJson(itemsFile);
	for (const id of badTpl) delete itemsDoc.data[id];
	writeJson(itemsFile, itemsDoc);
	console.log(`   items.json        -${badTpl.size}`);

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

	console.log('\ndone. originals kept as *.bak next to each file.');
}

main();
