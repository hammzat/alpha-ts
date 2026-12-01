'use strict';

/**
 * Talks to a running alpha-ts the way the client does: zlib-deflated JSON in,
 * zlib-deflated JSON out. Run the server first, then:  node tools/smoke-test.js
 */

const http = require('http');
const zlib = require('zlib');
const path = require('path');

const cfg = require(path.join(__dirname, '..', 'src', 'config'));

const HOST = cfg.host === '0.0.0.0' ? '127.0.0.1' : cfg.host;

function request(method, url, payload) {
	return new Promise((resolve, reject) => {
		const body = payload === undefined ? null : zlib.deflateSync(Buffer.from(JSON.stringify(payload), 'utf8'));
		const req = http.request({
			host: HOST,
			port: cfg.port,
			method,
			path: url,
			headers: Object.assign(
				{ 'Content-Type': 'application/json' },
				body ? { 'Content-Encoding': 'deflate', 'Content-Length': body.length } : {}
			)
		}, (res) => {
			const chunks = [];
			res.on('data', (c) => chunks.push(c));
			res.on('end', () => {
				const raw = Buffer.concat(chunks);
				let text = '';
				if (raw.length) {
					try {
						text = zlib.inflateSync(raw).toString('utf8');
					} catch (err) {
						text = raw.toString('utf8');
					}
				}
				resolve({ status: res.statusCode, headers: res.headers, text });
			});
		});
		req.on('error', reject);
		if (body) req.write(body);
		req.end();
	});
}

const GET_ROUTES = [
	'/',
	'/client/game/version/validate',
	'/client/game/login',
	'/client/game/keepalive',
	'/client/game/profile/list',
	'/client/game/profile/select',
	'/client/profile/status',
	'/client/items',
	'/client/items/characteristics',
	'/client/globals',
	'/client/locations',
	'/client/handbook/templates',
	'/client/quest/list',
	'/client/game/bot/generate',
	'/client/server/list',
	'/client/trading/api/getTradersList',
	'/client/weather',
	'/client/weather2',
	'/client/languages',
	'/client/locale/en',
	'/client/menu/locale/en',
	'/client/friend/list',
	'/client/friend/request/list/inbox',
	'/client/mail/dialog/list',
	'/client/trading/api/getTrader/ItemTrader',
	'/client/trading/api/getTraderAssort/ItemTrader_2',
	'/client/trading/api/getUserAssortPrice/trader/ItemTrader_2',
	'/launcher/login'
];

function check(url, res) {
	if (res.status !== 200) return `HTTP ${res.status}`;
	if (!res.text) return 'empty body';
	if (url === '/') return null;
	let doc;
	try {
		doc = JSON.parse(res.text);
	} catch (err) {
		return `body is not JSON: ${res.text.slice(0, 80)}`;
	}
	if (doc.err !== 0) return `err=${doc.err} errmsg=${doc.errmsg}`;
	return null;
}

async function main() {
	let failed = 0;
	let passed = 0;

	for (const url of GET_ROUTES) {
		let res;
		try {
			res = await request('GET', url);
		} catch (err) {
			console.log(`FAIL  ${url}  (${err.message})`);
			failed++;
			continue;
		}
		const problem = check(url, res);
		if (problem) {
			console.log(`FAIL  ${url}  (${problem})`);
			failed++;
		} else {
			console.log(`ok    ${url}  ${res.text.length} bytes`);
			passed++;
		}
	}

	// A POST with a body, the shape the client uses for inventory actions.
	const move = await request('POST', '/client/game/profile/items/moving', {
		data: [{ Action: 'Examine', item: '5448fee04bdc2dbc018b4567' }]
	});
	const moveProblem = check('/client/game/profile/items/moving', move);
	if (moveProblem) {
		console.log(`FAIL  POST /client/game/profile/items/moving  (${moveProblem})`);
		failed++;
	} else {
		console.log(`ok    POST /client/game/profile/items/moving  ${move.text}`);
		passed++;
	}

	// An endpoint nobody implements: must still answer parseable JSON.
	const unknown = await request('GET', '/client/this/does/not/exist');
	if (check('/client/this/does/not/exist', unknown)) {
		console.log('FAIL  unknown route did not return a valid envelope');
		failed++;
	} else {
		console.log(`ok    unknown route -> ${unknown.text}`);
		passed++;
	}

	// Big payloads are the ones EmuTarkov corrupted; confirm the body survives.
	const items = await request('GET', '/client/items');
	const parsedItems = JSON.parse(items.text);
	const count = Object.keys(parsedItems.data).length;
	if (count < 500) {
		console.log(`FAIL  /client/items returned only ${count} templates`);
		failed++;
	} else {
		console.log(`ok    /client/items carries ${count} templates intact`);
		passed++;
	}

	// The notifier is the one channel served as plain text, and it holds the
	// request open, so it gets its own check rather than the envelope loop.
	const startedAt = Date.now();
	const notifier = await request('GET', '/push/notifier/get/alpha-ts');
	const held = Math.round((Date.now() - startedAt) / 1000);
	const problems = [];
	if (notifier.status !== 200) problems.push(`HTTP ${notifier.status}`);
	if (notifier.headers['content-encoding']) problems.push('must not be compressed');
	try {
		JSON.parse(notifier.text);
	} catch (err) {
		problems.push(`body is not JSON: ${JSON.stringify(notifier.text.slice(0, 40))}`);
	}
	if (problems.length) {
		console.log(`FAIL  /push/notifier/get/alpha-ts  (${problems.join(', ')})`);
		failed++;
	} else {
		console.log(`ok    /push/notifier/get/alpha-ts  plain ${notifier.text}, held ${held}s`);
		passed++;
	}

	console.log(`\n${passed} passed, ${failed} failed`);
	process.exit(failed ? 1 : 0);
}

main().catch((err) => {
	console.error(err);
	process.exit(1);
});
