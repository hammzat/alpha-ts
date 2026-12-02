/**
 * Profile management: what the save is, how to change it, how to get it back.
 *
 *   node tools/profile.ts                       what the live save holds
 *   node tools/profile.ts presets               characters you can start as
 *   node tools/profile.ts new <preset> [...]    start that character
 *   node tools/profile.ts reset                 back to data/list.json
 *   node tools/profile.ts nickname <text>       rename, keep everything else
 *   node tools/profile.ts side usec|bear|savage
 *   node tools/profile.ts money <amount>
 *   node tools/profile.ts editions             the pre-order stash sizes
 *   node tools/profile.ts edition <name>       swap the stash for that one
 *   node tools/profile.ts save <name>           snapshot the live save
 *   node tools/profile.ts load <name>           put a snapshot back
 *   node tools/profile.ts saves                 list snapshots
 *
 * Flags for "new": --nickname <text>, --side <s>, --money <n>, --keep-stash
 * (build the character but keep the stash that is already there).
 *
 * The live save is profiles/profile.json, seeded from data/list.json the first
 * time the server starts. Nothing here writes data/list.json, so "reset" is
 * always available, and the save from before every change is kept as the
 * snapshot "previous" - one wrong command is one "load previous" from undone.
 *
 * The server holds the profile in memory, so every change ends with a call to
 * POST /alpha-ts/reload. The client is handed the profile once at login and
 * never asks again, so the game has to be restarted to see the change.
 */

import fs from 'node:fs';
import http from 'node:http';
import path from 'node:path';

import cfg from '../src/config.ts';
import { layMoney } from '../src/inventory.ts';
import { LOOKS, SIDES, SIDE_NAMES, bundleRoot } from '../src/character.ts';
import * as raid from '../src/raid.ts';
import * as stash from '../src/stash.ts';
import type { Inventory, ProfileDocument } from '../src/types.ts';

const LIVE = path.join(cfg.ROOT, 'profiles', 'profile.json');
const SEED = path.join(cfg.ROOT, 'data', 'list.json');
const SAVES = path.join(cfg.ROOT, 'profiles', 'saves');
const PRESETS = path.join(cfg.ROOT, 'data', 'presets');

const ROUBLES = '5449016a4bdc2d6f028b456f';

interface Preset {
	name?: string;
	description?: string;
	nickname?: string;
	side?: string;
	appearance?: string;
	money?: number;
	/** standard | left-behind | prepare | edge - see `profile.ts editions`. */
	edition?: string;
	customization?: Record<string, { path: string; rcid: string | null }>;
}

function die(message: string): never {
	console.error(message);
	process.exit(1);
}

/** A name safe to use as a file name, without turning "my-save" into "mysave". */
function safe(name: string): string {
	const clean = name.replace(/[^A-Za-z0-9._-]/g, '');
	if (!clean || clean.startsWith('.')) die(`"${name}" is not a usable name`);
	return clean;
}

function readDoc(file: string): ProfileDocument {
	return JSON.parse(fs.readFileSync(file, 'utf8')) as ProfileDocument;
}

function writeDoc(file: string, doc: ProfileDocument): void {
	fs.mkdirSync(path.dirname(file), { recursive: true });
	fs.writeFileSync(file, JSON.stringify(doc, null, '\t'), 'utf8');
}

/** The live save, or the seed when the server has never run. */
function liveDoc(): ProfileDocument {
	if (fs.existsSync(LIVE)) return readDoc(LIVE);
	console.log('no save yet - starting from data/list.json');
	return readDoc(SEED);
}

function keepPrevious(): void {
	if (!fs.existsSync(LIVE)) return;
	fs.mkdirSync(SAVES, { recursive: true });
	fs.copyFileSync(LIVE, path.join(SAVES, 'previous.json'));
}

function snapshots(): string[] {
	if (!fs.existsSync(SAVES)) return [];
	return fs
		.readdirSync(SAVES)
		.filter((f) => f.endsWith('.json'))
		.map((f) => f.slice(0, -5))
		.sort();
}

function presetNames(): string[] {
	if (!fs.existsSync(PRESETS)) return [];
	return fs
		.readdirSync(PRESETS)
		.filter((f) => f.endsWith('.json'))
		.map((f) => f.slice(0, -5))
		.sort();
}

function loadPreset(name: string): Preset {
	const file = path.join(PRESETS, `${safe(name)}.json`);
	if (!fs.existsSync(file)) {
		die(`no preset "${name}". Available: ${presetNames().join(', ') || 'none'}`);
	}
	return JSON.parse(fs.readFileSync(file, 'utf8')) as Preset;
}

