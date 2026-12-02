/**
 * The stash, and the pre-order editions hiding in this build's data.
 *
 * The client learns a container's size from exactly one place: the `Grids`
 * entry on the item template it was built from. `-.cs:28212` is the whole of
 * it -
 *
 *     return new _E23C(_name, _props.cellsH, _props.cellsV, ...)
 *
 * - and nothing on the wire can override it. The size of the stash is
 * therefore a property of whichever template the profile's stash item points
 * at, and this build ships four of them:
 *
 *     566abbc34bdc2d92178b4576  "StupidStash"   10x20   created 2015-12-11
 *     5811ce572459770cba1a34ea  "stash 10x30"   10x30   created 2016-10-27
 *     5811ce662459770f6f490f32  "stash 10x40"   10x40   created 2016-10-27
 *     5811ce772459770e9e5f9532  "stash 10x60"   10x60   created 2016-10-27
 *
 * Those are the same four template ids retail Escape From Tarkov uses for
 * Standard, Left Behind, Prepare for Escape and Edge of Darkness, where they
 * later grew to 10x28 / 38 / 48 / 68. Three of them were created on one day in
 * October 2016, which is the batch that arrived with the pre-order editions.
 *
 * The client itself has no concept of an edition - "Edition" does not appear
 * anywhere in the assembly. The edition *was* the stash template the backend
 * put in your profile, so here it is one field.
 *
 * This also corrects a fiction of our own: `config.json` carried
 * `stash: 10 x 66` while the shipped profile uses the 10x20 template, so the
 * server believed in 460 cells the client would never render. Anything placed
 * there would have been dropped with "Could not add item ... to container grid
 * hideout" and silently not been in the stash. Nothing had reached row 20 yet,
 * so it never showed. The size now comes from the template, and `config.json`
 * is only the fallback for a profile whose stash template is unreadable.
 */

import cfg from './config.ts';
import * as data from './data.ts';
import * as log from './log.ts';
import type { Inventory, Profile } from './types.ts';

export interface Edition {
	/** What to call it on the command line. */
	name: string;
	/** The stash item template this edition's profile carries. */
	tpl: string;
	/** The secure container template - the other thing an edition decided. */
	container: string;
	label: string;
}

/** Secure containers, the second half of an edition. */
export const CONTAINERS = {
	alpha: '544a11ac4bdc2d470e8b456a',
	beta: '5857a8b324597729ab0a0e7d',
	gamma: '5857a8bc2459772bad15db29'
};

/**
 * Keyed by template id rather than by size, because the ids are the stable
 * fact and the sizes are read out of the data. Ascending, which is the order
 * the retail editions go in.
 *
 * The containers are Alpha 2x2, Beta 2x3 and Gamma 3x3 - all three in this
 * dataset, all three with a bundle on disk. Retail's fourth, Epsilon, does not
 * exist in this build (its template id dates from 2017), so what Prepare for
 * Escape carried in this era cannot be read off the data. Beta is the
 * inference, not a fact.
 */
export const EDITIONS: Edition[] = [
	{
		name: 'standard',
		tpl: '566abbc34bdc2d92178b4576',
		container: CONTAINERS.alpha,
		label: 'Standard'
	},
	{
		name: 'left-behind',
		tpl: '5811ce572459770cba1a34ea',
		container: CONTAINERS.beta,
		label: 'Left Behind'
	},
	{
		name: 'prepare',
		tpl: '5811ce662459770f6f490f32',
		container: CONTAINERS.beta,
		label: 'Prepare for Escape'
	},
	{
		name: 'edge',
		tpl: '5811ce772459770e9e5f9532',
		container: CONTAINERS.gamma,
		label: 'Edge of Darkness'
	}
];

export interface Size {
	width: number;
	height: number;
}

/** The grid an item template declares, or null when it declares none. */
export function gridOf(tpl: string): Size | null {
	const grid = data.item(tpl)?._props?.Grids?.[0]?._props;
	const width = Number(grid?.cellsH ?? 0);
	const height = Number(grid?.cellsV ?? 0);
	return width > 0 && height > 0 ? { width, height } : null;
}

/** Only the editions whose template is actually in this dataset. */
export function available(): Array<Edition & Size> {
	const out: Array<Edition & Size> = [];
	for (const edition of EDITIONS) {
		const size = gridOf(edition.tpl);
		if (size) out.push({ ...edition, ...size });
	}
	return out;
}

export function editionOf(tpl: string): Edition | null {
	return EDITIONS.find((e) => e.tpl === tpl) ?? null;
}

/** The template the profile's stash is built from. */
export function templateOf(inv: Inventory): string | null {
	return inv.items.find((it) => it._id === inv.stash)?._tpl ?? null;
}

/**
 * How many cells the stash really has - what the client will render, not what
 * config.json wishes for.
 */
export function size(inv: Inventory): Size {
	const tpl = templateOf(inv);
	const grid = tpl ? gridOf(tpl) : null;
	if (grid) return grid;
	log.warn(
		`stash: template ${tpl ?? '(none)'} declares no grid, falling back to config.json (${cfg.stash.width} x ${cfg.stash.height})`
	);
	return { width: cfg.stash.width, height: cfg.stash.height };
}

/**
 * Swaps the stash for another edition's.
 *
 * Refuses when something would be left outside the new grid rather than
 * shrinking the stash out from under it: the client would simply not show
 * those items, which is the quietest way to lose a stash there is.
 */
export function setEdition(
	profile: Profile,
	name: string
): { edition: Edition & Size; outside: string[]; container: Size | null } {
	const edition = available().find((e) => e.name === name.toLowerCase());
	if (!edition) {
		const names = available()
			.map((e) => `${e.name} (${e.width}x${e.height})`)
			.join(', ');
		throw new Error(`no edition "${name}". Available: ${names}`);
	}

	const inv = profile.Inventory;
	const stashItem = inv.items.find((it) => it._id === inv.stash);
	if (!stashItem) throw new Error('this profile has no stash item');

	const secure = inv.items.find((it) => it.slotId === 'SecuredContainer');
	const containerSize = gridOf(edition.container);

	// Anything that would be left outside one of the new grids, rather than
	// shrinking a container out from under its contents: the client would
	// simply not show those items, which is the quietest way to lose them.
	const outside: string[] = [];
	const check = (parentId: string, size: Size, where: string): void => {
		for (const it of inv.items) {
			if (it.parentId !== parentId || !it.location || typeof it.location !== 'object') continue;
			const cell = it.location as { x?: number; y?: number };
			const x = Number(cell.x ?? 0);
			const y = Number(cell.y ?? 0);
			if (x >= size.width || y >= size.height) {
				outside.push(`${data.item(it._tpl)?._name ?? it._tpl} at ${x},${y} in the ${where}`);
			}
		}
	};
	check(inv.stash, edition, 'stash');
	if (secure && containerSize) check(secure._id, containerSize, 'secure container');
	if (outside.length) return { edition, outside, container: containerSize };

	stashItem._tpl = edition.tpl;
	if (secure) secure._tpl = edition.container;
	return { edition, outside: [], container: containerSize };
}
