import fs from 'node:fs';
import path from 'node:path';

import cfg from './config.ts';
import * as data from './data.ts';
import * as log from './log.ts';
import type { Inventory, Profile, ProfileDocument } from './types.ts';

const PROFILE_DIR = path.join(cfg.ROOT, 'profiles');
export const PROFILE_FILE = path.join(PROFILE_DIR, 'profile.json');

let doc: ProfileDocument | null = null;

/** Whether what is in memory has been written out as a character yet. */
let onDisk = false;

/**
 * The live profile lives in profiles/, built from data/list.json, so the
 * shipped dataset stays pristine and "delete the save" is a one-file
 * operation.
 *
 * With no save on disk the template is loaded but **not** written: there is
 * no character yet, the client is told the profile list is empty, and it
 * walks its own creation screens (see src/character.ts). The template is the
 * kit the new character is then built on. With `characterCreation: false` the
 * old behaviour comes back - the template is saved as-is and the player is
 * handed a ready-made character.
 */
export function load(): ProfileDocument {
	if (doc) return doc;
	fs.mkdirSync(PROFILE_DIR, { recursive: true });
	if (fs.existsSync(PROFILE_FILE)) {
		doc = JSON.parse(fs.readFileSync(PROFILE_FILE, 'utf8')) as ProfileDocument;
		onDisk = true;
	} else {
		doc = structuredClone(data.json<ProfileDocument>('list.json'));
		onDisk = false;
		if (!cfg.characterCreation) {
			save();
			log.info(`new profile seeded from data/list.json -> ${PROFILE_FILE}`);
		}
	}
	return doc;
}

/** Is there a character, or is the client still to make one? */
export function created(): boolean {
	load();
	return onDisk;
}

export function save(): void {
	const tmp = `${PROFILE_FILE}.tmp`;
	fs.writeFileSync(tmp, JSON.stringify(doc, null, '\t'), 'utf8');
	fs.renameSync(tmp, PROFILE_FILE);
	onDisk = true;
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

/**
 * Forgets the cached profile so the next read comes off disk again.
 *
 * The server holds the profile in memory and writes it out as it goes, so a
 * tool that edits profiles/profile.json under a running server has its work
 * undone by the next save. That cost an evening once. `POST /alpha-ts/reload`
 * calls this, which is how tools/profile.ts can edit the save without the
 * server being stopped first.
 */
export function reload(): void {
	doc = null;
	onDisk = false;
}

export function reset(template?: string): void {
	doc = template
		? (JSON.parse(fs.readFileSync(template, 'utf8')) as ProfileDocument)
		: structuredClone(data.json<ProfileDocument>('list.json'));
	save();
	log.info(`profile reset to ${template ?? 'data/list.json'}`);
}
