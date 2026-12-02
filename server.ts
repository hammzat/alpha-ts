import http from 'node:http';
import zlib from 'node:zlib';
import type { IncomingMessage, ServerResponse } from 'node:http';

import cfg from './src/config.ts';
import * as log from './src/log.ts';
import * as raid from './src/raid.ts';
import * as stash from './src/stash.ts';
import * as weapons from './src/weapons.ts';
import * as data from './src/data.ts';
import * as store from './src/profile.ts';
import * as routes from './src/routes.ts';
import type { WebResponse, PlainResponse } from './src/types.ts';

/**
 * The client sends zlib-deflated JSON. EmuTarkov inflated every TCP chunk on
 * its own, so any request larger than one chunk arrived corrupted - here the
 * whole body is collected first, then inflated once.
 */
function decodeBody(buf: Buffer): string {
	if (!buf || !buf.length) return '';
	for (const inflate of [zlib.inflateSync, zlib.inflateRawSync, zlib.gunzipSync]) {
		try {
			return inflate(buf).toString('utf8');
		} catch {
			// try the next encoding
		}
	}
	return buf.toString('utf8');
}

/**
 * Everything the client fetches through its own HTTP layer is deflated - it
 * inflates before parsing. The notifier channel is the one exception: its
 * message pump reads the body as text and hands it straight to the JSON
 * parser, so a deflated payload arrives as the zlib header and produces
 *   notification manager received message: x...
 *   notification parse exception: : Illegal JSON sequence
 * Hence `plain`.
 */
function send(res: ServerResponse, payload: string, plain?: boolean): void {
	const headers: Record<string, string | number> = {
		// text/plain is what the client was shipped against; it parses the
		// body itself and does not look at the type.
		'Content-Type': 'text/plain',
		'Set-Cookie': cfg.sessionCookie
	};

	if (plain) {
		const buf = Buffer.from(payload, 'utf8');
		headers['Content-Length'] = buf.length;
		res.writeHead(200, 'OK', headers);
		res.end(buf);
		return;
	}

	zlib.deflate(Buffer.from(payload, 'utf8'), (err, buf) => {
		if (err) {
			log.error(`deflate failed: ${err.message}`);
			res.writeHead(500);
			res.end();
			return;
		}
		headers['Content-Encoding'] = 'deflate';
		headers['Content-Length'] = buf.length;
		res.writeHead(200, 'OK', headers);
		res.end(buf);
	});
}

function isWeb(result: unknown): result is WebResponse {
	return (
		typeof result === 'object' &&
		result !== null &&
		'web' in (result as WebResponse) &&
		typeof (result as WebResponse).type === 'string'
	);
}

function isPlain(result: unknown): result is PlainResponse {
	return (
		typeof result === 'object' &&
		result !== null &&
		typeof (result as PlainResponse).plain === 'string'
	);
}

