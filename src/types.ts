/**
 * The wire contract of Escape From Tarkov Alpha 0.1.0.1191, as recovered from
 * the client's own assemblies. Where a type here contradicts EmuTarkov's data,
 * the client code is the authority and `docs/findings.md` cites the line.
 *
 * The shipped dataset is EmuTarkov's and is only loosely consistent, so the
 * game-data types stay permissive: they pin the fields this server reads or
 * the client is known to require, and tolerate the rest.
 */

// ---------------------------------------------------------------------------
// Envelope
// ---------------------------------------------------------------------------

/**
 * Every response the client parses is wrapped like this. `err` is checked
 * before `data` is touched, and a non-zero value surfaces `errmsg` in the UI.
 */
export interface Envelope<T = unknown> {
	err: number;
	errmsg: string | null;
	data: T;
	/** Present on a few endpoints. The client never verifies it. */
	crc?: number;
}

/** `{ path, rcid }` - a bundle and the name of an asset inside it. */
export interface ResourceKey {
	path: string;
	rcid: string;
}

// ---------------------------------------------------------------------------
// Locations
// ---------------------------------------------------------------------------

/** `LocationRules` is an enum in the client (-.cs:20814), so it goes on the
 * wire as one of these names. EmuTarkov sent `false`, which cannot bind. */
export type LocationRules = 'Normal' | 'AvoidOwnPmc' | 'AvoidAllPmc';

/**
 * The Location DTO (-.cs:20820). The collection fields are the dangerous
 * ones: the client enumerates them, and a missing key arrives as null rather
 * than as an empty collection - see the `ItemPresets` and `quest/list` write-
 * ups in docs/findings.md. They are therefore required here, so that an
 * omission is a type error rather than a crash in the game.
 */
export interface Location {
	_id: string;
	_Id: string;
	Id: string;
	Enabled: boolean;
	Locked: boolean;
	Name: string;
	Description: string;
	/**
	 * The scene preset. `rcid` must be the bundle's own container key - a
	 * lowercase full path such as
	 * `assets/content/locations/_presets/factory.scenespreset.asset`. The
	 * loader lowercases whatever it is given and normalises it before use, so
	 * a bare mixed-case asset name never resolves, and an empty string makes
	 * it derive a name from the bundle path instead ("maps/woods_preset")
	 * and fail.
	 */
	Scene: ResourceKey;
	Preview: ResourceKey;
	Area: number;
	RequiredPlayerLevel: number;
	session_duration_minutes: number;
	surv_gather_minutes: number;
	sav_gather_minutes: number;
	exit_count: number;
	exit_access_time: number;
	exit_time: number;
	escape_time_limit: number;
	MinPlayers: number;
	MaxPlayers: number;
	AveragePlayerLevel: number;
	AveragePlayTime: number;
	Rules: LocationRules;
	IsSecret: boolean;
	IconX: number;
	IconY: number;
	filter_ex: string[];
	waves: unknown[];
	limits: unknown[];
	Banners: unknown[];
	SpawnAreas: unknown[];
	/** `_E181 : List<_E17E>` (-.cs:20535) - a list, so `[]`, never `{}`. */
	Loot: unknown[];
	points: Record<string, unknown>;
	doors: Record<string, unknown>;
	containers: Record<string, unknown>;
}

export interface LocationsPayload {
	locations: Record<string, Location>;
	paths: Array<{ Source: string; Destination: string }>;
}

// ---------------------------------------------------------------------------
// Weather
// ---------------------------------------------------------------------------

/**
 * `JsonType.LocationWeatherTime`. The nested weather node is written by a
 * surrogate (`_E5DD : _E079<_E5DC>`, -.cs:64558) whose own field names are
 * the wire format - the runtime names on `_E5DC` never appear here.
 */
export interface WeatherPayload {
	weather: {
		/** `yyyy-MM-dd HH:mm:ss`; fed to DateTime.ParseExact (-.cs:64601). */
		time: string;
		cloud: number;
		wind_speed: number;
		wind_direction: number;
		wind_gustiness: number;
		rain: number;
		rain_intensity: number;
		fog: number;
		temp: number;
		pressure: number;
		MainWindPositionX: number;
		MainWindPositionY: number;
		MainWindDirectionX: number;
		MainWindDirectionY: number;
		TopWindPositionX: number;
		TopWindPositionY: number;
		TopWindDirectionX: number;
		TopWindDirectionY: number;
		LyingWater: number;
	};
	/**
	 * Must stay below ~4.9: GetCurrentLocationTime (-.cs:69075) multiplies
	 * ticks-since-year-1 by this on its first call, and anything larger
	 * overflows DateTime.MaxValue once per frame.
	 */
	acceleration: number;
	date: string;
	/** Time of day only - the client runs TimeSpan.Parse on it (-.cs:69069). */
	time: string;
}

