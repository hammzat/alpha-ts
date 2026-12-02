/**
 * Coming back from a raid.
 *
 * When a raid ends, `MainApplication._E012`'s completion does this
 * (`MainApplication.cs:2300`):
 *
 *     if (_localGameSaveResults && result.Succeed)
 *         _backEnd.Session._E281(profile, result.Value0, () => _E013(...));
 *
 * `_E281` is `POST /client/game/profile/save`, carrying `{"profile": {...}}` -
 * the whole profile as the client has it at the end of the raid, including
 * whatever was picked up, spent or left behind. Right after that the client
 * re-reads `/client/game/profile/list`, so whatever this server stores becomes
 * the truth. `_localGameSaveResults` is `SaveResuls` in client.config.json
 * (spelled that way in the DTO too) and is on by default.
 *
 * Both outcomes report success - `LocalGame._E00B` builds
 * `new Result<ExitStatus, TimeSpan>(status, elapsed)` with no error whether the
 * player extracted, left through the menu or was killed - so the save fires on
 * death as well.
 *
 * ## Which is where this server has to do something BSG's did
 *
 * On death the client posts a profile that says so:
 *
 *     "IsAlive": false, "DestroyedParts": ["LeftLeg"],
 *     "BodyPartsHealth": { "LeftLeg": { "CurrAndMaxValue": { "CurrentValue": 0 ... } } }
 *
 * Stored as sent, that is permanent. Nothing in the client ever heals a
 * profile - `Player._E060` builds the health controller straight from
 * `profile.Health`, so the next raid starts dead with a destroyed leg, and
 * `IsAlive` gates damage entirely:
 *
 *     public void _E1B6(EBodyPart part, float damage, EDamageType type) {
 *         if (IsAlive) { ... ApplyDamage(part, damage, type); }
 *     }
 *
 * so the character is both dead and unkillable. The post-raid heal was the
 * backend's job, and this is it.
 *
 * ## What is deliberately not done
 *
 * No death penalty. Real Tarkov takes everything outside the secure container
 * when you die; here the inventory is stored exactly as the client sent it,
 * which in this build means a death costs you nothing. That is a choice, not an
 * oversight - this is a single-player server for a dead build, and losing a
 * stash to a scav with no way to earn it back is not interesting. Turn the heal
 * off with `raid.heal` in config.json if you want the bruises to stick; there
 * is no switch for taking the gear, because the client never sends a profile
 * that has lost it.
 */

import fs from 'node:fs';
import path from 'node:path';

import cfg from './config.ts';
import * as log from './log.ts';
import * as store from './profile.ts';
import { ok } from './envelope.ts';
import type { Envelope, Gauge, Profile, RequestContext } from './types.ts';

/**
 * The keys a profile is known to carry, copied across wholesale.
 *
 * Identity fields (_id, aid, int_id) are deliberately not among them, and
 * anything unrecognised is left as it was.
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

const ROUBLES = '5449016a4bdc2d6f028b456f';

function fill(gauge: Gauge | undefined): boolean {
	const v = gauge?.CurrAndMaxValue;
	if (!v || typeof v.MaxValue !== 'number') return false;
	if (v.CurrentValue === v.MaxValue) return false;
	v.CurrentValue = v.MaxValue;
	return true;
}

/**
 * Puts the character back on their feet: alive, every part at its maximum, no
 * destroyed limbs, no lingering effects. Returns what it had to change, so the
 * log can say whether the raid actually hurt.
 */
export function heal(profile: Profile): string[] {
	const health = profile.Health;
	if (!health) return [];
	const fixed: string[] = [];

	if (health.IsAlive === false) {
		health.IsAlive = true;
		fixed.push('revived');
	}
	if (health.DestroyedParts?.length) {
		fixed.push(`restored ${health.DestroyedParts.join(', ')}`);
		health.DestroyedParts = [];
	}
	const hurt: string[] = [];
	for (const [part, gauge] of Object.entries(health.BodyPartsHealth ?? {})) {
		if (fill(gauge)) hurt.push(part);
	}
	if (hurt.length) fixed.push(`healed ${hurt.join(', ')}`);
	if (fill(health.HydrationLimitedValue)) fixed.push('water');
	if (fill(health.EnergyLimitedValue)) fixed.push('food');
	if (health.EffectInfoList?.length) {
		health.EffectInfoList = [];
		fixed.push('cleared effects');
	}
	if (health.StimulatorInfoList?.length) {
		health.StimulatorInfoList = [];
		fixed.push('cleared stimulants');
	}
	return fixed;
}

function roubles(profile: Profile): number {
	return profile.Inventory.items
		.filter((it) => it._tpl === ROUBLES)
		.reduce((n, it) => n + Number(it.upd?.StackObjectsCount ?? 0), 0);
}

/**
 * The last body as sent, for when something does not add up. It used to be
 * appended, one whole profile per call, because the shape was unknown and a
 * later call must not erase the one that would explain it. The shape is known
 * now, so this keeps only the latest - a profile is 16 KB and a raid is a
 * frequent event - and the running account lives in the log as one line each.
 */
function record(text: string): void {
	if (!text) return;
	try {
		fs.writeFileSync(path.join(log.LOG_DIR, 'profile-save-last.json'), text, 'utf8');
	} catch (err) {
		log.error(`could not record the profile/save body: ${(err as Error).message}`);
	}
}

export function save(ctx: RequestContext): Envelope<null> {
	record(ctx.text);

	const body = ctx.body;
	const sent = [body?.profile, body?.data, body].find(
		(candidate) => candidate && typeof candidate === 'object' && candidate.Inventory
	) as Profile | undefined;

	if (!sent) {
		log.warn('profile/save: no profile in the body, nothing stored');
		return ok(null);
	}

	const profile = store.profile();
	const before = {
		items: profile.Inventory.items.length,
		money: roubles(profile),
		experience: Number(profile.Info?.Experience ?? 0)
	};

	const copied = SAVED_KEYS.filter((key) => Object.prototype.hasOwnProperty.call(sent, key));
	// Opaque JSON blobs moved across wholesale; narrowing each key's type here
	// would claim more about the client's payload than we know.
	const target = profile as unknown as Record<string, unknown>;
	for (const key of copied) target[key] = (sent as unknown as Record<string, unknown>)[key];

	const after = {
		items: profile.Inventory.items.length,
		money: roubles(profile),
		experience: Number(profile.Info?.Experience ?? 0)
	};

	const healed = cfg.raid.heal ? heal(profile) : [];
	store.save();

	const delta = (n: number): string => (n >= 0 ? `+${n}` : String(n));
	log.info(
		`raid over: items ${before.items} -> ${after.items} (${delta(after.items - before.items)}), ` +
			`roubles ${delta(after.money - before.money)}, xp ${delta(after.experience - before.experience)}`
	);
	if (healed.length) log.info(`raid over: ${healed.join(', ')}`);
	else if (cfg.raid.heal) log.info('raid over: came back without a scratch');
	else if ((profile.Health?.IsAlive ?? true) === false) {
		log.warn('raid over: the character is stored dead and raid.heal is off - they will stay that way');
	}

	return ok(null);
}

/**
 * A character stored dead stays dead: the client sends `IsAlive: false` and
 * nothing in it ever heals a profile. That can be left over from a raid that
 * ended before this module existed, or from one that ended with `raid.heal`
 * off and the setting turned on afterwards - so the server checks on the way
 * up rather than waiting for the next raid to end.
 */
export function healStored(): string[] {
	if (!cfg.raid.heal || !store.created()) return [];
	const fixed = heal(store.profile());
	if (fixed.length) store.save();
	return fixed;
}
