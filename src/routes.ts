import fs from 'node:fs';
import path from 'node:path';

import cfg from './config.ts';
import * as data from './data.ts';
import * as log from './log.ts';
import * as store from './profile.ts';
import * as inventory from './inventory.ts';
import * as economy from './economy.ts';
import * as character from './character.ts';
import * as traders from './traders.ts';
import * as bots from './bots.ts';
import * as launcher from './launcher.ts';
import * as envelope from './envelope.ts';
import { ok } from './envelope.ts';
import type {
	Envelope,
	HandlerResult,
	Profile,
	RedirectResponse,
	RequestContext,
	RouteHandler,
	WeatherPayload
} from './types.ts';

export const REDIRECT: RedirectResponse = { redirect: true };

// Re-exported because the whole route table and the tools build answers with it.
export { ok };

/** The URL the client itself must dial back on. */
function backendUrl(): string {
	const host = cfg.host === '0.0.0.0' || cfg.host === '::' ? '127.0.0.1' : cfg.host;
	return `http://${host}:${cfg.port}`;
}

function now(): number {
	return Math.floor(Date.now() / 1000);
}

/**
 * The full record for one trader. Served straight out of traderList.json, so
 * the list and the detail can never drift apart - EmuTarkov fabricated this
 * response in code and named every trader after its own placeholder id
 * ("ItemTrader_4"), which is why the game showed six identical strangers.
 */
/**
 * What the notifier answers with when nothing has happened.
 *
 * The pump reads the message into a Dictionary<string, string> and indexes
 * two keys, so every value must be a plain string and both fields must be
 * present or it throws before dispatching anything. Recovered by bisection
 * against the running game, since the type names are encrypted: sixteen
 * candidate keys narrowed to these two over nine launches.
 *
 *   type      required; its absence alone throws
 *   EventId   required, and comes straight back as the next poll's cursor:
 *             long polling request started: .../notifier/get/<session>?last_id=ping
 *
 * The first poll of a session uses last_id=default_id. Holding the id steady
 * is the honest answer to "nothing new"; a real event would advance it.
 */
const NOTIFIER_PING = JSON.stringify({ type: 'ping', EventId: 'ping' });



/**
 * JsonType.LocationWeatherTime - what /client/weather2 must return.
 *
 * The outer envelope maps by attribute (JsonType/LocationWeatherTime.cs):
 *   weather / acceleration / date / time
 *
 * The weather node is NOT serialized from its runtime class. It goes through a
 * surrogate, `_E5DD : _E079<_E5DC>` (-.cs:64558), whose own field names are the
 * wire format - so the keys below are the ones the client reads, and the
 * runtime names on _E5DC (Cloudness, Wind, ScaterringFogDensity, ...) never
 * appear on the wire.
 *
 * `time` is a DATE STRING, not a number: the surrogate does
 *   obj.Time = DateTime.ParseExact(time, <format>, InvariantCulture).Ticks
 * (-.cs:64601), so sending a tick count makes it throw
 * "ArgumentNullException ... Parameter name: s" while deserializing.
 * "yyyy-MM-dd HH:mm:ss" is the format EmuTarkov used, taken from live server
 * responses back when they existed.
 *
 * Values mirror the client's own defaults in _E5DC._E000().
 *
 * Two traps in the OUTER envelope, both hit on the raid location screen:
 *
 * `time` is fed to TimeSpan.Parse, not DateTime.Parse - it becomes
 * `LocationTime` (-.cs:69740) and is read as a TIME OF DAY (-.cs:69069):
 *     m__E00E = TimeSpan.Parse(LocationTime) - m__E00D.TimeOfDay;
 * so it must be "HH:mm:ss". A full date string is not a TimeSpan.
 *
 * `acceleration` must stay below ~4.9. GetCurrentLocationTime (-.cs:69075) is
 *     TimeSpan.FromTicks((long)((float)(DateTime.Now - m__E00D).Ticks * Acceleration))
 * and on the FIRST call m__E00D is still DateTime.MinValue, because only the
 * _E001 getter on the line below ever assigns it. So the multiplication runs
 * on ~2026 years of ticks (6.4e17); anything above DateTime.MaxValue.Ticks
 * (3.16e18) throws ArgumentOutOfRangeException. EmuTarkov's 7 overflows -
 * that is 6436 exceptions on the location screen. 1 keeps the in-game clock
 * on real time and has the widest margin.
 */
