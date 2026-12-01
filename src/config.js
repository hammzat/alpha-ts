'use strict';

const fs = require('fs');
const path = require('path');

const ROOT = path.resolve(__dirname, '..');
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

	// Trader avatars / banners used to live on BSG's CDN. Those paths are long
	// dead; the client tolerates the redirect, same as EmuTarkov did.
	deadFileRedirect: 'http://prod.escapefromtarkov.com'
};

function load() {
	let user = {};
	try {
		user = JSON.parse(fs.readFileSync(CONFIG_PATH, 'utf8'));
	} catch (err) {
		if (err.code !== 'ENOENT') {
			throw new Error(`config.json is not valid JSON: ${err.message}`);
		}
	}
	return Object.assign({}, DEFAULTS, user, {
		stash: Object.assign({}, DEFAULTS.stash, user.stash || {}),
		ROOT
	});
}

module.exports = load();
