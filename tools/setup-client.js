'use strict';

/**
 * Points the game client at this server by rewriting BackendUrl in the
 * client's own client.config.json. The original is kept as
 * client.config.json.alpha-ts-backup.
 *
 * Note 127.0.0.1 rather than localhost: on Windows "localhost" resolves to the
 * IPv6 ::1 first, which a server bound to 127.0.0.1 never answers.
 */

const fs = require('fs');
const path = require('path');

const cfg = require(path.join(__dirname, '..', 'src', 'config'));

function main() {
	if (!cfg.clientDir) {
		console.error('error: set "clientDir" in config.json first');
		process.exit(1);
	}

	const file = path.join(cfg.clientDir, 'client.config.json');
	if (!fs.existsSync(file)) {
		console.error(`error: ${file} not found`);
		process.exit(1);
	}

	const backup = `${file}.alpha-ts-backup`;
	if (!fs.existsSync(backup)) {
		fs.copyFileSync(file, backup);
		console.log(`backup : ${backup}`);
	}

	const host = (cfg.host === '0.0.0.0' || cfg.host === '::') ? '127.0.0.1' : cfg.host;
	const url = `http://${host}:${cfg.port}`;

	const doc = JSON.parse(fs.readFileSync(file, 'utf8'));
	const before = doc.BackendUrl;
	doc.BackendUrl = url;
	fs.writeFileSync(file, JSON.stringify(doc, null, 2), 'utf8');

	console.log(`config : ${file}`);
	console.log(`BackendUrl: ${before} -> ${doc.BackendUrl}`);
}

main();
