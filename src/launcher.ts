/**
 * The launcher: a page served by this server, on the theory that the thing
 * which already knows the profile, the editions, the waves and where the game
 * lives should be the thing that shows them.
 *
 * It replaces eft_launcher.exe, which cannot be used at all - its backend host
 * is compiled in as http://dev-prod-01.escapefromtarkov.com and it never reads
 * client.config.json, so it can only ever dial a server that has been dead for
 * years. See src/client.ts for the arguments it would have passed.
 *
 * ## Why a page and not a window
 *
 * This project has no runtime dependencies and this is not the place to
 * acquire Electron. A page served over the loopback interface and opened in
 * the browser's app mode is a window with a title bar and no address bar,
 * which is what a launcher is, for the price of one HTML file.
 *
 * ## Not letting any page on the internet start your game
 *
 * Everything here is loopback-only, but "localhost" is not a security
 * boundary: any site open in the same browser can POST to 127.0.0.1:1337. The
 * writes are therefore guarded two ways:
 *
 *   - they require the `X-Alpha-Launcher` header, which a cross-origin form
 *     post cannot set at all and a cross-origin fetch can only set after a
 *     CORS preflight;
 *   - no CORS headers are ever sent, so that preflight fails.
 *
 * A GET of the page itself is harmless and unguarded.
 */

import fs from 'node:fs';
import path from 'node:path';

import cfg from './config.ts';
import * as store from './profile.ts';
import * as stash from './stash.ts';
import * as weapons from './weapons.ts';
import * as bots from './bots.ts';
import * as client from './client.ts';
import * as log from './log.ts';
import type { HandlerResult, Profile, RequestContext, WebResponse } from './types.ts';

const PAGE = path.join(import.meta.dirname, '..', 'launcher', 'index.html');

function json(value: unknown, status = 200): WebResponse {
	return { web: JSON.stringify(value), type: 'application/json; charset=utf-8', status };
}

/** A write must come from the launcher page, not from a page that embeds us. */
function guarded(ctx: RequestContext): boolean {
	return ctx.headers?.['x-alpha-launcher'] !== undefined;
}

function tail(file: string | null, lines: number): string[] {
	if (!file) return [];
	try {
		const text = fs.readFileSync(file, 'utf8');
		return text.split(/\r?\n/).filter(Boolean).slice(-lines);
	} catch {
		return [];
	}
}

/**
 * Whether the character came back from the last raid in one piece. The server
 * mends them after a raid and again on the way up (src/raid.ts), so this
 * should always read well - which is the point of showing it: if it ever does
 * not, something is not reaching that code.
 */
function health(profile: Profile | null): { alive: boolean; hurt: string[] } | null {
	const h = profile?.Health;
	if (!h) return null;
	const hurt = Object.entries(h.BodyPartsHealth ?? {})
		.filter(([, g]) => (g.CurrAndMaxValue?.CurrentValue ?? 0) < (g.CurrAndMaxValue?.MaxValue ?? 0))
		.map(([part]) => part);
	return { alive: h.IsAlive !== false, hurt };
}

