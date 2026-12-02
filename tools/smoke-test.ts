/**
 * Talks to a running alpha-ts the way the client does: zlib-deflated JSON in,
 * zlib-deflated JSON out. Run the server first, then:  npm test
 */

import http from 'node:http';
import zlib from 'node:zlib';
import type { IncomingHttpHeaders } from 'node:http';

import cfg from '../src/config.ts';
import * as data from '../src/data.ts';
import * as stash from '../src/stash.ts';
import * as bots from '../src/bots.ts';
import * as raid from '../src/raid.ts';
import * as weapons from '../src/weapons.ts';
import type { Envelope, ItemTemplate } from '../src/types.ts';

const HOST = cfg.host === '0.0.0.0' ? '127.0.0.1' : cfg.host;

interface Response {
	status: number;
	headers: IncomingHttpHeaders;
	text: string;
}

function request(method: string, url: string, payload?: unknown): Promise<Response> {
	return new Promise((resolve, reject) => {
		const body =
			payload === undefined
				? null
				: zlib.deflateSync(Buffer.from(JSON.stringify(payload), 'utf8'));
		const req = http.request(
			{
				host: HOST,
				port: cfg.port,
				method,
				path: url,
				headers: {
					'Content-Type': 'application/json',
					...(body ? { 'Content-Encoding': 'deflate', 'Content-Length': body.length } : {})
				}
			},
			(res) => {
				const chunks: Buffer[] = [];
				res.on('data', (c: Buffer) => chunks.push(c));
				res.on('end', () => {
					const raw = Buffer.concat(chunks);
					let text = '';
					if (raw.length) {
						try {
							text = zlib.inflateSync(raw).toString('utf8');
						} catch {
							text = raw.toString('utf8');
						}
					}
					resolve({ status: res.statusCode ?? 0, headers: res.headers, text });
				});
			}
		);
		req.on('error', reject);
		if (body) req.write(body);
		req.end();
	});
}

const GET_ROUTES = [
	'/',
	'/client/game/version/validate',
	'/client/game/login',
	'/client/game/keepalive',
	'/client/game/profile/list',
	'/client/game/profile/select',
	'/client/profile/status',
	'/client/items',
	'/client/items/characteristics',
	'/client/globals',
	'/client/locations',
	'/client/handbook/templates',
	'/client/quest/list',
	'/client/game/bot/generate',
	'/client/server/list',
	'/client/trading/api/getTradersList',
	'/client/weather',
	'/client/weather2',
	'/client/languages',
	'/client/locale/en',
	'/client/menu/locale/en',
	'/client/friend/list',
	'/client/friend/request/list/inbox',
	'/client/mail/dialog/list',
	'/client/game/profile/nickname/reserved',
	'/client/trading/api/getTrader/54cb50c76803fa8b248b4571',
	'/client/trading/api/getTraderAssort/54cb57776803fa99248b456e',
	'/launcher/login'
];

function check(url: string, res: Response): string | null {
	if (res.status !== 200) return `HTTP ${res.status}`;
	if (!res.text) return 'empty body';
	if (url === '/') return null;
	let doc: Envelope;
	try {
		doc = JSON.parse(res.text);
	} catch {
		return `body is not JSON: ${res.text.slice(0, 80)}`;
	}
	if (doc.err !== 0) return `err=${doc.err} errmsg=${doc.errmsg}`;
	return null;
}

