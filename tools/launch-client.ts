/**
 * Starts the game client the way eft_launcher.exe would, minus the launcher.
 *
 * The work is in src/client.ts, which the launcher page calls too - so this
 * command and the launcher's Play button are the same code path, and testing
 * one tests the other.
 */

import path from 'node:path';

import cfg from '../src/config.ts';
import * as client from '../src/client.ts';

function main(): void {
	const exe = client.exePath();
	if (!exe) {
		console.error('error: set "clientDir" in config.json to the folder holding the game');
		process.exit(1);
	}

	console.log(`client : ${exe}`);
	console.log(`backend: see BackendUrl in ${path.join(cfg.clientDir!, 'client.config.json')}`);
	console.log(`args   : ${client.args().join(' ')}`);

	try {
		const { pid } = client.launch();
		console.log(`started, pid ${pid}`);
	} catch (err) {
		console.error(`error: ${(err as Error).message}`);
		process.exit(1);
	}
}

main();
