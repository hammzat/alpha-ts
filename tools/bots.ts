/**
 * Turn bots on, off, or up.
 *
 * Two things have to agree before an offline raid has anybody in it, and this
 * sets both: the switch in the client's client.config.json (`SavageBotCount`,
 * not EmuTarkov's non-existent `BotsCount`) and the waves this server puts in
 * /client/locations. src/bots.ts has the full derivation.
 */

import fs from 'node:fs';
import path from 'node:path';

import cfg from '../src/config.ts';
import * as bots from '../src/bots.ts';

const [command = 'status', argument] = process.argv.slice(2);

function reload(): void {
	const url = `http://${cfg.host}:${cfg.port}/alpha-ts/reload`;
	fetch(url, { method: 'POST' })
		.then(() => console.log('\nserver re-read its data - restart the game to see it'))
		.catch(() => console.log('\nserver is not running; it will pick this up when it starts'));
}

function status(): void {
	const sw = bots.readSwitch();
	console.log(`preset     ${cfg.bots.preset}`);
	if (!sw) {
		console.log(`client     could not read client.config.json in ${cfg.clientDir ?? '(clientDir not set)'}`);
	} else {
		console.log(`client     ${sw.enabled ? 'ON' : 'OFF'}  (SavageBotCount=${sw.savage}, UsecBotCount=${sw.usec})`);
		if (sw.bogusKey) {
			console.log(`           note: it still carries "BotsCount", which this build has no field for.`);
		}
	}

	console.log('');
	for (const [id, zones] of Object.entries(bots.ZONES)) {
		const waves = bots.wavesFor(id);
		const total = waves.reduce((n, w) => n + w.slots_max, 0);
		const when = waves.length
			? `${waves[0]!.time_min}s..${waves[waves.length - 1]!.time_max}s`
			: '-';
		console.log(
			`  ${id.padEnd(9)} ${String(waves.length).padStart(2)} waves, up to ${String(total).padStart(2)} bots, ${when.padEnd(14)} ${zones.length ? `zones: ${zones.join(', ')}` : 'no zone found by name - unverified'}`
		);
	}

	const file = path.join(cfg.ROOT, 'data', 'waves.json');
	if (fs.existsSync(file)) console.log(`\n  data/waves.json is present and overrides the preset.`);
}

switch (command) {
	case 'on':
	case 'off': {
		const sw = bots.setSwitch(command === 'on');
		console.log(`client switch is now ${sw.enabled ? 'ON' : 'OFF'} (${sw.path})`);
		if (command === 'on' && cfg.bots.preset === 'off') {
			console.log('but the preset is "off", so no waves are served. Pick one: light / normal / heavy');
		}
		console.log('');
		status();
		break;
	}

	case 'preset': {
		if (!argument) {
			for (const p of bots.PRESETS) {
				console.log(`${p.name.padEnd(8)}${p.label}`);
			}
			console.log('\nThe preset is read from config.json. Set it with: npm run bots -- preset normal');
			break;
		}
		const spec = bots.preset(argument);
		if (!spec) {
			console.error(`no preset "${argument}". Try: ${bots.PRESETS.map((p) => p.name).join(', ')}`);
			process.exit(1);
		}
		const file = path.join(cfg.ROOT, 'config.json');
		const doc = JSON.parse(fs.readFileSync(file, 'utf8')) as Record<string, unknown>;
		doc.bots = { ...(doc.bots as object), preset: spec.name };
		fs.writeFileSync(file, JSON.stringify(doc, null, 2) + '\n', 'utf8');
		console.log(`preset is now ${spec.name} - ${spec.label}`);
		cfg.bots.preset = spec.name;
		console.log('');
		status();
		reload();
		break;
	}

	case 'waves': {
		const id = argument ?? 'factory4';
		const waves = bots.wavesFor(id);
		if (!waves.length) {
			console.log(`${id}: no waves`);
			break;
		}
		console.log(`${id}: ${waves.length} waves`);
		for (const w of waves) {
			console.log(
				`  ${String(w.time_min).padStart(4)}-${String(w.time_max).padEnd(4)}s  ${w.slots_min}-${w.slots_max} ${w.BotSide.padEnd(7)} -> ${w.SpawnPoints}`
			);
		}
		break;
	}

	case 'status':
		status();
		break;

	default:
		console.log('usage: npm run bots -- [status|on|off|preset <name>|waves <location>]');
		process.exit(1);
}
