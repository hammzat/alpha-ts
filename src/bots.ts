/**
 * Bots.
 *
 * EmuTarkov served `"waves": []` for every location and shipped a
 * `client.config.json` with `"BotsCount": -1`. Neither does anything, and
 * between them they are the whole reason an offline raid in this build is
 * empty. What actually drives bots is two things, and this module is both.
 *
 * ## 1. The switch is in client.config.json, under a different name
 *
 * `ApplicationConfig` (`_E5F0`) has no `BotsCount` field at all. It has two:
 *
 *     public int UsecBotCount;
 *     public int SavageBotCount;
 *
 * and `MainApplication._E000` reduces them to a single boolean
 * (`MainApplication.cs:1776`):
 *
 *     _botsEnabled = applicationConfig.UsecBotCount > 0
 *                 || applicationConfig.SavageBotCount > 0;
 *
 * The two counts are then passed to `LocalGame._E000` as parameters 4 and 5
 * and *never read again* - the method stores every other argument and drops
 * those. So they are an on/off switch and nothing more: how many bots a raid
 * gets is decided entirely by the waves below. `BotsCount` being unknown to
 * the deserializer left both at 0, so `_botsEnabled` was false and
 * `_E1F4._E000` returned on its first line without so much as creating a
 * spawner.
 *
 * ## 2. The bots themselves come from the location's `waves`
 *
 * `MainApplication.cs:2314` hands the server's array straight to the raid:
 *
 *     localGame._E002(5, _botsEnabled, EPlayerSide.Savage, _E000.waves, ...)
 *
 * and each wave (`_E193`) is
 *
 *     int time_min, time_max;      // seconds from raid start
 *     int slots_min, slots_max;    // how many bots
 *     string SpawnPoints;          // which BotZone, BY GAMEOBJECT NAME
 *     EPlayerSide BotSide;         // Savage / Usec / Bear
 *
 * `BotsWaveSpawnScenario._E002` rolls `Random.Range(time_min, time_max + 1)`
 * for the start and `Random.Range(slots_min, slots_max + 1)` for the count,
 * then sorts by start time.
 *
 * Nothing else is needed from this server. Bot *profiles* are not fetched -
 * `_E21B._E002` loads them out of the client's own Resources by name
 * (`Savage1`..`Savage6` cycling, `Usec0Profile`/`Usec1Profile`, `BearProfile`),
 * all of which are present in resources.assets. There is no bot endpoint to
 * implement.
 *
 * ## The one thing that has to be exactly right: SpawnPoints
 *
 * When a wave's timer fires, `_E1FA._E004` looks the zone up by name and
 * gives up if it misses - there is no fallback:
 *
 *     BotZone botZone = zones.FirstOrDefault(z => z.name == wave.SpawnAreaName);
 *     if (botZone != null) { spawn } else { Debug.LogError(...) }
 *
 * The zones are whatever `FindObjectsOfType<BotZone>()` finds in the loaded
 * scene, so the valid names are fixed in the build. BSG's own copies of the
 * location definitions - which are in the client, as Resources TextAssets
 * named `factory41`..`factory45`, `bigmap1`..`bigmap5`, `develop1`..`develop5`,
 * and which `LocalGame._E002` loads for the player's spawn areas - carry
 * `"SpawnPoints": ""` in every wave, because the live values came from the
 * backend. So the names had to be recovered from the scenes themselves, by
 * reading the length-prefixed GameObject names out of the level files:
 *
 *     level1  FactoryNavmesh   BotZone
 *     level2  develop          BotZoneMain, BotZoneFar
 *     level5  BigmapNavmesh    ZoneBrige, ZoneCrossRoad, ZoneDormitory,
 *                              ZoneFactory, ZoneGasStation
 *
 * (`ZoneBrige` is misspelled in the build. It is quoted here as it is stored,
 * because a correctly spelled name would match nothing.) Each sits beside the
 * `BornPositions`, `PatrolPoint`, `CoverPoints` and `Links` children that are
 * `BotZone`'s serialized fields, which is what confirms them.
 *
 * `woods` is the one left open. Its scene (level25, the sawmill) carries
 * `CoverPoint` children - bot navigation data - but no GameObject whose name
 * contains "zone" or "bot", so there is no name to aim a wave at. That is an
 * absence of evidence rather than evidence of absence: this search matches on
 * names, and a BotZone component can sit on a GameObject called anything at
 * all. So Woods gets no waves here, and whether it could is unverified.
 * The map itself plays fine - its Resources TextAssets are `Woods1`..`Woods6`,
 * capitalised, unlike every other map's.
 *
 * ## Why the counts stay modest
 *
 * Every bot of every wave is instantiated *before the raid starts*, not when
 * its wave lands (`_E1FA._E001`):
 *
 *     foreach (wave in waves)
 *         for (j = 0; j < wave.BotsCount; j++)
 *             yield return creator._E0B4(wave, pool);
 *
 * `_E0B4` builds a full Player, disables its renderers and parks it in a pool;
 * the wave timer later pulls one out, moves it to a spawn point and switches
 * the renderers back on. So the loading screen pays for every bot in the raid,
 * and the totals here are chosen with that in mind.
 */

