import fs from 'node:fs';
import path from 'node:path';

import cfg from './config.ts';
import type { Envelope, ItemTemplate } from './types.ts';

export const DATA_DIR = path.join(cfg.ROOT, 'data');

const parsed = new Map<string, unknown>();
const minified = new Map<string, string>();

function resolve(rel: string): string {
	const file = path.resolve(DATA_DIR, rel);
	// Nothing outside data/ may ever be served, whatever the URL contained.
	if (file !== DATA_DIR && !file.startsWith(DATA_DIR + path.sep)) {
		throw new Error(`refusing to read outside data/: ${rel}`);
	}
	return file;
}

/** Parsed JSON, cached. */
export function json<T = any>(rel: string): T {
	const file = resolve(rel);
	if (!parsed.has(file)) {
		parsed.set(file, JSON.parse(fs.readFileSync(file, 'utf8')));
	}
	return parsed.get(file) as T;
}

/** Minified JSON text, cached - what actually goes on the wire. */
export function raw(rel: string): string {
	const file = resolve(rel);
	if (!minified.has(file)) {
		minified.set(file, JSON.stringify(json(rel)));
	}
	return minified.get(file)!;
}

export function exists(rel: string): boolean {
	try {
		return fs.existsSync(resolve(rel));
	} catch {
		return false;
	}
}

/** A URL segment turned into a safe bare filename. */
export function safeName(segment: unknown): string {
	return String(segment).replace(/[^a-zA-Z0-9_]/g, '');
}

let itemIndex: Map<string, ItemTemplate> | null = null;

/** tpl id -> item template, built once from items.json. */
export function items(): Map<string, ItemTemplate> {
	if (!itemIndex) {
		const doc = json<Envelope<Record<string, ItemTemplate>>>('items.json');
		itemIndex = new Map(Object.entries(doc.data));
	}
	return itemIndex;
}

export function item(tpl: string): ItemTemplate | null {
	return items().get(tpl) ?? null;
}

export function reload(): void {
	parsed.clear();
	minified.clear();
	itemIndex = null;
}