function weather(): Envelope<WeatherPayload> {
	const d = new Date();
	const pad = (n: number) => String(n).padStart(2, '0');
	const date = `${d.getFullYear()}-${pad(d.getMonth() + 1)}-${pad(d.getDate())}`;
	const clock = `${pad(d.getHours())}:${pad(d.getMinutes())}:${pad(d.getSeconds())}`;
	const time = `${date} ${clock}`;
	return ok<WeatherPayload>({
		weather: {
			time,
			cloud: -0.3,
			wind_speed: 4,
			wind_direction: 7,
			wind_gustiness: 0,
			rain: 1,
			rain_intensity: 0.5,
			fog: 0.004,
			temp: 20,
			pressure: 760,
			MainWindPositionX: 0,
			MainWindPositionY: 0,
			MainWindDirectionX: 0,
			MainWindDirectionY: 0,
			TopWindPositionX: 0,
			TopWindPositionY: 0,
			TopWindDirectionX: 0,
			TopWindDirectionY: 0,
			LyingWater: 0
		},
		acceleration: 1,
		date,
		// time of day, because the client runs TimeSpan.Parse on it
		time: clock
	}) as Envelope<WeatherPayload>;
}

/**
 * The client's generic UI string table, keyed by the English text itself. Any
 * string it cannot find here is logged as "InvalidLocaleOrStringId" and shown
 * raw, so the file in data/ is the list of everything a real session asked
 * for. Because the key is the original text, the value may correct it.
 */
function menuLocale() {
	return data.raw('menu_locale.json');
}

function login() {
	const base = backendUrl();
	return ok({
		token: 'token_1337',
		aid: 1337,
		lang: 'en',
		languages: { en: 'English' },
		ndaFree: false,
		queued: false,
		// Must match what the client carries, or it logs
		// "Wrong current taxonomy version:115 instead:<this>".
		taxonomy: cfg.taxonomy,
		activeProfileId: store.profile()._id,
		backend: { Trading: base, Messaging: base, Main: base, RagFair: base },
		utc_time: now(),
		totalInGame: 0,
		twitchEventMember: false
	});
}

function profileStatus() {
	return ok(
		store.document().data.map((p) => ({
			profileid: p._id,
			status: 'Free',
			sid: '',
			ip: '',
			port: 0
		}))
	);
}

function profileSelect() {
	const host = cfg.host === '0.0.0.0' || cfg.host === '::' ? '127.0.0.1' : cfg.host;
	return ok({
		status: 'ok',
		notifier: {
			server: `${host}:${cfg.port}`,
			channel_id: 'alpha-ts'
		}
	});
}

/**
 * The client posts this on its own schedule - roughly every twenty minutes,
 * and again after a raid. It is the only way anything that happened in a raid
 * (what was picked up, spent, or left behind) gets back to the server.
 *
 * The request shape was never recovered from the client, so rather than guess
 * at it this writes the body to logs/profile-save.json on every call and
 * copies across only the keys a profile is known to carry. Identity fields
 * (_id, aid, int_id) are deliberately not among them, and anything
 * unrecognised is left as it was.
 */
const SAVED_KEYS = [
	'Info',
	'Customization',
	'Health',
	'Inventory',
	'Skills',
	'Stats',
	'Encyclopedia',
	'ConditionCounters',
	'BackendCounters',
	'Notes',
	'Quests',
	'TraderStandings'
] as const;

function profileSave(ctx: RequestContext) {
	// Appended, one call per line, rather than overwritten: the shape is still
	// unknown, and a later call must not erase the one that would explain it.
	if (ctx.text) {
		try {
			fs.appendFileSync(
				path.join(log.LOG_DIR, 'profile-save.log'),
				`${new Date().toISOString()} ${ctx.text}
`,
				'utf8'
			);
		} catch (err) {
			log.error(`could not record profile/save body: ${(err as Error).message}`);
		}
	}

	const body = ctx.body;
	const sent = [body?.profile, body?.data, body].find(
		(candidate) => candidate && typeof candidate === 'object' && candidate.Inventory
	) as Profile | undefined;

	if (!sent) {
		log.warn('profile/save: no profile in the body, nothing stored');
		return ok(null);
	}

	const profile = store.profile();
	const copied = SAVED_KEYS.filter((key) => Object.prototype.hasOwnProperty.call(sent, key));
	// Opaque JSON blobs moved across wholesale; narrowing each key's type
	// here would claim more about the client's payload than we know.
	const target = profile as Record<string, unknown>;
	for (const key of copied) target[key] = sent[key];
	store.save();
	log.info(`profile/save: stored ${copied.join(', ')}`);
	return ok(null);
}