function handle(req: IncomingMessage, res: ServerResponse, text: string): void {
	const url = (req.url ?? '/').split('?')[0];

	let body: unknown = null;
	if (text) {
		try {
			body = JSON.parse(text);
		} catch {
			// Not every request carries JSON; handlers that need it check.
		}
	}

	log.request(`${req.method} ${url}${cfg.logBodies && text ? ` <- ${text.slice(0, 1000)}` : ''}`);

	let result;
	try {
		result = routes.dispatch({
			url,
			rawUrl: req.url ?? '/',
			method: req.method ?? 'GET',
			body,
			text,
			headers: req.headers
		});
	} catch (err) {
		log.error(`${url} failed: ${(err as Error).stack}`);
		send(res, JSON.stringify({ err: 1, errmsg: String((err as Error).message), data: null }));
		return;
	}

	// The launcher page is read by a browser, not by the game: a real content
	// type and no deflate. See src/launcher.ts.
	if (isWeb(result)) {
		const buf = Buffer.isBuffer(result.web) ? result.web : Buffer.from(result.web, 'utf8');
		res.writeHead(result.status ?? 200, {
			'Content-Type': result.type,
			'Content-Length': buf.length,
			'Cache-Control': 'no-store'
		});
		res.end(buf);
		return;
	}

	if (result === routes.REDIRECT) {
		res.writeHead(301, { Location: cfg.deadFileRedirect + req.url });
		res.end();
		return;
	}

	if (result === undefined) {
		// Logged once into logs/unhandled.log so a session leaves a to-do list.
		log.unhandledRoute(req.method ?? 'GET', url, text);
		result = { err: 0, errmsg: null, data: null };
	}

	// A handler returns { plain: text } for the one channel that must not be
	// compressed; see send(). `holdMs` keeps a long poll open instead of
	// answering at once, so the client does not re-poll in a tight loop.
	if (isPlain(result)) {
		if (result.holdMs) {
			const timer = setTimeout(() => send(res, result.plain, true), result.holdMs);
			res.on('close', () => clearTimeout(timer));
		} else {
			send(res, result.plain, true);
		}
		return;
	}

	send(res, typeof result === 'string' ? result : JSON.stringify(result));
}

const server = http.createServer((req, res) => {
	const chunks: Buffer[] = [];
	req.on('data', (chunk: Buffer) => chunks.push(chunk));
	req.on('error', (err) => log.error(`request stream error on ${req.url}: ${err.message}`));
	req.on('end', () => {
		try {
			handle(req, res, decodeBody(Buffer.concat(chunks)));
		} catch (err) {
			log.error(`unhandled failure on ${req.url}: ${(err as Error).stack}`);
			if (!res.headersSent) {
				res.writeHead(500);
				res.end();
			}
		}
	});
});

server.on('error', (err: NodeJS.ErrnoException) => {
	if (err.code === 'EADDRINUSE') {
		log.error(`port ${cfg.port} is already taken - another server instance is probably running.`);
	} else {
		log.error(`server error: ${err.message}`);
	}
	process.exit(1);
});

function main(): void {
	if (process.argv.includes('--reset-profile')) {
		store.reset();
	}

	// Fail loudly at startup rather than on the client's first request.
	const itemCount = data.items().size;
	const hasCharacter = store.created();
	const profile = store.profile();

	server.listen(cfg.port, cfg.host, () => {
		log.info('Alpha Tarkov Server (alpha-ts)');
		log.info('target client   : Escape From Tarkov Alpha 0.1.0.1191');
		log.info(`listening       : http://${cfg.host}:${cfg.port}`);
		log.info(`taxonomy        : ${cfg.taxonomy}`);
		log.info(`item templates  : ${itemCount}`);
		// The real grid, read off the stash item's own template - config.json is
		// only the fallback for a profile whose template is unreadable. See
		// src/stash.ts; printing cfg.stash here is what hid a 10x66 fiction.
		const grid = stash.size(store.inventory());
		log.info(`stash grid      : ${grid.width} x ${grid.height}`);
		log.info(
			hasCharacter
				? `profile         : ${profile.Info?.Nickname} (${profile._id})`
				: 'profile         : none - the client will create the character itself'
		);
		log.info(`profile file    : ${store.PROFILE_FILE}`);
		// A profile saved at the end of a lost raid says so, and nothing in the
		// client ever heals one - see src/raid.ts.
		const mended = raid.healStored();
		if (mended.length) log.info(`character       : ${mended.join(', ')}`);
		// One weapon in this build crashes the raid's own start coroutine when it
		// is drawn, which looks like the deploy screen never going away. See
		// src/weapons.ts.
		const unusable = weapons.held(store.inventory());
		if (unusable) {
			log.warn(
				`the character is carrying ${unusable.label} in ${unusable.slot}, which this build cannot take into a raid - equip something else (npm run check-weapons)`
			);
		}
		log.info('waiting for the client ...');
	});
}

main();