async function main(): Promise<void> {
	let failed = 0;
	let passed = 0;

	for (const url of GET_ROUTES) {
		let res: Response;
		try {
			res = await request('GET', url);
		} catch (err) {
			console.log(`FAIL  ${url}  (${(err as Error).message})`);
			failed++;
			continue;
		}
		const problem = check(url, res);
		if (problem) {
			console.log(`FAIL  ${url}  (${problem})`);
			failed++;
		} else {
			console.log(`ok    ${url}  ${res.text.length} bytes`);
			passed++;
		}
	}

	// A POST with a body, the shape the client uses for inventory actions.
	const move = await request('POST', '/client/game/profile/items/moving', {
		data: [{ Action: 'Examine', item: '5448fee04bdc2dbc018b4567' }]
	});
	const moveProblem = check('/client/game/profile/items/moving', move);
	if (moveProblem) {
		console.log(`FAIL  POST /client/game/profile/items/moving  (${moveProblem})`);
		failed++;
	} else {
		console.log(`ok    POST /client/game/profile/items/moving  ${move.text}`);
		passed++;
	}

	// An endpoint nobody implements: must still answer parseable JSON.
	const unknown = await request('GET', '/client/this/does/not/exist');
	if (check('/client/this/does/not/exist', unknown)) {
		console.log('FAIL  unknown route did not return a valid envelope');
		failed++;
	} else {
		console.log(`ok    unknown route -> ${unknown.text}`);
		passed++;
	}

	// Big payloads are the ones EmuTarkov corrupted; confirm the body survives.
	const items = await request('GET', '/client/items');
	const parsedItems = JSON.parse(items.text) as Envelope<Record<string, ItemTemplate>>;
	const count = Object.keys(parsedItems.data).length;
	if (count < 500) {
		console.log(`FAIL  /client/items returned only ${count} templates`);
		failed++;
	} else {
		console.log(`ok    /client/items carries ${count} templates intact`);
		passed++;
	}

	// The notifier is the one channel served as plain text, and it holds the
	// request open, so it gets its own check rather than the envelope loop.
	const startedAt = Date.now();
	const notifier = await request('GET', '/push/notifier/get/alpha-ts');
	const held = Math.round((Date.now() - startedAt) / 1000);
	const problems: string[] = [];
	if (notifier.status !== 200) problems.push(`HTTP ${notifier.status}`);
	if (notifier.headers['content-encoding']) problems.push('must not be compressed');
	try {
		JSON.parse(notifier.text);
	} catch {
		problems.push(`body is not JSON: ${JSON.stringify(notifier.text.slice(0, 40))}`);
	}
	if (problems.length) {
		console.log(`FAIL  /push/notifier/get/alpha-ts  (${problems.join(', ')})`);
		failed++;
	} else {
		console.log(`ok    /push/notifier/get/alpha-ts  plain ${notifier.text}, held ${held}s`);
		passed++;
	}

	// Not a client route: tools/profile.ts writes profiles/profile.json and
	// then asks the server to drop its in-memory copy. If this breaks, every
	// profile edit silently does nothing - the running server just writes the
	// old profile back over the new file on its next save.
	const reloaded = await request('POST', '/alpha-ts/reload');
	const reloadProblem = check('/alpha-ts/reload', reloaded);
	const nickname = reloadProblem
		? null
		: (JSON.parse(reloaded.text) as Envelope<{ nickname: string | null }>).data?.nickname;
	if (reloadProblem || !nickname) {
		console.log(`FAIL  POST /alpha-ts/reload  (${reloadProblem ?? 'no nickname in the answer'})`);
		failed++;
	} else {
		console.log(`ok    POST /alpha-ts/reload  re-read the profile of ${nickname}`);
		passed++;
	}

	// --- the stash, and the editions in the data ----------------------------
	// The client takes a container's size from the item template alone
	// (-.cs:28212), so the stash is however big its template says - and this
	// build carries four of them, the pre-order editions. All four must keep
	// declaring a grid named "hideout", because that is the slotId every item
	// in the stash is parented by; a differently named grid orphans the lot.
	const stashProblems: string[] = [];
	let previousCells = 0;
	for (const edition of stash.available()) {
		const grid = data.item(edition.tpl)?._props?.Grids?.[0];
		if (grid?._name !== 'hideout') {
			stashProblems.push(`${edition.name}: grid is named ${JSON.stringify(grid?._name)}`);
		}
		const cells = edition.width * edition.height;
		if (cells <= previousCells) stashProblems.push(`${edition.name}: not bigger than the one before`);
		previousCells = cells;
	}
	if (stash.available().length !== 4) {
		stashProblems.push(`${stash.available().length} of 4 edition templates present`);
	}
	if (stashProblems.length) {
		console.log(`FAIL  stash editions: ${stashProblems.join(', ')}`);
		failed++;
	} else {
		const sizes = stash.available().map((e) => `${e.width}x${e.height}`).join(', ');
		console.log(`ok    four stash editions in the data: ${sizes}`);
		passed++;
	}

	// --- character creation ------------------------------------------------
	// The client makes these three calls when the profile list comes back
	// empty. Their paths are not in the assembly in readable form, so they
	// were recovered by watching a run - which means a rename here would be
	// silent, and the player would be stuck on the nickname screen.
	const suggested = await request('GET', '/client/game/profile/nickname/reserved');
	const name = (JSON.parse(suggested.text) as Envelope<string>).data;
	if (check('/client/game/profile/nickname/reserved', suggested) || !name || name.length < 3) {
		console.log(`FAIL  nickname/reserved gave ${JSON.stringify(name)}`);
		failed++;
	} else {
		console.log(`ok    nickname/reserved suggests ${name}`);
		passed++;
	}

	const good = await request('POST', '/client/game/profile/nickname/validate', {
		nickname: 'Operative'
	});
	const bad = await request('POST', '/client/game/profile/nickname/validate', { nickname: 'ab' });
	const goodDoc = JSON.parse(good.text) as Envelope<null>;
	const badDoc = JSON.parse(bad.text) as Envelope<null>;
	if (goodDoc.err !== 0 || badDoc.err === 0 || !badDoc.errmsg) {
		console.log(
			`FAIL  nickname/validate: "Operative" -> err ${goodDoc.err}, "ab" -> err ${badDoc.err} ${badDoc.errmsg}`
		);
		failed++;
	} else {
		console.log(`ok    nickname/validate accepts a name and refuses "ab": ${badDoc.errmsg}`);
		passed++;
	}

	// --- economy -----------------------------------------------------------
	// EmuTarkov priced every offer at one rouble, never charged for it, and
	// quoted sell prices only for the items the starting profile happened to
	// hold. These three checks are what that cost us.
	const assort = await request('GET', '/client/trading/api/getTraderAssort/54cb50c76803fa8b248b4571');
	const scheme = (JSON.parse(assort.text) as Envelope<{ barter_scheme: Record<string, Array<Array<{ count: number }>>> }>)
		.data.barter_scheme;
	const costs = Object.values(scheme).map((s) => s[0][0].count);
	const dearest = Math.max(0, ...costs);
	if (costs.length < 10 || dearest < 1000) {
		console.log(`FAIL  assort prices look fake (${costs.length} offers, dearest ${dearest})`);
		failed++;
	} else {
		console.log(`ok    assort prices: ${costs.length} offers, dearest ${dearest} RUB`);
		passed++;
	}

	const sell = await request('GET', '/client/trading/api/getUserAssortPrice/trader/54cb50c76803fa8b248b4571');
	const offers = (JSON.parse(sell.text) as Envelope<Record<string, unknown>>).data;
	if (!offers || Object.keys(offers).length === 0) {
		console.log("FAIL  no sell prices offered for items the player owns");
		failed++;
	} else {
		console.log(`ok    sell prices quoted for ${Object.keys(offers).length} of the player's items`);
		passed++;
	}

	// Asking for far more than the player can afford must be refused, and must
	// leave the profile alone - which is why this is the buy path under test.
	const firstOffer = Object.keys(scheme)[0];
	const broke = await request('POST', '/client/game/profile/items/moving', {
		data: [{
			Action: 'TradingConfirm', type: 'buy_from_trader',
			tid: '54cb50c76803fa8b248b4571', item_id: firstOffer, count: 99999
		}]
	});
	const refusal = (JSON.parse(broke.text) as { data: { badRequest: Array<{ errmsg: string }> } })
		.data.badRequest;
	if (!refusal.some((r) => /roubles/i.test(r.errmsg))) {
		console.log(`FAIL  an unaffordable purchase was not refused: ${JSON.stringify(refusal)}`);
		failed++;
	} else {
		console.log(`ok    unaffordable purchase refused: ${refusal[0].errmsg}`);
		passed++;
	}


	// --- localization ------------------------------------------------------
	// The client writes "InvalidLocaleOrStringId; id = Woods" whenever a
	// lookup misses, which is how these gaps were found in the first place
	// (tools/check-locale.ts reads that log). These two checks are the same
	// audit against the current data rather than a past session, so a trader
	// or a map added later cannot quietly go unnamed.
	const menuDoc = JSON.parse(
		(await request('GET', '/client/menu/locale/En')).text
	) as Envelope<{ menu: Record<string, string> }>;
	const localeDoc = JSON.parse((await request('GET', '/client/locale/En')).text) as Envelope<
		Record<string, Record<string, Record<string, string>>>
	>;
	const menuKeys = new Set(Object.keys(menuDoc.data.menu ?? {}));

	const locations = JSON.parse((await request('GET', '/client/locations')).text) as Envelope<{
		locations: Record<string, { Name: string; Description: string }>;
	}>;
	const nameless: string[] = [];
	for (const [id, loc] of Object.entries(locations.data.locations)) {
		const entry = localeDoc.data.locations?.[`node_${id}`];
		if (!entry) {
			nameless.push(`${loc.Name || id} (no locale entry)`);
			continue;
		}
		for (const field of ['Name', 'Description'] as const) {
			if (!entry[field]) nameless.push(`${loc.Name || id}.${field}`);
			if (!loc[field]) nameless.push(`${loc.Name || id}.${field} (empty in locations.json)`);
		}
	}
	// The menu table is served but this build never asks for it - see
	// docs/findings.md. Checked only so the endpoint cannot quietly break.
	if (menuKeys.size < 10) {
		nameless.push(`menu locale served only ${menuKeys.size} strings`);
	}
	if (nameless.length) {
		console.log(`FAIL  unlocalized map text: ${nameless.join(', ')}`);
		failed++;
	} else {
		const count = Object.keys(locations.data.locations).length;
		console.log(`ok    all ${count} maps have a localized name and description`);
		passed++;
	}

	const traders = JSON.parse(
		(await request('GET', '/client/trading/api/getTradersList')).text
	) as Envelope<Array<{ _id: string; standing?: { level?: number }; sell_category?: unknown; buy_category?: unknown }>>;

	// The client reads trader.standing.level with no null check, in four
	// places, the first being the opening line of TradingPlayerPanel. Without
	// it the trader screen half-builds: no tab is wired to a screen, so every
	// click throws and Close() throws too - the player cannot even leave. It
	// looks like a mock screen because the placeholder text the prefab was
	// designed with is exactly what stays on it.
	const broken: string[] = [];
	for (const trader of traders.data) {
		if (typeof trader.standing?.level !== 'number') broken.push(`${trader._id}: no standing.level`);
		if (!Array.isArray(trader.sell_category)) broken.push(`${trader._id}: sell_category is not a list`);
		if (!Array.isArray(trader.buy_category)) broken.push(`${trader._id}: buy_category is not a list`);
	}
	const one = JSON.parse(
		(await request('GET', `/client/trading/api/getTrader/${traders.data[0]._id}`)).text
	) as Envelope<{ standing?: { level?: number } }>;
	if (typeof one.data?.standing?.level !== 'number') broken.push('getTrader: no standing.level');
	if (broken.length) {
		console.log(`FAIL  traders missing fields the client dereferences: ${broken.join(', ')}`);
		failed++;
	} else {
		console.log(`ok    all ${traders.data.length} traders carry standing.level and both categories`);
		passed++;
	}

	// Bots. A wave only spawns anybody if SpawnPoints names a BotZone that
	// really is in the scene - _E1FA._E004 looks it up by name and gives up
	// with a log line if it misses. src/bots.ts has the names; this checks
	// nothing drifted.
	const mapDoc = JSON.parse(
		(await request('GET', '/client/locations')).text
	) as Envelope<{ locations: Record<string, { Id?: string; waves?: Array<{ SpawnPoints: string }> }> }>;
	const strayWaves: string[] = [];
	let waveCount = 0;
	for (const loc of Object.values(mapDoc.data.locations)) {
		const zones = loc.Id ? bots.ZONES[loc.Id] : undefined;
		for (const wave of loc.waves ?? []) {
			waveCount++;
			if (!zones?.includes(wave.SpawnPoints)) {
				strayWaves.push(`${loc.Id}: "${wave.SpawnPoints}"`);
			}
		}
	}
	if (strayWaves.length) {
		console.log(`FAIL  waves aimed at a zone the scene has no BotZone for: ${strayWaves.join(', ')}`);
		failed++;
	} else {
		console.log(`ok    all ${waveCount} bot waves point at a BotZone this build actually has`);
		passed++;
	}

	// The launcher. Its writes must refuse a request that did not come from the
	// page, because localhost is not a security boundary: any site open in the
	// same browser can POST here. See src/launcher.ts.
	const launcherState = await request('GET', '/launcher/state');
	const unguarded = await request('POST', '/launcher/play', undefined);
	let launcherOk = true;
	try {
		const parsed = JSON.parse(launcherState.text) as { server?: { port?: number } };
		if (parsed.server?.port !== cfg.port) launcherOk = false;
	} catch {
		launcherOk = false;
	}
	if (!launcherOk) {
		console.log('FAIL  /launcher/state did not answer with the server state');
		failed++;
	} else if (unguarded.status !== 403) {
		console.log(`FAIL  /launcher/play answered ${unguarded.status} without the launcher header; it must refuse`);
		failed++;
	} else {
		console.log('ok    launcher reports state and refuses writes that are not from its page');
		passed++;
	}

	// Matchmaking. Leaving the offline box unticked ends in
	// NetworkGameSession._E001(topology, ip, port) - a UNet connection to a raid
	// host this server cannot be. So the answer has to be a definite false
	// rather than nothing: the client reads `result.Succeed && result.Value`,
	// and an absent value leaves the player watching a screen instead of being
	// told. See the comment in src/routes.ts.
	const available = JSON.parse(
		(await request('GET', '/client/match/available')).text
	) as Envelope<unknown>;
	if (available.data !== false) {
		console.log(`FAIL  /client/match/available answered ${JSON.stringify(available.data)}; it must be false`);
		failed++;
	} else {
		console.log('ok    matchmaking says no outright, so the client stops instead of waiting');
		passed++;
	}

	// Coming back from a raid. The client posts the whole profile to
	// /client/game/profile/save and then re-reads the list, so what this server
	// stores is what the player keeps. On death that profile says IsAlive false
	// with a destroyed limb, and nothing in the client ever heals one - so the
	// server has to. src/raid.ts.
	const dead = {
		Health: {
			IsAlive: false,
			DestroyedParts: ['LeftLeg'],
			EffectInfoList: [{ Type: 'Fracture' }],
			BodyPartsHealth: {
				Head: { CurrAndMaxValue: { CurrentValue: 100, MaxValue: 100 } },
				LeftLeg: { CurrAndMaxValue: { CurrentValue: 0, MaxValue: 100 } }
			},
			HydrationLimitedValue: { CurrAndMaxValue: { CurrentValue: 12, MaxValue: 100 } },
			EnergyLimitedValue: { CurrAndMaxValue: { CurrentValue: 40, MaxValue: 100 } }
		}
	} as unknown as Parameters<typeof raid.heal>[0];
	const mended = raid.heal(dead);
	const health = (dead as unknown as {
		Health: {
			IsAlive: boolean;
			DestroyedParts: string[];
			EffectInfoList: unknown[];
			BodyPartsHealth: Record<string, { CurrAndMaxValue: { CurrentValue: number } }>;
			HydrationLimitedValue: { CurrAndMaxValue: { CurrentValue: number } };
		};
	}).Health;
	const unmended: string[] = [];
	if (health.IsAlive !== true) unmended.push('still dead');
	if (health.DestroyedParts.length) unmended.push('limb still destroyed');
	if (health.EffectInfoList.length) unmended.push('effects still on');
	if (health.BodyPartsHealth.LeftLeg!.CurrAndMaxValue.CurrentValue !== 100) unmended.push('leg not healed');
	if (health.HydrationLimitedValue.CurrAndMaxValue.CurrentValue !== 100) unmended.push('still thirsty');
	if (!mended.length) unmended.push('reported nothing to mend');
	if (unmended.length) {
		console.log(`FAIL  a profile stored dead was not put right: ${unmended.join(', ')}`);
		failed++;
	} else {
		console.log('ok    a character who died comes back alive and whole');
		passed++;
	}

	// And the loot itself: the save endpoint has to keep the inventory it is
	// sent. Round-tripping the live profile through it changes nothing but
	// proves the path - a save that dropped items would show up here as a
	// smaller stash.
	const beforeSave = JSON.parse(
		(await request('GET', '/client/game/profile/list')).text
	) as Envelope<Array<{ aid?: string; Inventory: { items: unknown[] } }>>;
	const sending = structuredClone(beforeSave.data[0]);
	const sentCount = sending.Inventory.items.length;
	// The watermark's first line lives in `aid`, which SAVED_KEYS leaves out
	// along with the other identity fields - so a raid must not wipe it.
	const sentAid = sending.aid;
	sending.aid = 'overwritten-by-the-client';
	await request('POST', '/client/game/profile/save', { profile: sending });
	const afterSave = JSON.parse(
		(await request('GET', '/client/game/profile/list')).text
	) as Envelope<Array<{ aid?: string; Inventory: { items: unknown[] } }>>;
	const keptCount = afterSave.data[0].Inventory.items.length;
	if (keptCount !== sentCount) {
		console.log(`FAIL  profile/save was sent ${sentCount} items and gave back ${keptCount}`);
		failed++;
	} else if (afterSave.data[0].aid !== sentAid) {
		console.log(`FAIL  profile/save overwrote aid: ${sentAid} -> ${afterSave.data[0].aid}`);
		failed++;
	} else {
		console.log(`ok    profile/save keeps every one of the ${keptCount} items it is sent`);
		passed++;
	}

	// The one weapon that cannot be drawn in a raid. Firearms._E1F2 finds a
	// child named "shellport" and reads its position with no null check, the
	// raid draws the primary from inside its own start coroutine, and the throw
	// stops everything after it - the deploy screen included. src/weapons.ts.
	const carrying = (tpl: string) =>
		weapons.held({ items: [{ _id: 'x', _tpl: tpl, slotId: 'FirstPrimaryWeapon' }] } as unknown as Parameters<typeof weapons.held>[0]);
	const mr43 = carrying('5580223e4bdc2d1c128b457f');
	const ak = carrying('5644bd2b4bdc2d3b4c8b4572');
	const state = JSON.parse((await request('GET', '/launcher/state')).text) as {
		character?: { weapon?: unknown } | null;
	};
	if (!mr43 || mr43.label !== 'МР-43Е-1С') {
		console.log('FAIL  the MR-43E-1C is not reported as unusable');
		failed++;
	} else if (ak) {
		console.log(`FAIL  the AK-74N is reported as unusable: ${ak.label}`);
		failed++;
	} else if (state.character && !('weapon' in state.character)) {
		console.log('FAIL  the launcher state says nothing about the weapon being carried');
		failed++;
	} else {
		console.log('ok    the weapon that breaks the deploy screen is named, and only it');
		passed++;
	}

	const unnamed: string[] = [];
	for (const trader of traders.data) {
		const entry = localeDoc.data.trading?.[`node_${trader._id}`];
		if (!entry) {
			unnamed.push(`${trader._id} (missing)`);
			continue;
		}
		for (const field of ['Nickname', 'FullName', 'Location', 'Description']) {
			if (!entry[field]) unnamed.push(`${trader._id}.${field}`);
		}
	}
	if (unnamed.length) {
		console.log(`FAIL  unlocalized traders: ${unnamed.join(', ')}`);
		failed++;
	} else {
		const names = traders.data
			.map((t) => localeDoc.data.trading[`node_${t._id}`].Nickname)
			.join(', ');
		console.log(`ok    all ${traders.data.length} traders named: ${names}`);
		passed++;
	}

	console.log(`\n${passed} passed, ${failed} failed`);
	process.exit(failed ? 1 : 0);
}

main().catch((err) => {
	console.error(err);
	process.exit(1);
});
