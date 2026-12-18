// CD-047 (COMPAT_DEBT.md), KB census lead F7 / KB L-DATA-41, user decision 2026-11-17 ("Do it").
// The shipped SoundManager.StreamPlay streams StreamingAssets MP3 music (WWW.GetAudioClip(false, true, AudioType.MPEG)) and restarts it
// in 5-second slots when the source stops playing (!isPlaying). Unity 4.2.1's Android player (FMOD Ex 4.42.07; IDA, Reports/F7/FMOD_TRADE_20261117.md):
//   - Unity's WWW open callback gives FMOD the file size; CodecMPEG::openInternal (sub_486868) sets the stream length to 1152 x the Xing
//     frame count, or, without a Xing header, to FMOD's ESTIMATE 1152 x (ceil(file bytes / S) + 1), S = the first frame's size rounded
//     up to even, and then clears the codec's exact-length bit (+220 bit 0);
//   - the stream fill (sub_4DC9B8) reads until end of file when that bit is clear and zero-fills after it (flag 0x8);
//   - ChannelStream::updateStream (sub_4CEE14) finishes a non-looping stream when the PLAYED position passes length - 1 with flag 0x8 set.
//   So a track ends at the estimate: past the data with silence when the estimate is longer (battle_1: +1 frame), and before the data
//   end, cutting the tail, when it is shorter (5 of the 9 shipped tracks, 4 to 9 frames). The fill always runs 16,384 to 32,768 samples
//   ahead of playback (createSoundInternal: refill chunk = Unity's decodebuffersize 16,384, ring = 2 chunks), more than the largest
//   shortfall (map_full, 10,368), so every track ends exactly at the estimate (to the stream thread's update step).
// Unity 6 decodes the file and pads 17 to 33 frames of digital zeros after the data (measured on all 9 tracks: offset 0, F7StreamProbe
// v1.3 PCM dumps vs ffmpeg, Inventory/probes/f7_stream/out/pcm9_compare.txt), so it reports isPlaying 0.4 to 0.86 s longer.
// This stops the music source at 4.2.1's end (StreamEnd). It does nothing when that end is unknown (not MPEG-1 layer III) or not before
// the clip's own end.
// Call sites (SoundManager): StreamPlay after Play -> Watch(source, clip, StreamEnd(www.bytes)); Update -> Tick.
// Harness switch: -ew2mp3end off. Diagnostics (EW2Pilot summary): Watches, Ends, LastData (the data's own samples), LastEnd, LastClip,
// LastStopAt.
using UnityEngine;

namespace Glu.EngineCompat
{
	public static class EW2Mp3End
	{
		static AudioSource s_Src;
		static AudioClip s_Clip;
		static int s_End = -1;
		static bool s_Parsed;

		static readonly int[] BR1 = { 0, 32, 40, 48, 56, 64, 80, 96, 112, 128, 160, 192, 224, 256, 320 };   // MPEG-1 layer III, kbit/s
		static readonly int[] BR2 = { 0, 8, 16, 24, 32, 40, 48, 56, 64, 80, 96, 112, 128, 144, 160 };      // MPEG-2 / 2.5 layer III
		static readonly int[] SR1 = { 44100, 48000, 32000 };

		// diagnostics: the samples (per channel) the file's complete MPEG layer III audio frames hold: an ID3v2 tag is skipped, the walk stops at the
		// first byte that is not a valid frame header (an ID3v1 "TAG", junk) or at a frame running past the end. -1: no frame, free
		// format, or a layer other than III (the caller then leaves the clip alone).
		public static int DataSamples(byte[] b)
		{
			if (b == null || b.Length < 4) return -1;
			int i = 0;
			if (b.Length >= 10 && b[0] == 'I' && b[1] == 'D' && b[2] == '3')
				i = 10 + ((b[6] & 0x7F) << 21 | (b[7] & 0x7F) << 14 | (b[8] & 0x7F) << 7 | (b[9] & 0x7F)) + ((b[5] & 0x10) != 0 ? 10 : 0);
			long samples = 0; int frames = 0;
			while (i + 4 <= b.Length)
			{
				if (b[i] != 0xFF || (b[i + 1] & 0xE0) != 0xE0) break;
				int ver = (b[i + 1] >> 3) & 3, layer = (b[i + 1] >> 1) & 3, bri = b[i + 2] >> 4, sri = (b[i + 2] >> 2) & 3, pad = (b[i + 2] >> 1) & 1;
				if (ver == 1 || layer != 1 || bri == 0 || bri == 15 || sri == 3) { if (frames == 0) return -1; break; }   // reserved, not layer III, free format
				bool m1 = ver == 3;
				int sr = SR1[sri] / (m1 ? 1 : ver == 2 ? 2 : 4);
				int br = (m1 ? BR1[bri] : BR2[bri]) * 1000;
				int size = (m1 ? 144 : 72) * br / sr + pad;
				if (size < 4 || i + size > b.Length) break;   // a frame cut off by the end of the file is not complete
				samples += m1 ? 1152 : 576;
				frames++;
				i += size;
			}
			return frames == 0 || samples > int.MaxValue ? -1 : (int)samples;
		}