function state(): Record<string, unknown> {
	const created = store.created();
	const profile = created ? store.profile() : null;
	const inv = profile?.Inventory;
	const grid = inv ? stash.size(inv) : null;
	const tpl = inv ? stash.templateOf(inv) : null;
	const edition = tpl ? stash.editionOf(tpl) : null;
	const secure = inv?.items.find((it) => it.slotId === 'SecuredContainer');
	const box = secure ? stash.gridOf(secure._tpl) : null;

	const money = inv
		? inv.items
				.filter((it) => it._tpl === '5449016a4bdc2d6f028b456f')
				.reduce((n, it) => n + Number(it.upd?.StackObjectsCount ?? 0), 0)
		: 0;

	const sw = bots.readSwitch();

	return {
		server: { host: cfg.host, port: cfg.port, taxonomy: cfg.taxonomy },
		client: { found: client.found(), path: client.exePath(), running: client.running() },
		character: created
			? {
					nickname: profile?.Info?.Nickname ?? null,
					side: profile?.Info?.Side ?? null,
					level: profile?.Info?.Level ?? 1,
					items: inv?.items.length ?? 0,
					money,
					stash: grid,
					edition: edition ? { name: edition.name, label: edition.label } : null,
					secure: box,
					health: health(profile),
					weapon: weapons.held(inv)
				}
			: null,
		editions: stash.available().map((e) => {
			const b = stash.gridOf(e.container);
			return {
				name: e.name,
				label: e.label,
				width: e.width,
				height: e.height,
				container: b ? `${b.width}x${b.height}` : '?'
			};
		}),
		bots: {
			preset: cfg.bots.preset,
			presets: bots.PRESETS.map((p) => ({ name: p.name, label: p.label })),
			clientSwitch: sw ? sw.enabled : null,
			zones: Object.fromEntries(
				Object.entries(bots.ZONES).map(([id, zones]) => {
					const waves = bots.wavesFor(id);
					return [
						id,
						{
							zones,
							waves: waves.length,
							maxBots: waves.reduce((n, w) => n + w.slots_max, 0)
						}
					];
				})
			)
		},
		log: tail(path.join(cfg.ROOT, 'logs', 'alpha-ts.log'), 12)
	};
}

export function handle(ctx: RequestContext): HandlerResult | undefined {
	if (ctx.url === '/launcher' || ctx.url === '/launcher/') {
		try {
			return { web: fs.readFileSync(PAGE), type: 'text/html; charset=utf-8' };
		} catch {
			return { web: 'launcher/index.html is missing', type: 'text/plain', status: 404 };
		}
	}

	if (ctx.url === '/launcher/state') return json(state());

	if (ctx.url === '/launcher/play') {
		if (!guarded(ctx)) return json({ error: 'not from the launcher' }, 403);
		try {
			const { pid, exe } = client.launch();
			log.info(`launcher started the game (pid ${pid})`);
			return json({ ok: true, pid, exe });
		} catch (err) {
			return json({ error: (err as Error).message }, 400);
		}
	}

	if (ctx.url === '/launcher/bots') {
		if (!guarded(ctx)) return json({ error: 'not from the launcher' }, 403);
		const body = (ctx.body ?? {}) as { preset?: string; on?: boolean };
		try {
			if (typeof body.on === 'boolean') bots.setSwitch(body.on);
			if (typeof body.preset === 'string') {
				const spec = bots.preset(body.preset);
				if (!spec) return json({ error: `no preset "${body.preset}"` }, 400);
				const file = path.join(cfg.ROOT, 'config.json');
				const doc = JSON.parse(fs.readFileSync(file, 'utf8')) as Record<string, unknown>;
				doc.bots = { ...(doc.bots as object), preset: spec.name };
				fs.writeFileSync(file, JSON.stringify(doc, null, 2) + '\n', 'utf8');
				cfg.bots.preset = spec.name;
				log.info(`launcher set the bot preset to ${spec.name}`);
			}
			return json({ ok: true, bots: state().bots });
		} catch (err) {
			return json({ error: (err as Error).message }, 400);
		}
	}

	if (ctx.url === '/launcher/edition') {
		if (!guarded(ctx)) return json({ error: 'not from the launcher' }, 403);
		const body = (ctx.body ?? {}) as { name?: string };
		if (!store.created()) return json({ error: 'there is no character yet' }, 400);
		try {
			const doc = store.document();
			const result = stash.setEdition(doc.data[0], String(body.name));
			if (result.outside.length) {
				return json({ error: `items would fall outside: ${result.outside.join(', ')}` }, 400);
			}
			store.save();
			store.reload();
			log.info(`launcher set the edition to ${result.edition.label}`);
			return json({ ok: true, character: state().character });
		} catch (err) {
			return json({ error: (err as Error).message }, 400);
		}
	}

	return undefined;
}
