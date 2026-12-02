/**
 * Character creation - the client's own, not ours.
 *
 * An empty profile list is not an error to this build, it is the new-player
 * path. `MainApplication.cs:1300`:
 *
 *     if (result.Value == null || result.Value.Length <= 0)
 *         this._E001._E007();                              // create a character
 *     else
 *         this._E001.StartCoroutine(this._E001._E008());   // go to the menu
 *
 * `_E007()` hands over to `_E61B` (`-.cs:65299`), which walks three screens -
 * WelcomeScreen, SetNicknameScreen, SideSelectionScreen - and makes three
 * backend calls (`-.cs:69287`):
 *
 *     _E261 -> Result<string>    a nickname to start the screen with
 *     _E260 -> error string      is this nickname acceptable
 *     _E263 -> Result<Profile>   make it; body { side, nickname }
 *
 * The three URLs are `_E914._E000(40750 / 40773 / 40881)` and `_E914` is the
 * runtime string decryptor: a Reflection.Emit method built behind control-flow
 * flattening, so the paths exist only in the running process. They did not
 * need decrypting. The three calls are told apart by their bodies, which
 * survive obfuscation intact because they are anonymous types and their
 * property names are what goes on the wire (`-.cs:86720`, `-.cs:86756`):
 *
 *     { "nickname": "..." }                 validate
 *     { "side": "Usec", "nickname": "..." } create
 *     (no body at all)                      suggest
 *
 * So `handleUnknown` sniffs the body of any endpoint we do not recognise while
 * there is no character yet, and answers accordingly. The URLs land in
 * logs/unhandled.log on the way past, which is how they get documented.
 *
 * Errors come back the way the client reads them (`-.cs:21663`):
 * `Error = (err == 0) ? null : errmsg`, and the nickname screen shows that
 * string as the reason a name was refused.
 */

import fs from 'node:fs';
import path from 'node:path';

import cfg from './config.ts';
import * as log from './log.ts';
import * as store from './profile.ts';
import { ok, refuse } from './envelope.ts';
import type { HandlerResult, Profile, RequestContext } from './types.ts';

/** EPlayerSide is a flags enum (`EFT/EPlayerSide.cs`). */
export const SIDES: Record<string, number> = { usec: 1, bear: 2, savage: 4 };
export const SIDE_NAMES: Record<number, string> = { 1: 'USEC', 2: 'BEAR', 4: 'Scav' };

/**
 * `Profile.Customization` is a `Dictionary<EBodyModelPart, ResourceKey>`
 * (`-.cs:53338`) and EBodyModelPart is exactly Body, Feet, Head, Hands. These
 * are the client's own bundles under StreamingAssets/Windows/.
 */
const PREFABS = 'assets/content/characters/character/prefabs';
export const LOOKS: Record<string, Record<string, string>> = {
	usec: {
		Head: `${PREFABS}/usec_head.bundle`,
		Body: `${PREFABS}/usec_body.bundle`,
		Feet: `${PREFABS}/usec_feet.bundle`,
		Hands: 'assets/content/hands/usec/usec_hands_skin.bundle'
	},
	bear: {
		Head: `${PREFABS}/bear_head.bundle`,
		Body: `${PREFABS}/bear_body.bundle`,
		Feet: `${PREFABS}/bear_feet.bundle`,
		Hands: 'assets/content/hands/bear/bear_hands_skin.bundle'
	},
	scav: {
		Head: `${PREFABS}/wild_head_1.bundle`,
		Body: `${PREFABS}/wild_body_1.bundle`,
		Feet: `${PREFABS}/wild_feet_1.bundle`,
		Hands: 'assets/content/hands/wild/wild_body_1_firsthands.bundle'
	}
};

/** Which set of bundles a side wears. */
export function lookForSide(side: number): string {
	if (side === SIDES.bear) return 'bear';
	if (side === SIDES.savage) return 'scav';
	return 'usec';
}

export function bundleRoot(): string {
	return path.join(
		cfg.clientDir ?? '',
		'Escape from Tarkov Alpha_Data',
		'StreamingAssets',
		'Windows'
	);
}