import fs from 'node:fs';
import path from 'node:path';

import cfg from './config.ts';
import * as data from './data.ts';
import * as log from './log.ts';
import type { Envelope } from './types.ts';

/** `EPlayerSide` as the wire spells it. */
export type Side = 'Savage' | 'Usec' | 'Bear';

/** `_E18C._E18D._E193`. */
export interface Wave {
	time_min: number;
	time_max: number;
	slots_min: number;
	slots_max: number;
	SpawnPoints: string;
	BotSide: Side;
}

/**
 * The BotZone GameObject names each map actually contains, read out of the
 * scene files. A wave pointing anywhere else spawns nothing.
 */
export const ZONES: Record<string, string[]> = {
	factory4: ['BotZone'],
	bigmap: ['ZoneBrige', 'ZoneCrossRoad', 'ZoneDormitory', 'ZoneFactory', 'ZoneGasStation'],
	develop: ['BotZoneMain', 'BotZoneFar'],
	// Not [] because Woods has no zones - because none could be found by name.
	// See the note above.
	woods: []
};

export interface Preset {
	name: string;
	/** How many waves to lay down across the raid. */
	waves: number;
	slots: [number, number];
	label: string;
}

export const PRESETS: Preset[] = [
	{ name: 'off', waves: 0, slots: [0, 0], label: 'no bots' },
	{ name: 'light', waves: 4, slots: [1, 2], label: "BSG's own: 4 waves of 1-2" },
	{ name: 'normal', waves: 8, slots: [2, 3], label: '8 waves of 2-3' },
	{ name: 'heavy', waves: 12, slots: [3, 4], label: '12 waves of 3-4' }
];

export function preset(name: string): Preset | null {
	return PRESETS.find((p) => p.name === name.toLowerCase()) ?? null;
}

/**
 * Lays waves across a raid, one zone after another.
 *
 * The first lands at 30 seconds - late enough that the player is on their feet
 * - and the last at 70% of the raid, so a wave is never scheduled past the
 * point where everyone has extracted. Each window is wide enough that two runs
 * of the same map do not play out identically.
 */
export function generate(locationId: string, presetName: string, side: Side = 'Savage'): Wave[] {
	const spec = preset(presetName);
	if (!spec || spec.waves === 0) return [];

	const zones = ZONES[locationId] ?? [];
	if (zones.length === 0) return [];

	// Capped, because `develop` declares escape_time_limit 999 and would
	// otherwise have its last wave land eleven hours in.
	const minutes = Math.min(Number(location(locationId)?.escape_time_limit) || 40, 25);
	const last = Math.max(120, Math.round(minutes * 60 * 0.7));
	const first = 30;
	const step = spec.waves > 1 ? (last - first) / (spec.waves - 1) : 0;

	const waves: Wave[] = [];
	for (let i = 0; i < spec.waves; i++) {
		const at = Math.round(first + step * i);
		waves.push({
			time_min: at,
			time_max: at + Math.round(Math.max(20, step * 0.6)),
			slots_min: spec.slots[0],
			slots_max: spec.slots[1],
			SpawnPoints: zones[i % zones.length]!,
			BotSide: side
		});
	}
	return waves;
}

type RawLocation = Record<string, unknown> & { Id?: string; waves?: unknown };

