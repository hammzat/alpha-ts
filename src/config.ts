import fs from 'node:fs';
import path from 'node:path';

import type { Config } from './types.ts';

const ROOT = path.resolve(import.meta.dirname, '..');
const CONFIG_PATH = path.join(ROOT, 'config.json');

const DEFAULTS = {
	port: 1337,
	host: '127.0.0.1',

	// Taxonomy version the CLIENT expects. Build 0.1.0.1191 carries 115 and logs
	// "Wrong current taxonomy version:115 instead:<what the server sent>" on a
	// mismatch. EmuTarkov shipped 105 (it targeted build 0.1.0.1002), which is
	// why the stock setup always logged that error.
	taxonomy: 115,

	sessionCookie: 'PHPSESSID=alpha-ts',
	stash: { width: 10, height: 66 },
	logRequests: true,
	logBodies: false,

	// With no save on disk, report an empty profile list and let the client
	// walk its own Welcome -> nickname -> side screens. See src/character.ts.
	characterCreation: true,

	// How busy an offline raid is: off / light / normal / heavy. The client's
	// own on/off switch is SavageBotCount in its client.config.json - this only
	// decides what the waves look like once it is on. See src/bots.ts.
	bots: { preset: 'light' },

	// After a raid, put the character back on their feet. Off means a death is
	// permanent: the client sends IsAlive false and a destroyed limb, nothing in
	// it ever heals a profile, and IsAlive also gates damage - so the character
	// ends up dead and unkillable at once. See src/raid.ts.
	raid: { heal: true },

	// Trader avatars / banners used to live on BSG's CDN. Those paths are long
	// dead; the client tolerates the redirect, same as EmuTarkov did.
	deadFileRedirect: 'http://prod.escapefromtarkov.com'
};

function load(): Config {
	let user: Partial<Config> = {};
	try {
		user = JSON.parse(fs.readFileSync(CONFIG_PATH, 'utf8'));
	} catch (err) {
		if ((err as NodeJS.ErrnoException).code !== 'ENOENT') {
			throw new Error(`config.json is not valid JSON: ${(err as Error).message}`);
		}
	}
	return {
		...DEFAULTS,
		...user,
		stash: { ...DEFAULTS.stash, ...(user.stash ?? {}) },
		bots: { ...DEFAULTS.bots, ...(user.bots ?? {}) },
		raid: { ...DEFAULTS.raid, ...(user.raid ?? {}) },
		ROOT
	};
}

const cfg = load();

export default cfg;