		// Unity 4.2.1 / FMOD Ex 4.42.07's stream length for an MPEG-1 layer III file (see the header): the Xing frame count x 1152 when the
		// first frame holds a "Xing" header with its frames field, else 1152 x (ceil(file bytes / S) + 1), S = the first frame's size
		// rounded up to even. The first frame is found after an ID3v2 tag; the file bytes include every tag. -1: no MPEG-1 layer III
		// first frame (the caller then leaves the clip alone).
		public static int StreamEnd(byte[] b)
		{
			if (b == null || b.Length < 4) return -1;
			int i = 0;
			if (b.Length >= 10 && b[0] == 'I' && b[1] == 'D' && b[2] == '3')
				i = 10 + ((b[6] & 0x7F) << 21 | (b[7] & 0x7F) << 14 | (b[8] & 0x7F) << 7 | (b[9] & 0x7F)) + ((b[5] & 0x10) != 0 ? 10 : 0);
			if (i + 4 > b.Length || b[i] != 0xFF || (b[i + 1] & 0xE0) != 0xE0) return -1;
			int ver = (b[i + 1] >> 3) & 3, layer = (b[i + 1] >> 1) & 3, bri = b[i + 2] >> 4, sri = (b[i + 2] >> 2) & 3, pad = (b[i + 2] >> 1) & 1;
			if (ver != 3 || layer != 1 || bri == 0 || bri == 15 || sri == 3) return -1;
			int size = 144 * BR1[bri] * 1000 / SR1[sri] + pad;
			// FMOD Ex 4.42.07 decodeXingHeader (sub_488524): the literal "Xing" (never "Info") at the fixed offset after the side info
			// (MPEG-1: 36 bytes from the frame start, 21 for mono), the frames field read raw when flags bit 0 is set
			int x = i + (((b[i + 3] >> 6) == 3) ? 21 : 36);
			if (x + 12 <= b.Length && b[x] == 'X' && b[x + 1] == 'i' && b[x + 2] == 'n' && b[x + 3] == 'g' && (b[x + 7] & 1) != 0)
			{
				long fr = (long)b[x + 8] << 24 | (long)b[x + 9] << 16 | (long)b[x + 10] << 8 | b[x + 11];
				return fr * 1152 > int.MaxValue ? -1 : (int)(fr * 1152);
			}
			int s = (size + 1) & ~1;
			long est = 1152L * ((b.Length + s - 1) / s + 1);
			return est > int.MaxValue ? -1 : (int)est;
		}

		static void Parse()
		{
			if (s_Parsed) return;
			s_Parsed = true;
		}

		// StreamPlay, right after Play: the clip now playing, 4.2.1's end for it (StreamEnd) and, for the diagnostics, the data's own count
		public static void Watch(AudioSource src, AudioClip clip, int endSamples, int dataSamples = -1)
		{
			Parse();
			s_Src = null; s_Clip = null; s_End = -1;
			if (src == null || clip == null || endSamples <= 0 || endSamples >= clip.samples) return;
			s_Src = src; s_Clip = clip; s_End = endSamples;
		}

		// SoundManager.Update, every frame: 4.2.1's end reached -> stop, as its stream finished there
		public static void Tick()
		{
			if (s_Src == null) return;
			if (s_Src.clip != s_Clip) { s_Src = null; s_Clip = null; return; }   // the game changed or cleared the clip
			if (s_Src.isPlaying && s_Src.timeSamples >= s_End)
			{
				s_Src.Stop();
				s_Src = null; s_Clip = null;
			}
		}
	}
}
