import fs from 'node:fs';
import path from 'node:path';

import cfg from './config.ts';
import * as data from './data.ts';
import * as log from './log.ts';
import * as store from './profile.ts';
import * as inventory from './inventory.ts';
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

export function ok<T>(payload?: T, extra?: Record<string, unknown>): Envelope<T | null> {
	return {
		err: 0,
		errmsg: null,
		data: payload === undefined ? null : payload,
		...(extra ?? {})
	};
}

/** The URL the client itself must dial back on. */
function backendUrl(): string {
	const host = cfg.host === '0.0.0.0' || cfg.host === '::' ? '127.0.0.1' : cfg.host;
	return `http://${host}:${cfg.port}`;
}

function now(): number {
	return Math.floor(Date.now() / 1000);
}

function trader(id: string) {
	return ok({
		_id: id,
		working: true,
		name: id,
		surname: id,
		nickname: id,
		location: '',
		avatar: `/files/trader/avatar/${id}.jpg`,
		balance_rub: 80000000,
		balance_dol: 80000000,
		balance_eur: 80000000,
		display: true,
		discount: 0,
		discount_end: 0,
		buyer_up: false,
		currency: 'RUB',
		supply_next_time: now() + 3600,
		repair: {
			availability: true,
			quality: '1.2',
			excluded_id_list: [],
			excluded_category: [],
			currency: '5449016a4bdc2d6f028b456f',
			currency_coefficient: 1,
			price_rate: 0
		},
		insurance: {
			availability: true,
			min_payment: 0,
			min_return_hour: 24,
			max_return_hour: 36,
			max_storage_time: 72,
			excluded_category: []
		},
		gridHeight: 1000,
		loyalty: {
			currentLevel: 4,
			currentStanding: 1,
			currentSalesSum: 0,
			loyaltyLevels: {
				0: { minLevel: 1, minSalesSum: 0, minStanding: 0 },
				1: { minLevel: 1, minSalesSum: 0, minStanding: 0 },
				2: { minLevel: 1, minSalesSum: 0, minStanding: 0 },
				3: { minLevel: 1, minSalesSum: 0, minStanding: 0 }
			}
		},
		sell_category: []
	});
}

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

function menuLocale() {
	return ok(
		{
			menu: {
				NEXT: 'NEXT',
				'Escape from Tarkov': 'ESCAPE FROM TARKOV',
				'Servers are currently at full capacity': 'Servers are currently at full capacity',
				EXIT: 'EXIT',
				'REMEMBER ACCOUNT': 'REMEMBER ACCOUNT',
				AUTHORIZATION: 'AUTHORIZATION',
				'Profile data loading...': 'Profile data loading...',
				'{0} Beta version': '{0} | Alpha Tarkov Server',
				'DOWN: ': 'DOWN: ',
				'LEFT: ': 'LEFT: ',
				'RIGHT: ': 'RIGHT: '
			}
		},
		{ crc: 0 }
	);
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
	if (ctx.text) {
		try {
			fs.writeFileSync(path.join(log.LOG_DIR, 'profile-save.json'), ctx.text, 'utf8');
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
	'/client/game/profile/list': () => JSON.stringify(store.document()),
	'/client/game/profile/select': profileSelect,
	'/client/profile/status': profileStatus,
	'/client/game/profile/items/moving': (ctx) => inventory.apply(ctx.body?.data),
	'/client/game/profile/save': profileSave,

	// --- static game data ---------------------------------------------------
	'/client/items': () => data.raw('items.json'),
	'/client/items/characteristics': () => data.raw('characteristics.json'),
	'/client/globals': () => data.raw('globals.json'),
	'/client/locations': () => data.raw('locations.json'),
	'/client/handbook/templates': () => data.raw('templates.json'),
	// Must carry {"Templates":[]} at the very least: the client assigns this
	// straight over its own GlobalTemplates list (MainApplication.cs:317), so a
	// missing key replaces an empty list with null and the trader screen dies
	// enumerating it.
	'/client/quest/list': () => data.raw('quest_list.json'),
	'/client/game/bot/generate': () => data.raw('bot_generate.json'),
	'/client/server/list': () => data.raw('serverList.json'),
	'/client/trading/api/getTradersList': () => data.raw('traderList.json'),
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
			return data.raw(file);
		}
	},
	{
		re: /^\/client\/trading\/api\/getUserAssortPrice\/(?:trader\/)?(.+)$/,
		handler: (_ctx, m) => {
			const file = `prices/${data.safeName(m[1])}.json`;
			if (!data.exists(file)) {
				log.warn(`no price list for trader ${m[1]}`);
				return ok({});
			}
			return data.raw(file);
		}
	},
	{
		re: /^\/client\/trading\/api\/getTrader\/(.+)$/,
		handler: (_ctx, m) => trader(data.safeName(m[1]))
	},

	/**
	 * The notifier is a long poll, and the one channel the client reads as
	 * PLAIN TEXT - its message pump parses the body directly, so a deflated
	 * payload shows up as the zlib header:
	 *   notification manager received message: x\x9c\x8b...
	 *   notification parse exception: : Illegal JSON sequence
	 * The notification DTO could not be recovered (the type names and the log
	 * strings are both encrypted), so this holds the request open and then
	 * answers with an empty object: valid JSON that sets no field, rather
	 * than a guessed event the client might act on.
	 */
	{ re: /^\/push\/notifier\/get\//, handler: () => ({ plain: '{}', holdMs: 15000 }) },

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
	return undefined;
}
