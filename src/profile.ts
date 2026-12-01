import fs from 'node:fs';
import path from 'node:path';

import cfg from './config.ts';
import * as data from './data.ts';
import * as log from './log.ts';
import type { Inventory, Profile, ProfileDocument } from './types.ts';

const PROFILE_DIR = path.join(cfg.ROOT, 'profiles');
export const PROFILE_FILE = path.join(PROFILE_DIR, 'profile.json');

let doc: ProfileDocument | null = null;

/**
 * The live profile lives in profiles/, seeded once from data/list.json, so the
 * shipped dataset stays pristine and "delete the save" is a one-file operation.
 */
export function load(): ProfileDocument {
	if (doc) return doc;
	fs.mkdirSync(PROFILE_DIR, { recursive: true });
	if (fs.existsSync(PROFILE_FILE)) {
		doc = JSON.parse(fs.readFileSync(PROFILE_FILE, 'utf8')) as ProfileDocument;
	} else {
		doc = data.json<ProfileDocument>('list.json');
		save();
		log.info(`new profile seeded from data/list.json -> ${PROFILE_FILE}`);
	}
	return doc;
}

export function save(): void {
	const tmp = `${PROFILE_FILE}.tmp`;
	fs.writeFileSync(tmp, JSON.stringify(doc, null, '\t'), 'utf8');
	fs.renameSync(tmp, PROFILE_FILE);
}

export function document(): ProfileDocument {
	return load();
}

export function profile(): Profile {
	return load().data[0];
}

export function inventory(): Inventory {
	return profile().Inventory;
}

export function reset(): void {
	doc = structuredClone(data.json<ProfileDocument>('list.json'));
	save();
	log.info('profile reset to data/list.json');
}