/** Asks a running server to re-read the file. Says so when nothing is up. */
function reload(): Promise<void> {
	const host = cfg.host === '0.0.0.0' || cfg.host === '::' ? '127.0.0.1' : cfg.host;
	return new Promise((resolve) => {
		const req = http.request(
			{ host, port: cfg.port, method: 'POST', path: '/alpha-ts/reload', timeout: 2000 },
			(res) => {
				res.resume();
				res.on('end', () => {
					console.log(
						res.statusCode === 200
							? 'server re-read the profile - restart the game to see it'
							: `server answered HTTP ${res.statusCode} to the reload`
					);
					resolve();
				});
			}
		);
		req.on('timeout', () => req.destroy());
		req.on('error', () => {
			console.log('server is not running - it will read the new file when it starts');
			resolve();
		});
		req.end();
	});
}

function moneyIn(inv: Inventory): number {
	return inv.items
		.filter((it) => it._tpl === ROUBLES && it.parentId === inv.stash)
		.reduce((sum, it) => sum + Number(it.upd?.StackObjectsCount ?? 0), 0);
}

function describe(doc: ProfileDocument, label: string): void {
	const p = doc.data[0];
	// The client writes Side back as a name ("Bear"), the DTO numbers it
	// (EPlayerSide: usec 1, bear 2, savage 4), and a profile can carry either.
	const raw = p.Info?.Side;
	const side = typeof raw === 'string' ? (SIDES[raw.toLowerCase()] ?? 0) : Number(raw ?? 0);
	const custom = p.Customization as Record<string, { path?: string }> | undefined;
	const model = String(custom?.Body?.path ?? '?')
		.split('/')
		.pop()!
		.replace('.bundle', '');
	const grid = stash.size(p.Inventory);
	const tpl = stash.templateOf(p.Inventory);
	const edition = tpl ? stash.editionOf(tpl) : null;

	console.log(label);
	console.log(`  nickname   ${p.Info?.Nickname ?? '?'}`);
	console.log(`  side       ${SIDE_NAMES[side] ?? side}`);
	console.log(`  model      ${model}`);
	console.log(`  money      ${moneyIn(p.Inventory).toLocaleString('en-US')} RUB`);
	console.log(`  items      ${p.Inventory.items.length}`);
	const secure = p.Inventory.items.find((it) => it.slotId === 'SecuredContainer');
	const box = secure ? stash.gridOf(secure._tpl) : null;
	console.log(
		`  stash      ${grid.width}x${grid.height}${edition ? ` - ${edition.label}` : ''}`
	);
	if (box) console.log(`  case       ${box.width}x${box.height} secure container`);
	const health = p.Health as
		| {
				IsAlive?: boolean;
				DestroyedParts?: string[];
				BodyPartsHealth?: Record<string, { CurrAndMaxValue?: { CurrentValue?: number; MaxValue?: number } }>;
			}
		| undefined;
	if (health) {
		const parts = Object.entries(health.BodyPartsHealth ?? {});
		const hurt = parts.filter(
			([, g]) => (g.CurrAndMaxValue?.CurrentValue ?? 0) < (g.CurrAndMaxValue?.MaxValue ?? 0)
		);
		const state =
			health.IsAlive === false
				? 'DEAD - run: npm run profile -- heal'
				: hurt.length
					? `hurt: ${hurt.map(([part, g]) => `${part} ${g.CurrAndMaxValue?.CurrentValue}`).join(', ')}`
					: 'alive and well';
		console.log(`  health     ${state}`);
		if (health.DestroyedParts?.length) {
			console.log(`             destroyed: ${health.DestroyedParts.join(', ')}`);
		}
	}
	console.log(`  id         ${p._id}`);
}

function setNickname(doc: ProfileDocument, nickname: string): void {
	if (!/^[A-Za-z0-9 ._-]{3,15}$/.test(nickname)) {
		die('a nickname is 3 to 15 of: letters, digits, space, dot, underscore, dash');
	}
	const p = doc.data[0];
	p.Info = { ...(p.Info ?? {}), Nickname: nickname };
}

function setSide(doc: ProfileDocument, side: string): void {
	const value = SIDES[side.toLowerCase()];
	if (value === undefined) die(`side is usec, bear or savage, not "${side}"`);
	const p = doc.data[0];
	p.Info = { ...(p.Info ?? {}), Side: value };
}

