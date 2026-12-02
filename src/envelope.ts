/**
 * The response envelope, which every answer this server gives is wrapped in.
 *
 * The client deserializes into `_E172<T>` (`-.cs:20239`):
 *
 *     public sealed class _E172<_E000> { public int err; public string errmsg;
 *                                        public _E000 data; }
 *
 * and builds its own result from it (`-.cs:21663`):
 *
 *     Error = (obj.err == 0) ? null : errmsg + <known code text>
 *
 * So `err: 0` is success and the handler's payload goes in `data`; a non-zero
 * `err` with an `errmsg` is how a request is refused with a reason the UI can
 * show. It lives in its own module so anything that answers the client can
 * build one without reaching for the route table.
 */

import type { Envelope } from './types.ts';

export function ok<T>(payload?: T, extra?: Record<string, unknown>): Envelope<T | null> {
	return {
		err: 0,
		errmsg: null,
		data: payload === undefined ? null : payload,
		...(extra ?? {})
	};
}

/** A refusal the client shows to the player, e.g. a nickname it cannot have. */
export function refuse(reason: string, code = 256): Envelope<null> {
	return { err: code, errmsg: reason, data: null };
}
