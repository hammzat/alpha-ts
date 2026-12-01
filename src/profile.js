'use strict';

const fs = require('fs');
const path = require('path');
const cfg = require('./config');
const data = require('./data');
const log = require('./log');

const PROFILE_DIR = path.join(cfg.ROOT, 'profiles');
const PROFILE_FILE = path.join(PROFILE_DIR, 'profile.json');

let doc = null;

/**
 * The live profile lives in profiles/, seeded once from data/list.json, so the
 * shipped dataset stays pristine and "delete the save" is a one-file operation.
 */
function load() {
	if (doc) return doc;
	fs.mkdirSync(PROFILE_DIR, { recursive: true });
	if (fs.existsSync(PROFILE_FILE)) {
		doc = JSON.parse(fs.readFileSync(PROFILE_FILE, 'utf8'));
	} else {
		doc = data.json('list.json');
		save();
		log.info(`new profile seeded from data/list.json -> ${PROFILE_FILE}`);
	}
	return doc;
}

function save() {
	const tmp = `${PROFILE_FILE}.tmp`;
	fs.writeFileSync(tmp, JSON.stringify(doc, null, '\t'), 'utf8');
	fs.renameSync(tmp, PROFILE_FILE);
}

function document() {
	return load();
}

function profile() {
	return load().data[0];
}

function inventory() {
	return profile().Inventory;
}

function reset() {
	doc = JSON.parse(JSON.stringify(data.json('list.json')));
	save();
	log.info('profile reset to data/list.json');
}

module.exports = { PROFILE_FILE, load, save, document, profile, inventory, reset };
