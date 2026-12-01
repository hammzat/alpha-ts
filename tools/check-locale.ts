/**
 * The client names every string it could not localize:
 *
 *   InvalidLocaleOrStringId; id = Woods, locale = En
 *
 * So its own log is an exact to-do list, and this tool turns it into one. It
 * reads output_log.txt, collects those ids, and asks the running server
 * whether each one resolves now - against item/location entries in
 * /client/locale/En and the plain UI strings in /client/menu/locale/En.
 *
 * Ids that can never resolve are reported separately rather than counted as
 * failures: the client composes some lookups out of live numbers
 * ("<color=#949286>current:</color> 94 516"), so the id is different every
 * raid and no table can hold it.
 *
 *   node tools/check-locale.ts [path to output_log.txt]
 */

import fs from 'node:fs';
import path from 'node:path';
import http from 'node:http';
import zlib from 'node:zlib';

import cfg from '../src/config.ts';
import type { Envelope } from '../src/types.ts';

const HOST = cfg.host === '0.0.0.0' ? '127.0.0.1' : cfg.host;

function get(url: string): Promise<string> {
	return new Promise((resolve, reject) => {
		http
			.get({ host: HOST, port: cfg.port, path: url }, (res) => {
				const chunks: Buffer[] = [];
				res.on('data', (c: Buffer) => chunks.push(c));
				res.on('end', () => {
					const raw = Buffer.concat(chunks);
					try {
						resolve(zlib.inflateSync(raw).toString('utf8'));
					} catch {
						resolve(raw.toString('utf8'));
					}
				});
			})
			.on('error', reject);
	});
}

/**
 * A lookup whose id carries a live number can never be a table key. The digit
 * test wants a grouped number such as "14 560" - matching any digit next to a
 * space would also catch ordinary prose like "plant No.16 was rented out".
 */
function isComposed(id: string): boolean {
	return id === '' || /<color=/.test(id) || /\d{1,3}(?:[\u00a0 ]\d{3})+/.test(id);
}

async function main(): Promise<void> {
	const logPath =
		process.argv[2] ??
		(cfg.clientDir
			? path.join(cfg.clientDir, 'Escape from Tarkov Alpha_Data', 'output_log.txt')
			: '');

	if (!logPath || !fs.existsSync(logPath)) {
		console.log(`No client log at ${logPath || '(clientDir not set in config.json)'}`);
		process.exit(1);
	}

	const text = fs.readFileSync(logPath, 'utf8');
	const misses = new Map<string, number>();
	for (const m of text.matchAll(/InvalidLocaleOrStringId; id = (.*?), locale = \w+/g)) {
		const id = m[1];
		misses.set(id, (misses.get(id) ?? 0) + 1);
	}

	if (!misses.size) {
		console.log('The client never failed a lookup in this log.');
		return;
	}

	// Everything the server can answer with, flattened to the ids the client
	// would ask for. Item entries are keyed "node_<tpl>" and asked for as
	// "<tpl> Name"; locations and traders work the same way.
	const locale = JSON.parse(await get('/client/locale/En')) as Envelope<Record<string, Record<string, Record<string, unknown>>>>;
	const menu = JSON.parse(await get('/client/menu/locale/En')) as Envelope<Record<string, unknown>>;

	// Both documents have the same shape: data -> table -> id -> entry, where
	// an entry is either a string (the menu table) or an object of fields
	// (items, locations, traders). The menu strings sit nested under "menu",
	// exactly as EmuTarkov served them, which is the shape the login screen
	// works with - so the same walk has to handle both.
	const known = new Set<string>();
	const collect = (doc: { data?: Record<string, unknown> }): void => {
		for (const table of Object.values(doc.data ?? {})) {
			if (!table || typeof table !== 'object') continue;
			for (const [key, entry] of Object.entries(table as Record<string, unknown>)) {
				const bare = key.startsWith('node_') ? key.slice(5) : key;
				known.add(bare);
				if (entry && typeof entry === 'object') {
					for (const field of Object.keys(entry)) known.add(`${bare} ${field}`);
				}
			}
		}
	};
	collect(locale);
	collect(menu);

	const unresolved: Array<[string, number]> = [];
	const composed: Array<[string, number]> = [];
	let resolved = 0;

	for (const [id, count] of [...misses].sort((a, b) => b[1] - a[1])) {
		if (known.has(id)) resolved += count;
		else if (isComposed(id)) composed.push([id, count]);
		else unresolved.push([id, count]);
	}

	console.log(`${path.basename(logPath)}: ${misses.size} distinct ids the client could not localize\n`);
	console.log(`resolved since      : ${resolved} lookups now answer`);
	console.log(`cannot ever resolve : ${composed.length} ids built from live numbers`);
	console.log(`still missing       : ${unresolved.length}\n`);

	if (unresolved.length) {
		console.log('Add these:');
		for (const [id, count] of unresolved) console.log(`  ${String(count).padStart(4)}x  ${id}`);
		console.log(
			'\nA log spanning several runs also lists ids that were missing earlier and\n' +
				'have since been fixed by removing whatever asked for them - the six\n' +
				'ItemTrader_N placeholders, for one. Delete the log and play once for a\n' +
				'list with nothing stale in it.'
		);
	}
	if (composed.length) {
		console.log('\nComposed at runtime, listed for completeness:');
		for (const [id, count] of composed.slice(0, 12)) {
			console.log(`  ${String(count).padStart(4)}x  ${id || '(empty id)'}`);
		}
		if (composed.length > 12) console.log(`  ... and ${composed.length - 12} more`);
	}

	process.exit(unresolved.length ? 1 : 0);
}

main().catch((err) => {
	console.error(err);
	process.exit(1);
});
