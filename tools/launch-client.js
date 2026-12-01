'use strict';

/**
 * Starts the game client the way eft_launcher.exe would, minus the launcher.
 *
 * The real launcher runs:
 *     "Escape from Tarkov Alpha.exe" -bC5vLmcuaS5u=<data> -token=<session>
 *
 * "bC5vLmcuaS5u" is base64 for "l.o.g.i.n", and <data> is base64 of the JSON
 * {"email":...,"password":...,"toggle":...} that the launcher POSTs to
 * /launcher/login. We cannot use the launcher itself: its backend host is
 * compiled in as http://dev-prod-01.escapefromtarkov.com and it never reads
 * client.config.json.
 *   (eft_launcher.exe -> EFT_Launcher.Backend.baseUrl, EFT_Launcher.ViewModel
 *    PlayCommand)
 */

const fs = require('fs');
const path = require('path');
const { spawn } = require('child_process');

const cfg = require(path.join(__dirname, '..', 'src', 'config'));

const LOGIN_ARG = 'bC5vLmcuaS5u';
const EXE_NAME = 'Escape from Tarkov Alpha.exe';

function fail(msg) {
	console.error(`error: ${msg}`);
	process.exit(1);
}

function main() {
	const clientDir = cfg.clientDir;
	if (!clientDir) {
		fail('set "clientDir" in config.json to the folder holding "Escape from Tarkov Alpha.exe"');
	}

	const exe = path.join(clientDir, EXE_NAME);
	if (!fs.existsSync(exe)) {
		fail(`client not found: ${exe}`);
	}

	const account = cfg.account || {};
	const loginData = JSON.stringify({
		email: account.email || 'alpha@tarkov.local',
		password: account.password || 'alpha',
		toggle: false
	});
	const encoded = Buffer.from(loginData, 'utf8').toString('base64');

	const args = [`-${LOGIN_ARG}=${encoded}`, `-token=${cfg.sessionCookie}`];

	console.log(`client : ${exe}`);
	console.log(`backend: see BackendUrl in ${path.join(clientDir, 'client.config.json')}`);
	console.log(`args   : ${args.join(' ')}`);

	const child = spawn(exe, args, {
		cwd: clientDir,
		detached: true,
		stdio: 'ignore'
	});
	child.unref();
	console.log(`started, pid ${child.pid}`);
}

main();
