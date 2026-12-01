import fs from 'node:fs';
import path from 'node:path';

import cfg from './config.ts';

export const LOG_DIR = path.join(cfg.ROOT, 'logs');
fs.mkdirSync(LOG_DIR, { recursive: true });

const sink = fs.createWriteStream(path.join(LOG_DIR, 'alpha-ts.log'), { flags: 'a' });
const UNHANDLED_FILE = path.join(LOG_DIR, 'unhandled.log');
const seenRoutes = new Set<string>();

function stamp(): string {
	return new Date().toISOString().replace('T', ' ').slice(0, 19);
}

function write(level: string, msg: string): string {
	const line = `[${stamp()}] ${level} ${msg}`;
	sink.write(`${line}\n`);
	return line;
}

export function info(msg: string): void {
	console.log(write('INFO ', msg));
}

export function warn(msg: string): void {
	console.warn(write('WARN ', msg));
}

export function error(msg: string): void {
	console.error(write('ERROR', msg));
}

export function request(msg: string): void {
	const line = write('REQ  ', msg);
	if (cfg.logRequests) console.log(line);
}

/**
 * Every endpoint this server does not know is recorded once, so a play
 * session leaves behind an exact to-do list in logs/unhandled.log.
 */
export function unhandledRoute(method: string, url: string): void {
	const key = `${method} ${url}`;
	if (seenRoutes.has(key)) return;
	seenRoutes.add(key);
	fs.appendFileSync(UNHANDLED_FILE, `${stamp()} ${key}\n`);
	warn(`unhandled endpoint: ${key}`);
}

export function unhandledAction(action: string, body: unknown): void {
	fs.appendFileSync(UNHANDLED_FILE, `${stamp()} ACTION ${action}\n`);
	warn(`unhandled inventory action: ${action} ${JSON.stringify(body)}`);
}
