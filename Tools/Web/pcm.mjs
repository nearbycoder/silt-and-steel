// Pack the score and effects without changing their samples. For each
// 128-frame block choose the finite difference that needs the fewest bits.
// Predictors carry across blocks within a channel, never across channels.
export function compressPcm(wave) {
  if (wave.length < 44 || wave.toString('ascii', 0, 4) !== 'RIFF' ||
      wave.toString('ascii', 8, 16) !== 'WAVEfmt ' || wave.readUInt32LE(16) !== 16 ||
      wave.readUInt16LE(20) !== 1 || wave.readUInt16LE(34) !== 16 ||
      wave.toString('ascii', 36, 40) !== 'data' || wave.readUInt32LE(40) !== wave.length - 44)
    throw new Error('Expected a canonical 16-bit PCM file from Art/Sound.');
  const channels = wave.readUInt16LE(22), rate = wave.readUInt32LE(24);
  const count = (wave.length - 44) / 2;
  if (![1, 2].includes(channels) || count === 0 || count % channels)
    throw new Error('Invalid interleaved audio.');
  const samples = new Int16Array(count);
  for (let i = 0; i < count; ++i) samples[i] = wave.readInt16LE(44 + 2*i);
  const bytes = Buffer.alloc(16 + count*2 + channels*Math.ceil(count/channels/128));
  bytes.write('S16B');
  bytes.writeUInt32LE(channels, 4);
  bytes.writeUInt32LE(rate, 8);
  bytes.writeUInt32LE(count, 12);
  let cursor = 16;
  const codes = Array.from({length:4}, () => new Uint16Array(128));
  for (let ch = 0; ch < channels; ++ch) {
    for (let start = ch; start < count; start += channels*128) {
      const size = Math.min(128, (count-start+ch)/channels);
      let bits = 17, order = 0;
      for (let p = 0; p < 4; ++p) {
        let peak = 0;
        for (let j = 0, i = start; j < size; ++j, i += channels) {
          const a = samples[i-channels] || 0, b = samples[i-2*channels] || 0, c = samples[i-3*channels] || 0;
          const estimate = p === 0 ? 0 : p === 1 ? a : p === 2 ? 2*a-b : 3*a-3*b+c;
          const diff = ((samples[i] - estimate) << 16) >> 16;
          const value = (diff << 1) ^ (diff >> 31);
          codes[p][j] = value;
          peak |= value;
        }
        const width = 32 - Math.clz32(peak);
        if (width < bits) { bits = width; order = p; }
      }
      bytes[cursor++] = order << 5 | bits;
      let reservoir = 0, used = 0;
      for (let j = 0; j < size; ++j) {
        reservoir |= codes[order][j] << used;
        used += bits;
        while (used >= 8) {
          bytes[cursor++] = reservoir & 255;
          reservoir >>>= 8;
          used -= 8;
        }
      }
      if (used) bytes[cursor++] = reservoir;
    }
  }
  return bytes.subarray(0, cursor);
}
