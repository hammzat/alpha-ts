/**
 * Weapons this build cannot take into a raid.
 *
 * `Firearms._E1F2` builds the first-person weapon the moment the player draws
 * it, and its first act is to find one child transform by name and read its
 * position (`EFT/Firearms.cs:123`):
 *
 *     this.m__E004 = _E5BB._E015(this.m__E00B, "shellport");
 *     this.m__E00C = this.m__E004.localPosition;
 *
 * `_E015` returns null when nothing matches, and nothing checks it. The raid
 * equips the primary weapon from inside its own start coroutine, so the throw
 * lands in `EFT.LocalGame+.MoveNext` and kills it: the world, the player and
 * the HUD are already up, and every step after that one - including taking the
 * deploy screen down - never runs. `Player.FixedUpdate` then throws every
 * physics frame on the half-built controller.
 *
 * Exactly one prefab in the build has no `shellport`: the MR-43E-1C, a
 * double-barrel, which carries `shellport_0001` and `shellport_002` instead -
 * one per barrel, and numbered inconsistently at that. It is a data bug in the
 * alpha, and not something a server can mend; all this can do is say so before
 * the player walks into it.
 *
 * The list is derived from the real prefabs, not asserted: `npm run
 * check-weapons` unpacks every weapon bundle and checks for the node. Re-run it
 * if a bundle is ever replaced.
 */

import type { Inventory } from './types.ts';

/** Template id -> what to call it when telling the player. */
export const UNUSABLE: Record<string, string> = {
	'5580223e4bdc2d1c128b457f': 'МР-43Е-1С'
};

/** The slots whose weapon the player can draw. */
const SLOTS = ['FirstPrimaryWeapon', 'SecondPrimaryWeapon', 'Holster'];

export interface Problem {
	tpl: string;
	label: string;
	slot: string;
}

/** What the character is carrying that the raid cannot build, if anything. */
export function held(inventory: Inventory | undefined): Problem | null {
	for (const item of inventory?.items ?? []) {
		if (!item.slotId || !SLOTS.includes(item.slotId)) continue;
		const label = UNUSABLE[item._tpl];
		if (label) return { tpl: item._tpl, label, slot: item.slotId };
	}
	return null;
}
