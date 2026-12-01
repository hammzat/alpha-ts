'use strict';

const fs = require('fs');
const path = require('path');
const cfg = require('./config');

const LOG_DIR = path.join(cfg.ROOT, 'logs');
fs.mkdirSync(LOG_DIR, { recursive: true });

const sink = fs.createWriteStream(path.join(LOG_DIR, 'alpha-ts.log'), { flags: 'a' });
const UNHANDLED_FILE = path.join(LOG_DIR, 'unhandled.log');
const seenRoutes = new Set();

function stamp() {
	return new Date().toISOString().replace('T', ' ').slice(0, 19);
}

function write(level, msg) {
	const line = `[${stamp()}] ${level} ${msg}`;
	sink.write(`${line}\n`);
	return line;
}

module.exports = {
	LOG_DIR,
	info(msg) { console.log(write('INFO ', msg)); },
	warn(msg) { console.warn(write('WARN ', msg)); },
	error(msg) { console.error(write('ERROR', msg)); },

	request(msg) {
		const line = write('REQ  ', msg);
		if (cfg.logRequests) console.log(line);
	},

	// Every endpoint this server does not know is recorded once, so a play
	// session leaves behind an exact to-do list in logs/unhandled.log.
	unhandledRoute(method, url) {
		const key = `${method} ${url}`;
		if (seenRoutes.has(key)) return;
		seenRoutes.add(key);
		fs.appendFileSync(UNHANDLED_FILE, `${stamp()} ${key}\n`);
		this.warn(`unhandled endpoint: ${key}`);
	},

	unhandledAction(action, body) {
		fs.appendFileSync(UNHANDLED_FILE, `${stamp()} ACTION ${action}\n`);
		this.warn(`unhandled inventory action: ${action} ${JSON.stringify(body)}`);
	}
};
