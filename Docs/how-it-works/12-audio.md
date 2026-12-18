# Audio

## What the game ships

The shipped game has 179 sound-effect clips, each an MP3, mono, 44.1 kHz, kept compressed in memory, and 9 music tracks that
play as files from the game's streaming folder. The Music and Sound switches are stored in the save.

## Volume of 3D sounds

In Unity 4 a clip is 3D or not by an import setting, and a 3D mono clip on the listener's own object plays at 0.935 per channel.
In Unity 6 every audio source is 2D by default, and a 3D source at distance 0 plays at 0.707.
[CD-015](../technical/compatibility-register.md#cd-015) makes each source 3D when the shipped clip was 3D. A 3D clip played on the
listener's own object goes through a mixer group raised by 2.406 dB, to give the Unity 4 level. The Unity 4 level was measured in a
Unity 4.5.4 probe, not in 4.2.1f4 (**supported**).

## Sound effects

[CD-027](../technical/compatibility-register.md#cd-027) imports the 179 effect clips as uncompressed sound, decoded once from the
shipped MP3 data, with the shipped load settings. A check found all 179 decoded. Against an independent decoder, 149 of 179 match
with a correlation of at least 0.999 and all with at least 0.97; the rest differs in near-full-scale frames.

## Where music tracks end

The 4.2.1 Android player streams music through the FMOD library. Read from that library, it ends a streamed MP3 at a length it
estimates from the file size, which can be shorter than the data. [CD-047](../technical/compatibility-register.md#cd-047) stops the
music at the same sample. In a 260-second idle run, the home music stopped 7 ms (one frame) after that point; without the
adapter it did not stop there.

## Where to go next

- [Saves and settings](13-saves-and-settings.md)
