/**
 * Starting the game, the way eft_launcher.exe would.
 *
 * The real launcher runs:
 *     "Escape from Tarkov Alpha.exe" -bC5vLmcuaS5u=<data> -token=<session>
 *
 * "bC5vLmcuaS5u" is base64 for "l.o.g.i.n", and <data> is base64 of the JSON
 * {"email":...,"password":...,"toggle":...} that the launcher POSTs to
 * /launcher/login. The launcher itself is no use to us: its backend host is
 * compiled in as http://dev-prod-01.escapefromtarkov.com and it never reads
 * client.config.json.
 *   (eft_launcher.exe -> EFT_Launcher.Backend.baseUrl, EFT_Launcher.ViewModel
 *    PlayCommand)
 *
 * This is the shared version, used by both `npm run launch` and the launcher
 * page.
 */

import fs from 'node:fs';
import path from 'node:path';
import { spawn } from 'node:child_process';

import cfg from './config.ts';

const LOGIN_ARG = 'bC5vLmcuaS5u';
const EXE_NAME = 'Escape from Tarkov Alpha.exe';

export function exePath(): string | null {
	return cfg.clientDir ? path.join(cfg.clientDir, EXE_NAME) : null;
}

export function found(): boolean {
	const exe = exePath();
	return exe !== null && fs.existsSync(exe);
}

export function args(): string[] {
	const account = cfg.account ?? {};
	const login = JSON.stringify({
		email: account.email ?? 'alpha@tarkov.local',
		password: account.password ?? 'alpha',
		toggle: false
	});
	return [
		`-${LOGIN_ARG}=${Buffer.from(login, 'utf8').toString('base64')}`,
		`-token=${cfg.sessionCookie}`
	];
}

let lastPid: number | undefined;

/** True when the client this process started is still up. */
export function running(): boolean {
	if (lastPid === undefined) return false;
	try {
		process.kill(lastPid, 0);
		return true;
	} catch {
		return false;
	}
}

export function launch(): { pid: number | undefined; exe: string } {
	const exe = exePath();
	if (!exe) throw new Error('set "clientDir" in config.json to the folder holding the game');
	if (!fs.existsSync(exe)) throw new Error(`client not found: ${exe}`);

	const child = spawn(exe, args(), { cwd: cfg.clientDir, detached: true, stdio: 'ignore' });
	child.unref();
	lastPid = child.pid;
	return { pid: child.pid, exe };
}

/** The client's own log, which is where the game reports what it did. */
export function logPath(): string | null {
	if (!cfg.clientDir) return null;
	return path.join(cfg.clientDir, 'Escape from Tarkov Alpha_Data', 'output_log.txt');
}
