/**
 * Traders, served with the fields the client dereferences without checking.
 *
 * The trader DTO is `_E6B5` (`-.cs:73126`), and the one field that matters
 * most is the one EmuTarkov's data never had:
 *
 *     public Standing standing;
 *
 * `TraderPanel._E002` reads `obj.standing.level` with no null check, and so do
 * `TraderInfoPanel`, `TraderTooltip` and `TradingPlayerPanel` - the last one on
 * the very first line it runs:
 *
 *     _currentRank._E000(_E001.Info.standing.level);     EFT.UGUI/TradingPlayerPanel.cs:139
 *     _rankPanel._E000(obj.standing.level);              EFT.UGUI/TraderInfoPanel.cs:90
 *
 * With `standing` missing from the JSON the field deserializes to null and
 * every one of those throws. The damage is not a visible error - it is a
 * half-built screen:
 *
 *   - `TraderScreensGroup._E000` throws before it reaches
 *     `_tabs._E001(_buyTab, ...)`, so none of the four tabs (Buy, Sell, Tasks,
 *     Services) is ever wired to a screen. `Tab.OnPointerClick` then calls a
 *     null callback on every click, and `Close()` throws the same way when it
 *     deselects the active tab - which is why the player cannot leave.
 *   - Everything the panel would have filled in keeps the placeholder text the
 *     prefab was designed with. The "LVL 21 / 0.25 / 522k (spent)" a player
 *     sees is Unity dummy data, not anything this server sent.
 *   - In the trader list, each panel renders on `InfoChanged` and throws, so
 *     the list fills partially and looks like the traders have gone.
 *
 * `loyal_level_items` in the assortments is not read by this build at all, so
 * `standing.level` is presentation only - but it has to be there.
 *
 * The defaults are applied here rather than only in data/traderList.json so an
 * edit to the dataset cannot bring the crash back.
 */

import * as data from './data.ts';
import * as log from './log.ts';
import { ok } from './envelope.ts';
import type { Envelope } from './types.ts';

/** `EFT/Standing.cs`. `next_level` may be null; the UI hides that panel. */
export interface Standing {
	level: number;
	sales_sum: number;
	standing: number;
	next_level: { min_level: number; min_sales_sum: number; standing: number } | null;
}

export interface Trader {
	_id: string;
	standing: Standing;
	sell_category: string[];
	buy_category: string[];
	[key: string]: unknown;
}

function defaults(): Standing {
	return { level: 1, sales_sum: 0, standing: 0, next_level: null };
}

let cache: Trader[] | null = null;

/** Every trader, with the fields the client will dereference guaranteed. */
export function all(): Trader[] {
	if (cache) return cache;

	const raw = data.json<Envelope<Array<Record<string, unknown>>>>('traderList.json').data;
	const filled: Trader[] = [];
	const repaired: string[] = [];

	for (const entry of raw) {
		const trader = structuredClone(entry) as Trader;
		const standing = trader.standing as Partial<Standing> | undefined | null;
		if (!standing || typeof standing.level !== 'number') {
			trader.standing = defaults();
			repaired.push(`${trader._id}.standing`);
		} else {
			trader.standing = { ...defaults(), ...standing };
		}
		// string[] in the DTO: null would be enumerated as null somewhere.
		if (!Array.isArray(trader.sell_category)) trader.sell_category = [];
		if (!Array.isArray(trader.buy_category)) trader.buy_category = [];
		filled.push(trader);
	}

	if (repaired.length) {
		log.warn(`traderList.json is missing ${repaired.length} field(s), filled in: ${repaired.join(', ')}`);
	}
	cache = filled;
	return cache;
}

export function listJson(): string {
	return JSON.stringify(ok(all()));
}

export function one(id: string): Envelope<Trader | null> {
	const found = all().find((t) => t._id === id);
	if (!found) {
		log.warn(`no trader ${id} in traderList.json`);
		return ok(null);
	}
	return ok(found);
}