// ---------------------------------------------------------------------------
// Items
// ---------------------------------------------------------------------------

export interface ItemProps {
	Width?: number;
	Height?: number;
	ExtraSizeLeft?: number;
	ExtraSizeRight?: number;
	ExtraSizeUp?: number;
	ExtraSizeDown?: number;
	/**
	 * The trader price. Not the same number as the handbook's `Price`, which
	 * is a flea-market style figure several times higher - see src/economy.ts.
	 */
	CreditsPrice?: number;
	/** The asset bundle. A path with no file behind it kills the raid loader. */
	Prefab?: ResourceKey;
	/**
	 * The cells a container holds. This is the **only** place the client learns
	 * how big a container is - it builds the grid straight from `cellsH` and
	 * `cellsV` (`-.cs:28212`), and nothing on the wire can override it. The
	 * stash size is therefore a property of the stash item's template, which
	 * is how this build does pre-order editions: four stash templates, 10x20
	 * to 10x60. See src/stash.ts.
	 */
	Grids?: Array<{ _name?: string; _props?: { cellsH?: number; cellsV?: number } }>;
	[key: string]: unknown;
}

export interface ItemTemplate {
	_id: string;
	_name: string;
	_parent?: string;
	_type?: string;
	_props?: ItemProps;
	[key: string]: unknown;
}

/** A cell in a grid container. `r` is the rotation. */
export interface ItemLocation {
	x: number;
	y: number;
	r?: number | 'Vertical' | 'Horizontal';
	rotation?: number | 'Vertical' | 'Horizontal';
	[key: string]: unknown;
}

export interface ItemUpd {
	StackObjectsCount?: number;
	Foldable?: { Folded: boolean };
	Togglable?: { On: boolean };
	[key: string]: unknown;
}

/**
 * One item in an inventory or a trader's assortment. Items form a tree
 * through `parentId`, and `slotId` says which socket of the parent they sit
 * in; a slot index is a number rather than a cell.
 */
export interface InventoryItem {
	_id: string;
	_tpl: string;
	parentId?: string;
	slotId?: string;
	location?: ItemLocation | number;
	upd?: ItemUpd;
	[key: string]: unknown;
}

// ---------------------------------------------------------------------------
// Profile
// ---------------------------------------------------------------------------

export interface Note {
	Time: number;
	Text: string;
}

export interface QuestRecord {
	qid: string;
	startTime: number;
	/** 1 unaccepted, 2 accepted, 3 failed, 4 completed. */
	status: number;
}

export interface Inventory {
	items: InventoryItem[];
	stash: string;
	equipment?: string;
	[key: string]: unknown;
}

/** A current/maximum pair, as the client's LimitedValue serializes. */
export interface Gauge {
	CurrAndMaxValue?: { CurrentValue?: number; MaxValue?: number };
	[key: string]: unknown;
}

/**
 * What the client knows about the character's body. It is written back at the
 * end of every raid and read at the start of the next one, so a death stored
 * here is permanent unless the server mends it - see src/raid.ts.
 */
export interface Health {
	IsAlive?: boolean;
	DestroyedParts?: string[];
	EffectInfoList?: unknown[];
	StimulatorInfoList?: unknown[];
	BodyPartsHealth?: Record<string, Gauge>;
	HydrationLimitedValue?: Gauge;
	EnergyLimitedValue?: Gauge;
	[key: string]: unknown;
}

export interface Profile {
	Health?: Health;
	_id: string;
	/**
	 * `Profile.AccountId` (`EFT/Profile.cs:193`), a string, and read by exactly
	 * one thing in the whole client: AlphaClientWatermark, which draws it above
	 * the nickname. Nothing else in this build touches it.
	 */
	aid?: string;
	Info?: { Nickname?: string; Experience?: number; [key: string]: unknown };
	Inventory: Inventory;
	/** A holder object around the list, not a bare array. */
	Notes?: { Notes: Note[] };
	Quests?: QuestRecord[];
	Encyclopedia?: Record<string, boolean>;
	TraderStandings?: Record<string, { standing: number; [key: string]: unknown }>;
	[key: string]: unknown;
}

