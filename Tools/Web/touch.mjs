import fs from 'node:fs';
import { gunzipSync, gzipSync } from 'node:zlib';

// Unity 7000.0.0b2 generates a synchronous Emscripten touch trampoline
// for a suspending input callback. Use its own JSPI wrapper, just as for
// the player loop. Prevent scrolling during the DOM event, before the
// asynchronous callback returns. No other pointer or input paths change.
export function prepareTouch(file, version) {
  if (version !== '7000.0.0b2') return;
  const input = fs.readFileSync(file);
  const source = gunzipSync(input).toString('utf8');
  const sync = 'if(getWasmTableEntry(callbackfunc)(eventTypeId,touchEvent,userData))e.preventDefault()';
  const deferred = 'if(e.cancelable)e.preventDefault();jspiPromising(callbackfunc)(eventTypeId,touchEvent,userData)';
  if (source.includes(deferred)) return;
  if (!source.includes('jspiPromising=') || source.split(sync).length !== 2)
    throw new Error('Unexpected WebAssembly event bridge. Check touch delivery with this editor version.');
  const corrected = source.replace(sync, deferred);
  // Preserve Unity’s gzip filename and comment. Its decompression fallback
  // identifies compressed responses on static hosts by those fields.
  if ((input[3] & ~24) !== 0) throw new Error('Unexpected gzip header on the Web player.');
  let offset = 10;
  for (const flag of [8, 16]) {
    if (input[3] & flag) {
      offset = input.indexOf(0, offset) + 1;
      if (!offset) throw new Error('Incomplete gzip header.');
    }
  }
  const output = Buffer.concat([input.subarray(0, offset), gzipSync(corrected,{level:9}).subarray(10)]);
  if (gunzipSync(output).toString('utf8') !== corrected) throw new Error('Web framework verification failed.');
  fs.writeFileSync(file, output);
}
