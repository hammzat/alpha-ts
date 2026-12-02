/**
 * Unpack one of the client's asset bundles.
 *
 * The bundles are XOR-encrypted with a single byte, 0x47. The first seven
 * bytes of every one of them decrypt to `UnityFS`, and the runs of 0x47 that
 * fill the header are zero bytes - which is how the key was read off a hex
 * dump rather than out of the assembly:
 *
 *     12 29 2e 33 3e 01 14   ^ 0x47 = "UnityFS"
 *
 * Underneath is an ordinary Unity 5.3.6p5 bundle, format version 6, with its
 * directory and its single data block compressed with LZ4HC (the `flags` field
 * reads 0x43: compression 3). LZ4 block decompression is forty lines and has
 * no dependency, so it is here rather than in a package.
 *
 * What comes out is the serialized file the bundle holds. GameObject and
 * Transform names inside it are stored as a 4-byte little-endian length and
 * that many bytes, the same framing the BotZone names were read with - so
 * `names` lists them without a full parse of the type tree.
 *
 *     npm run unbundle -- <bundle> [output]      unpack it
 *     npm run unbundle -- <bundle> --names       list the names inside
 */

import fs from 'node:fs';
import path from 'node:path';

import cfg from '../src/config.ts';

const KEY = 0x47;

/** LZ4 block format: a token, then literals, then a back-reference. */
function lz4(src: Buffer, from: number, to: number, size: number): Buffer {
	const dst = Buffer.allocUnsafe(size);
	let s = from;
	let d = 0;
	while (s < to) {
		const token = src[s++]!;
		let literals = token >> 4;
		if (literals === 15) {
			let n: number;
			do {
				n = src[s++]!;
				literals += n;
			} while (n === 255);
		}
		src.copy(dst, d, s, s + literals);
		s += literals;
		d += literals;
		if (s >= to) break;
		const offset = src[s]! | (src[s + 1]! << 8);
		s += 2;
		let match = token & 15;
		if (match === 15) {
			let n: number;
			do {
				n = src[s++]!;
				match += n;
			} while (n === 255);
		}
		match += 4;
		// The ranges may overlap, so this copies a byte at a time on purpose.
		let p = d - offset;
		for (let i = 0; i < match; i++) dst[d++] = dst[p++]!;
	}
	return dst.subarray(0, d);
}

export interface Unpacked {
	/** The serialized file and its .resource companion, as the bundle names them. */
	files: Array<{ name: string; offset: number; size: number }>;
	data: Buffer;
}

export function unpack(file: string): Unpacked {
	const b = fs.readFileSync(file);
	for (let i = 0; i < b.length; i++) b[i]! ^= KEY;

	let o = 0;
	const cstr = (): string => {
		let s = '';
		while (b[o] !== 0) s += String.fromCharCode(b[o++]!);
		o++;
		return s;
	};

	const signature = cstr();
	if (signature !== 'UnityFS') {
		throw new Error(`${path.basename(file)}: not a bundle after XOR 0x47 (got "${signature}")`);
	}
	o += 4; // format version
	cstr(); // unity version
	cstr(); // unity revision
	o += 8; // total size
	const packedDirectory = b.readUInt32BE(o);
	o += 4;
	const directorySize = b.readUInt32BE(o);
	o += 4;
	const flags = b.readUInt32BE(o);
	o += 4;
	if ((flags & 0x200) !== 0) o = (o + 15) & ~15;

	const directory =
		(flags & 0x3f) === 0
			? b.subarray(o, o + directorySize)
			: lz4(b, o, o + packedDirectory, directorySize);
	o += packedDirectory;

	let i = 16; // the uncompressed-data hash
	const blockCount = directory.readUInt32BE(i);
	i += 4;
	const blocks: Array<{ size: number; packed: number; flags: number }> = [];
	for (let n = 0; n < blockCount; n++) {
		const size = directory.readUInt32BE(i);
		const packed = directory.readUInt32BE(i + 4);
		const f = directory.readUInt16BE(i + 8);
		i += 10;
		blocks.push({ size, packed, flags: f });
	}

	const fileCount = directory.readUInt32BE(i);
	i += 4;
	const files: Unpacked['files'] = [];
	for (let n = 0; n < fileCount; n++) {
		const offset = Number(directory.readBigUInt64BE(i));
		const size = Number(directory.readBigUInt64BE(i + 8));
		i += 20; // + its own flags
		let name = '';
		while (directory[i] !== 0) name += String.fromCharCode(directory[i++]!);
		i++;
		files.push({ name, offset, size });
	}

	const parts: Buffer[] = [];
	for (const block of blocks) {
		parts.push(
			(block.flags & 0x3f) === 0
				? b.subarray(o, o + block.packed)
				: lz4(b, o, o + block.packed, block.size)
		);
		o += block.packed;
	}
	return { files, data: Buffer.concat(parts) };
}

/** Does the serialized file carry a length-prefixed name exactly equal to this? */
export function hasName(data: Buffer, name: string): boolean {
	const prefix = Buffer.alloc(4);
	prefix.writeUInt32LE(name.length);
	return data.includes(Buffer.concat([prefix, Buffer.from(name, 'latin1')]));
}

/** Every length-prefixed name that looks like one, sorted. */
export function names(data: Buffer): string[] {
	const found = new Set<string>();
	for (let i = 0; i + 4 < data.length; i++) {
		const n = data.readUInt32LE(i);
		if (n < 2 || n > 48 || i + 4 + n > data.length) continue;
		let printable = true;
		for (let j = 0; j < n; j++) {
			const c = data[i + 4 + j]!;
			if (c < 0x20 || c > 0x7e) {
				printable = false;
				break;
			}
		}
		if (!printable) continue;
		const s = data.toString('latin1', i + 4, i + 4 + n);
		if (/^[A-Za-z_][A-Za-z0-9_. ()-]*$/.test(s)) found.add(s);
	}
	return [...found].sort();
}

/** Where the client keeps them. */
export function bundlePath(relative: string): string {
	return path.join(
		cfg.clientDir ?? '',
		'Escape from Tarkov Alpha_Data',
		'StreamingAssets',
		'Windows',
		relative
	);
}

function main(): void {
	const [file, second] = process.argv.slice(2);
	if (!file) {
		console.log('usage: npm run unbundle -- <bundle> [output | --names]');
		process.exit(1);
	}
	const full = fs.existsSync(file) ? file : bundlePath(file);
	const { files, data } = unpack(full);
	console.log(`${path.basename(full)}: ${files.length} files, ${data.length} bytes unpacked`);
	for (const f of files) console.log(`  ${f.name}  @${f.offset} ${f.size}`);

	if (second === '--names') {
		console.log('');
		for (const n of names(data)) console.log(n);
		return;
	}
	if (second) {
		fs.writeFileSync(second, data);
		console.log(`\nwritten to ${second}`);
	}
}

if (import.meta.filename === process.argv[1]) main();