export type ProfileDocument = Envelope<Profile[]>;

// ---------------------------------------------------------------------------
// Inventory actions
// ---------------------------------------------------------------------------

/** What `/client/game/profile/items/moving` returns. */
export interface MovingResult {
	err: number;
	errmsg: string | null;
	data: {
		items: {
			new: InventoryItem[];
			change: InventoryItem[];
			del: Array<{ _id: string }>;
		};
		badRequest: Array<{ index: number; err: number; errmsg: string }>;
		quests: unknown[];
		ragFairOffers: unknown[];
	};
}

/**
 * One entry of a moving batch. The client sends a heterogeneous array, so
 * this is the union of every field any action uses; each handler reads only
 * its own.
 */
export interface ActionBody {
	Action: string;
	item?: string;
	to?: { id: string; container: string; location?: ItemLocation };
	container?: { id: string; container: string; location?: ItemLocation };
	with?: string;
	count?: number;
	value?: boolean;
	qid?: string | number;
	index?: number;
	note?: { Time?: number; Text?: string };
	/** Trading: `buy_from_trader` or `sell_to_trader`. */
	type?: string;
	tid?: string;
	item_id?: string;
	[key: string]: unknown;
}

/** `false` means "nothing changed", so the profile is not written. */
export type ActionHandler = (body: ActionBody, out: MovingResult) => boolean | void;

// ---------------------------------------------------------------------------
// Routing
// ---------------------------------------------------------------------------

export interface RequestContext {
	/** Path only, query string stripped. */
	url: string;
	rawUrl: string;
	method: string;
	/** Parsed body, or null when there was none or it was not JSON. */
	body: any;
	text: string;
	/** Lower-cased request headers. Only the launcher's CSRF guard reads them. */
	headers?: Record<string, string | string[] | undefined>;
}

/**
 * A response the server must send uncompressed. Only the notifier needs it:
 * that channel's pump parses the body as text instead of inflating it.
 * `holdMs` keeps the long poll open rather than answering at once.
 */
export interface PlainResponse {
	plain: string;
	holdMs?: number;
}

/**
 * A response for the launcher page, which is read by a browser rather than by
 * the game: a real content type and no deflate.
 */
export interface WebResponse {
	web: string | Buffer;
	type: string;
	status?: number;
}

/** The marker a handler returns to redirect to the dead CDN. */
export interface RedirectResponse {
	redirect: true;
}

/** `undefined` means no route matched, and the caller logs it. */
export type HandlerResult =
	| string
	| Envelope<unknown>
	| MovingResult
	| PlainResponse
	| WebResponse
	| RedirectResponse
	| Record<string, unknown>
	| undefined;

export type RouteHandler = (ctx: RequestContext, match: RegExpMatchArray) => HandlerResult;

export interface Config {
	port: number;
	host: string;
	taxonomy: number;
	sessionCookie: string;
	stash: { width: number; height: number };
	logRequests: boolean;
	logBodies: boolean;
	deadFileRedirect: string;
	/**
	 * Let the client create the character itself. With no save on disk the
	 * server reports an empty profile list, which is the client's own
	 * new-player path: Welcome -> nickname -> side. Set false to go back to
	 * being handed a ready-made character seeded from data/list.json.
	 */
	characterCreation: boolean;
	clientDir?: string;
	account?: { email?: string; password?: string };
	/**
	 * How busy an offline raid is. The preset lays the waves down; a
	 * data/waves.json, when present, overrides it per location. See
	 * src/bots.ts - the matching on/off switch lives in the client's own
	 * client.config.json, not here.
	 */
	bots: { preset: string };
	/**
	 * Coming back from a raid. `heal` puts the character back on their feet -
	 * alive, every part at its maximum, no destroyed limbs. Without it a death
	 * is permanent, because the client stores IsAlive in the profile and nothing
	 * in it ever heals one. See src/raid.ts.
	 */
	raid: { heal: boolean };
	/** Absolute path of the project root. */
	ROOT: string;
}