/**
 * Writes the four bundle paths for a look into a profile.
 *
 * Each one is checked against the client's own files when clientDir is known,
 * because a customization path that resolves to nothing is not an error in the
 * menu - it is a crash on the first frame of a raid.
 */
export function applyLook(profile: Profile, look: string): string[] {
	const parts = LOOKS[look];
	if (!parts) throw new Error(`no such look: ${look}`);

	const root = bundleRoot();
	const missing = cfg.clientDir
		? Object.values(parts).filter((rel) => !fs.existsSync(path.join(root, rel)))
		: [];

	const customization: Record<string, { path: string; rcid: string | null }> = {};
	for (const [part, rel] of Object.entries(parts)) customization[part] = { path: rel, rcid: null };
	profile.Customization = customization;
	return missing;
}

const NAMES = [
	'Operative', 'Ranger', 'Jaeger', 'Nomad', 'Sokol', 'Gunner', 'Medved',
	'Voron', 'Strelok', 'Kashtan', 'Tracer', 'Pathfinder'
];

/** What the nickname screen opens with. The client shows it, the player edits it. */
export function suggestNickname(): string {
	const name = NAMES[Math.floor(Math.random() * NAMES.length)];
	return `${name}${Math.floor(Math.random() * 900) + 100}`;
}

/** null when the name is fine; otherwise the reason, which the client shows. */
export function validateNickname(nickname: unknown): string | null {
	if (typeof nickname !== 'string' || nickname.trim() !== nickname || nickname.length < 3) {
		return 'The nickname must be at least 3 characters long';
	}
	if (nickname.length > 15) return 'The nickname must be at most 15 characters long';
	if (!/^[A-Za-z0-9 ._-]+$/.test(nickname)) {
		return 'The nickname may use letters, digits, space, dot, underscore and dash only';
	}
	return null;
}

/**
 * Builds the character on top of data/list.json - the starting kit, stash and
 * money stay what the template says, and the three things the client's screens
 * actually collected are applied over it.
 */
export function create(side: string, nickname: string): Profile {
	const sideValue = SIDES[String(side).toLowerCase()] ?? SIDES.usec;
	const profile = store.profile();

	profile.Info = { ...(profile.Info ?? {}), Nickname: nickname, Side: sideValue };
	const look = lookForSide(sideValue);
	const missing = applyLook(profile, look);
	if (missing.length) {
		log.warn(`character: this client has no ${missing.join(', ')} - keeping the paths anyway`);
	}

	store.save();
	log.info(
		`character created: ${nickname}, ${SIDE_NAMES[sideValue]}, ${look} model -> ${store.PROFILE_FILE}`
	);
	return profile;
}

interface CreationBody {
	nickname?: unknown;
	side?: unknown;
}

/**
 * Last chance before an endpoint is written off as unknown: while there is no
 * character, the three creation calls are recognised by their bodies rather
 * than by a URL we were never able to read.
 */
export function handleUnknown(ctx: RequestContext): HandlerResult | undefined {
	if (!cfg.characterCreation || store.created()) return undefined;

	const body = (typeof ctx.body === 'object' && ctx.body !== null ? ctx.body : null) as
		| CreationBody
		| null;

	if (body && typeof body.side === 'string' && typeof body.nickname === 'string') {
		log.info(`character: ${ctx.method} ${ctx.url} is "create" (side + nickname)`);
		const refusal = validateNickname(body.nickname);
		if (refusal) return refuse(refusal);
		return ok(create(body.side, body.nickname));
	}

	if (body && typeof body.nickname === 'string' && body.side === undefined) {
		const refusal = validateNickname(body.nickname);
		log.info(
			`character: ${ctx.method} ${ctx.url} is "validate nickname" - ${body.nickname}: ${refusal ?? 'accepted'}`
		);
		return refusal ? refuse(refusal) : ok(null);
	}

	if (!ctx.text) {
		const suggested = suggestNickname();
		log.info(`character: ${ctx.method} ${ctx.url} is "suggest a nickname" -> ${suggested}`);
		return ok(suggested);
	}

	return undefined;
}
