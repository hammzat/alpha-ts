'use strict';

const fs = require('fs');
const path = require('path');
const cfg = require('./config');

const DATA_DIR = path.join(cfg.ROOT, 'data');

const parsed = new Map();
const minified = new Map();

function resolve(rel) {
	const file = path.resolve(DATA_DIR, rel);
	// Nothing outside data/ may ever be served, whatever the URL contained.
	if (file !== DATA_DIR && !file.startsWith(DATA_DIR + path.sep)) {
		throw new Error(`refusing to read outside data/: ${rel}`);
	}
	return file;
}

/** Parsed JSON, cached. */
function json(rel) {
	const file = resolve(rel);
	if (!parsed.has(file)) {
		parsed.set(file, JSON.parse(fs.readFileSync(file, 'utf8')));
	}
	return parsed.get(file);
}

/** Minified JSON text, cached — what actually goes on the wire. */
function raw(rel) {
	const file = resolve(rel);
	if (!minified.has(file)) {
		minified.set(file, JSON.stringify(json(rel)));
	}
	return minified.get(file);
}

function exists(rel) {
	try {
		return fs.existsSync(resolve(rel));
	} catch (err) {
		return false;
	}
}

/** A URL segment turned into a safe bare filename. */
function safeName(segment) {
	return String(segment).replace(/[^a-zA-Z0-9_]/g, '');
}

let itemIndex = null;

/** tpl id -> item template, built once from items.json. */
function items() {
	if (!itemIndex) {
		itemIndex = new Map(Object.entries(json('items.json').data));
	}
	return itemIndex;
}

function item(tpl) {
	return items().get(tpl) || null;
}

function reload() {
	parsed.clear();
	minified.clear();
	itemIndex = null;
}

module.exports = { DATA_DIR, json, raw, exists, safeName, items, item, reload };