function setLook(doc: ProfileDocument, look: string): void {
	const parts = LOOKS[look.toLowerCase()];
	if (!parts) die(`appearance is usec, bear or scav, not "${look}"`);
	const root = bundleRoot();
	const missing = Object.values(parts).filter((rel) => !fs.existsSync(path.join(root, rel)));
	if (missing.length) {
		die(`this client has no ${missing.join(', ')} - check "clientDir" in config.json`);
	}
	const custom: Record<string, { path: string; rcid: string | null }> = {};
	for (const [part, rel] of Object.entries(parts)) custom[part] = { path: rel, rcid: null };
	doc.data[0].Customization = custom;
}

function setMoney(doc: ProfileDocument, amount: number): void {
	if (!Number.isFinite(amount) || amount < 0) die(`"${amount}" is not an amount of money`);
	const result = layMoney(doc.data[0].Inventory, Math.round(amount));
	if (result.left > 0) {
		console.log(`  stash full: ${result.left.toLocaleString('en-US')} RUB did not fit`);
	}
}

function flag(name: string): string | null {
	const i = process.argv.indexOf(`--${name}`);
	return i === -1 ? null : (process.argv[i + 1] ?? null);
}

async function commit(doc: ProfileDocument, what: string): Promise<void> {
	keepPrevious();
	writeDoc(LIVE, doc);
	console.log('');
	describe(doc, what);
	console.log('');
	await reload();
}