const exact: Record<string, (ctx: RequestContext) => HandlerResult> = {
	'/': () =>
		'Alpha Tarkov Server (alpha-ts) - backend emulator for Escape From Tarkov Alpha 0.1.0.1191',

	// --- launcher -----------------------------------------------------------
	// eft_launcher.exe has its backend host compiled in, so it only reaches us
	// through a hosts-file redirect. Kept so that path works too.
	'/launcher/login': () => ok('ok'),

	// --- session ------------------------------------------------------------
	'/client/game/version/validate': () => ok(null),
	'/client/game/login': login,
	'/client/game/keepalive': () => ok(null),
	// An empty list is not an error to this build - it is the new-player path,
	// and the client answers it by opening its own character creation. See
	// src/character.ts.
	'/client/game/profile/list': () =>
		store.created() ? JSON.stringify(store.document()) : JSON.stringify(ok([])),
	'/client/game/profile/select': profileSelect,

	// --- character creation -------------------------------------------------
	// Recovered by serving an empty profile list and watching what the client
	// asked for next; the paths are encrypted strings in the assembly
	// (_E914._E000(40750 / 40773 / 40881)), so they could not be read, only
	// observed. src/character.ts still recognises these three calls by their
	// bodies, which is how they were answered on the run that revealed them.
	'/client/game/profile/nickname/reserved': () => ok(character.suggestNickname()),
	'/client/game/profile/nickname/validate': (ctx) => {
		const nickname = (ctx.body as { nickname?: unknown } | null)?.nickname;
		const refusal = character.validateNickname(nickname);
		return refusal ? envelope.refuse(refusal) : ok(null);
	},
	'/client/game/profile/create': (ctx) => {
		const body = (ctx.body ?? {}) as { side?: unknown; nickname?: unknown };
		const nickname = String(body.nickname ?? '');
		const refusal = character.validateNickname(nickname);
		if (refusal) return envelope.refuse(refusal);
		// Never overwrite a character that already exists: the client only
		// asks for this when the profile list came back empty, so getting here
		// with a save on disk means something is out of step, and answering
		// with the save is harmless where replacing it is not.
		if (store.created()) {
			log.warn('profile/create asked for, but there is already a character - returning it');
			return ok(store.profile());
		}
		return ok(character.create(String(body.side ?? 'Usec'), nickname));
	},
	'/client/profile/status': profileStatus,
	'/client/game/profile/items/moving': (ctx) => inventory.apply(ctx.body?.data),
	'/client/game/profile/save': profileSave,

	// --- alpha-ts's own control channel -------------------------------------
	// Not part of the client's API. The server keeps the profile in memory and
	// writes it out as it goes, so a tool that edits profiles/profile.json
	// under a running server has its work undone by the next save. tools/
	// profile.ts calls this after writing, and the server re-reads the file.
	// The client must still be restarted: it was handed the old profile at
	// login and never asks again.
	'/alpha-ts/reload': () => {
		store.reload();
		const p = store.profile();
		log.info(`profile re-read from disk: ${p.Info?.Nickname} (${p._id})`);
		return ok({ nickname: p.Info?.Nickname ?? null, items: p.Inventory.items.length });
	},

	// --- static game data ---------------------------------------------------
	'/client/items': () => data.raw('items.json'),
	'/client/items/characteristics': () => data.raw('characteristics.json'),
	'/client/globals': () => data.raw('globals.json'),
	// Served through src/bots.ts, which puts the bot waves back in. EmuTarkov
	// served an empty array, which is half of why offline raids were empty.
	'/client/locations': () => bots.locationsJson(),
	'/client/handbook/templates': () => data.raw('templates.json'),
	// Must carry {"Templates":[]} at the very least: the client assigns this
	// straight over its own GlobalTemplates list (MainApplication.cs:317), so a
	// missing key replaces an empty list with null and the trader screen dies
	// enumerating it.
	'/client/quest/list': () => data.raw('quest_list.json'),
	'/client/game/bot/generate': () => data.raw('bot_generate.json'),
	'/client/server/list': () => data.raw('serverList.json'),
	// Served through src/traders.ts, which guarantees the `standing` object
	// the client dereferences without checking.
	'/client/trading/api/getTradersList': () => traders.listJson(),
	// Build 0.1.0.1191 asks for weather2; weather is kept for older builds.
	'/client/weather': weather,
	'/client/weather2': weather,

	'/client/languages': () =>
		ok(
			[
				{ ShortName: 'en', Name: 'English' },
				{ ShortName: 'ru', Name: 'Русский' }
			],
			{ crc: 0 }
		),

	// --- social -------------------------------------------------------------
	'/client/friend/list': () => ok({ Friends: [], Ignore: [], InIgnoreList: [] }),
	'/client/friend/request/list/inbox': () => ok([]),
	'/client/friend/request/list/outbox': () => ok([]),
	'/client/mail/dialog/list': () => ok([])
};