function document(): Envelope<{ locations: Record<string, RawLocation>; paths?: unknown }> {
	return data.json('locations.json');
}

function location(id: string): RawLocation | undefined {
	return Object.values(document().data.locations).find((l) => l.Id === id);
}

/** Hand-written waves win over the presets, the way data always does here. */
function override(locationId: string): Wave[] | null {
	const file = path.join(cfg.ROOT, 'data', 'waves.json');
	let doc: Record<string, Wave[]>;
	try {
		doc = JSON.parse(fs.readFileSync(file, 'utf8')) as Record<string, Wave[]>;
	} catch (err) {
		if ((err as NodeJS.ErrnoException).code !== 'ENOENT') {
			log.warn(`data/waves.json is not valid JSON, ignoring it: ${(err as Error).message}`);
		}
		return null;
	}
	return Array.isArray(doc[locationId]) ? doc[locationId]! : null;
}

/** Drops waves aimed at a zone this map does not have, and says so once. */
function validate(locationId: string, waves: Wave[]): Wave[] {
	const zones = ZONES[locationId];
	if (!zones) return waves;
	const good: Wave[] = [];
	const bad: string[] = [];
	for (const wave of waves) {
		if (zones.includes(wave.SpawnPoints)) good.push(wave);
		else bad.push(wave.SpawnPoints || '(empty)');
	}
	if (bad.length) {
		log.warn(
			`${locationId}: ${bad.length} wave(s) aimed at a zone this map has no BotZone for (${[...new Set(bad)].join(', ')}); ` +
				`it has ${zones.length ? zones.join(', ') : 'none at all'}. The client would log an error and spawn nobody, so they are dropped.`
		);
	}
	return good;
}

export function wavesFor(locationId: string): Wave[] {
	const hand = override(locationId);
	if (hand) return validate(locationId, hand);
	return validate(locationId, generate(locationId, cfg.bots.preset));
}

/** `/client/locations`, with the waves put back in. */
export function locationsJson(): string {
	const doc = document();
	let total = 0;
	for (const loc of Object.values(doc.data.locations)) {
		const waves = loc.Id ? wavesFor(loc.Id) : [];
		loc.waves = waves;
		total += waves.reduce((n, w) => n + w.slots_max, 0);
	}
	if (total > 0) log.info(`locations: waves for up to ${total} bots`);
	return JSON.stringify(doc);
}

/* ---------------------------------------------------------------- *
 * The switch, which lives in the client's own config file.
 * ---------------------------------------------------------------- */

export interface Switch {
	path: string;
	enabled: boolean;
	savage: number;
	usec: number;
	/** Set when the file still carries EmuTarkov's non-existent field. */
	bogusKey: boolean;
}

function clientConfigPath(): string {
	return path.join(cfg.clientDir ?? '', 'client.config.json');
}

export function readSwitch(): Switch | null {
	const file = clientConfigPath();
	let doc: Record<string, unknown>;
	try {
		doc = JSON.parse(fs.readFileSync(file, 'utf8')) as Record<string, unknown>;
	} catch {
		return null;
	}
	const savage = Number(doc.SavageBotCount ?? 0);
	const usec = Number(doc.UsecBotCount ?? 0);
	return {
		path: file,
		enabled: savage > 0 || usec > 0,
		savage,
		usec,
		bogusKey: 'BotsCount' in doc
	};
}

/**
 * Flips the client switch.
 *
 * The numbers are only read as `> 0`, so they carry no meaning beyond on and
 * off; 1 is as true as 100. EmuTarkov's `BotsCount` is removed when found,
 * since leaving a field the deserializer ignores next to the two it reads is
 * how this was missed for years.
 */
export function setSwitch(on: boolean): Switch {
	const file = clientConfigPath();
	const doc = JSON.parse(fs.readFileSync(file, 'utf8')) as Record<string, unknown>;
	delete doc.BotsCount;
	doc.SavageBotCount = on ? 1 : 0;
	doc.UsecBotCount = 0;
	fs.writeFileSync(file, JSON.stringify(doc, null, 2) + '\n', 'utf8');
	const next = readSwitch();
	if (!next) throw new Error(`could not read back ${file}`);
	return next;
}