async function main(): Promise<void> {
	const [command, argument] = process.argv.slice(2);

	switch (command ?? 'show') {
		case 'show': {
			describe(
				liveDoc(),
				fs.existsSync(LIVE) ? 'profiles/profile.json' : 'data/list.json (never started)'
			);
			console.log('');
			console.log(`  presets    ${presetNames().join(', ') || '(none)'}`);
			console.log(`  snapshots  ${snapshots().join(', ') || '(none)'}`);
			break;
		}

		case 'presets': {
			for (const id of presetNames()) {
				const preset = JSON.parse(
					fs.readFileSync(path.join(PRESETS, `${id}.json`), 'utf8')
				) as Preset;
				console.log(`${id.padEnd(10)}${preset.name ?? id}`);
				if (preset.description) console.log(`${' '.repeat(10)}${preset.description}`);
			}
			break;
		}

		case 'new': {
			if (!argument) die('which preset? try: node tools/profile.ts presets');
			const preset = loadPreset(argument);
			const keepStash = process.argv.includes('--keep-stash');
			const doc = keepStash ? liveDoc() : readDoc(SEED);

			const nickname = flag('nickname') ?? preset.nickname;
			const side = flag('side') ?? preset.side;
			const amount = flag('money') ?? preset.money;

			if (nickname) setNickname(doc, nickname);
			if (side) setSide(doc, side);
			if (preset.customization) doc.data[0].Customization = preset.customization;
			else if (preset.appearance) setLook(doc, preset.appearance);

			// Before the money, so it is laid out in the grid it will live in.
			const edition = flag('edition') ?? preset.edition;
			if (edition) {
				const result = stash.setEdition(doc.data[0], edition);
				if (result.outside.length) die(`these would fall outside: ${result.outside.join(', ')}`);
			}
			if (amount !== undefined && amount !== null) setMoney(doc, Number(amount));

			await commit(
				doc,
				`new character from preset "${safe(argument)}"${keepStash ? ', stash kept' : ''}`
			);
			break;
		}

		case 'reset': {
			await commit(readDoc(SEED), 'reset to data/list.json');
			break;
		}

		case 'watermark': {
			// The alpha stamps the screen with a tester's identity and moves it
			// somewhere random every two seconds (AlphaClientWatermark._E003). The
			// label is built from exactly three things:
			//
			//     AccountId, then a newline, then Info.Nickname, then a newline,
			//     then DateTime.Now in a format string the label ends with
			//
			// so the first two lines are the server's to set and the third is the
			// clock, which no server can touch. AccountId is the profile's `aid`,
			// and the watermark is its only reader anywhere in the client - so the
			// first line can say anything at all. The second line is the real
			// nickname, shown all over the rest of the UI too, and it skips the
			// 3-to-15-characters rule on purpose: that rule is the client's own
			// check on the character-creation screen, and nothing re-applies it to
			// a profile that already exists.
			const [first, second] = process.argv.slice(3);
			if (!first) {
				const p = liveDoc().data[0]!;
				console.log('the game draws, somewhere random, every two seconds:');
				console.log(`  ${p.aid ?? '(no aid)'}`);
				console.log(`  ${p.Info?.Nickname ?? '(no nickname)'}`);
				console.log('  <date and time, from the clock>');
				console.log('');
				console.log('set it with: npm run profile -- watermark "first line" "second line"');
				break;
			}
			if (!second) die('two lines are needed: npm run profile -- watermark "first" "second"');
			if (first.length > 40 || second.length > 40) die('keep each line under 40 characters');
			const doc = liveDoc();
			const p = doc.data[0]!;
			p.aid = first;
			p.Info = { ...(p.Info ?? {}), Nickname: second };
			await commit(doc, `watermark: ${first} / ${second}`);
			break;
		}

		case 'nickname': {
			if (!argument) die('nickname what?');
			const doc = liveDoc();
			setNickname(doc, process.argv.slice(3).join(' '));
			await commit(doc, 'renamed');
			break;
		}

		case 'side': {
			if (!argument) die('side usec, bear or savage?');
			const doc = liveDoc();
			setSide(doc, argument);
			await commit(doc, 'side changed - the model is left alone, use "new" to change both');
			break;
		}

		case 'editions': {
			for (const e of stash.available()) {
				const box = stash.gridOf(e.container);
				const boxText = box ? `${box.width}x${box.height}` : '?';
				console.log(
					`${e.name.padEnd(13)}${`${e.width}x${e.height}`.padEnd(8)}${`case ${boxText}`.padEnd(12)}${e.label}`
				);
			}
			console.log('');
			console.log('The client has no idea editions exist. An edition was two decisions the');
			console.log('backend made about your profile - which stash template and which secure');
			console.log('container - so here it is one command. The fourth retail container,');
			console.log('Epsilon, does not exist in this build, so Prepare for Escape getting Beta');
			console.log('is an inference rather than something the data says.');
			break;
		}

		case 'edition': {
			if (!argument) {
				die(`which? ${stash.available().map((e) => e.name).join(', ')}`);
			}
			const doc = liveDoc();
			const { edition, outside, container } = stash.setEdition(doc.data[0], argument);
			if (outside.length) {
				die(
					`${edition.label} is ${edition.width}x${edition.height} and these would fall outside it: ${outside.join(', ')}`
				);
			}
			await commit(
				doc,
				`now ${edition.label}: stash ${edition.width}x${edition.height}, secure container ${container ? `${container.width}x${container.height}` : 'unchanged'}`
			);
			break;
		}

		case 'heal': {
			const doc = liveDoc();
			const fixed = raid.heal(doc.data[0]!);
			if (!fixed.length) {
				console.log('nothing to mend - the character is alive and at full health');
				break;
			}
			await commit(doc, fixed.join(', '));
			break;
		}

		case 'money': {
			if (!argument) die('how much?');
			const doc = liveDoc();
			setMoney(doc, Number(argument));
			await commit(doc, 'money set');
			break;
		}

		case 'save': {
			if (!argument) die('save it under what name?');
			if (!fs.existsSync(LIVE)) die('there is no save yet');
			fs.mkdirSync(SAVES, { recursive: true });
			fs.copyFileSync(LIVE, path.join(SAVES, `${safe(argument)}.json`));
			console.log(`snapshot "${safe(argument)}" written`);
			break;
		}

		case 'load': {
			if (!argument) die(`load which? ${snapshots().join(', ') || 'there are none'}`);
			const file = path.join(SAVES, `${safe(argument)}.json`);
			if (!fs.existsSync(file)) {
				die(`no snapshot "${argument}". Have: ${snapshots().join(', ') || 'none'}`);
			}
			await commit(readDoc(file), `restored snapshot "${safe(argument)}"`);
			break;
		}

		case 'saves': {
			const names = snapshots();
			if (!names.length) console.log('no snapshots yet');
			for (const name of names) {
				const file = path.join(SAVES, `${name}.json`);
				const when = fs.statSync(file).mtime.toISOString().replace('T', ' ').slice(0, 16);
				const p = readDoc(file).data[0];
				const cash = moneyIn(p.Inventory).toLocaleString('en-US');
				console.log(
					`${name.padEnd(18)}${when}  ${p.Info?.Nickname ?? '?'}, ${cash} RUB, ${p.Inventory.items.length} items`
				);
			}
			break;
		}

		default:
			die(`no such command "${command}" - run it with no arguments for the list`);
	}
}

main().catch((err) => {
	console.error(err);
	process.exit(1);
});