interface Route {
	re: RegExp;
	handler: RouteHandler;
}

const patterns: Route[] = [
	{ re: /^\/client\/menu\/locale\/[A-Za-z-]+$/, handler: menuLocale },
	{ re: /^\/client\/locale\/[A-Za-z-]+$/, handler: () => data.raw('locale_en.json') },

	{
		re: /^\/client\/trading\/api\/getTraderAssort\/(?:trader\/)?(.+)$/,
		handler: (_ctx, m) => {
			const file = `assort/${data.safeName(m[1])}.json`;
			if (!data.exists(file)) {
				log.warn(`no assort for trader ${m[1]}`);
				return ok({ items: [] });
			}
			// Served with real prices filled into barter_scheme; the file on
			// disk keeps EmuTarkov's 1-rouble-for-everything untouched.
			return economy.pricedAssort(file);
		}
	},
	{
		re: /^\/client\/trading\/api\/getUserAssortPrice\/(?:trader\/)?(.+)$/,
		handler: (_ctx, m) => {
			// What the trader pays, worked out from what the player is
			// actually holding. EmuTarkov shipped this as a static file keyed
			// by the starting profile's item ids, so anything carried out of a
			// raid was worth nothing.
			return ok(economy.sellOffers());
		}
	},
	{
		re: /^\/client\/trading\/api\/getTrader\/(.+)$/,
		handler: (_ctx, m) => traders.one(data.safeName(m[1]))
	},

	/**
	 * The notifier is a long poll, and the one channel the client reads as
	 * PLAIN TEXT - its message pump parses the body directly, so a deflated
	 * payload shows up as the zlib header:
	 *   notification manager received message: x\x9c\x8b...
	 *   notification parse exception: : Illegal JSON sequence
	 *
	 * An empty object is valid JSON but still not enough - it throws on a
	 * missing key before anything is dispatched. The two fields it wants are
	 * on NOTIFIER_PING above, along with how they were found.
	 */
	{ re: /^\/push\/notifier\/get\//, handler: () => ({ plain: NOTIFIER_PING, holdMs: 15000 }) },

	// Avatars and banners used to come from BSG's CDN; that host is long gone.
	// The client sometimes builds these with a doubled slash, e.g.
	// "//uploads/CONTENT/banners/SYS1.jpg", so match a run of them.
	{ re: /^\/+files\//, handler: () => REDIRECT },
	{ re: /^\/+uploads\//, handler: () => REDIRECT }
];

/** Returns a handler result, or undefined when nothing matches. */
export function dispatch(ctx: RequestContext): HandlerResult {
	const url = ctx.url;
	if (Object.prototype.hasOwnProperty.call(exact, url)) {
		return exact[url](ctx);
	}
	for (const route of patterns) {
		const m = url.match(route.re);
		if (m) return route.handler(ctx, m);
	}
	// The client's character creation calls three endpoints whose paths are
	// encrypted in the assembly. They are recognised by their bodies instead,
	// and only while there is no character yet.
	// The launcher page and its controls, which are read by a browser rather
	// than by the game. See src/launcher.ts.
	const page = launcher.handle(ctx);
	if (page !== undefined) return page;

	return character.handleUnknown(ctx);
}
