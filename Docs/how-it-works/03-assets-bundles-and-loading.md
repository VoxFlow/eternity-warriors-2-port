# Assets, bundles and loading

## How the original loads content

The shipped game is bundle-based. At start its loader runs a version check against Glu's content servers, opens each bundle with
`WWW.LoadFromCacheOrDownload`, resolves 4,830 asset ids and loads 38 scenes by their database names. Assets are loaded from a
bundle by id. The store data is read through the bundle's main asset, at 4 places in the code.

## Rebuilt bundles

Unity 6 cannot load Unity 4 bundles. The port's build therefore rebuilds the 11 bundles as Unity 6 bundles from the project, with
the shipped bundle file names, the asset ids as asset names and the database's scene names. It writes the new bundle hashes into
the database for the build only and restores the file byte for byte afterwards. The original loader then runs unchanged.

The database ids equal the shipped bundle contents, 4,830 of 4,830 (**proven**). This rests on exporting the data bundle by bundle:
an export grouped by asset type could prove only 218 of the 4,830 ids. 40 assets that the shipped build stored in another bundle
are stored in their own id's bundle, because Unity 6 cannot address an asset stored in another bundle. No behaviour change is
expected, because the loader opens every bundle before it loads any asset (**inferred**).

The maintainer rejected the simpler route of running the player in the game's non-bundle mode: the shipped load path, its cache
and its load timing would then never run.

## Adapters on the load path

- **Main asset** ([CD-010](../technical/compatibility-register.md#cd-010)). Unity 4 bundles carry a main asset; Unity 6 bundles
  have none. At the 4 reads the adapter loads the shipped main container by its name instead.
- **Cache format** ([CD-062](../technical/compatibility-register.md#cd-062)). Unity 4.2.1's bundle cache held plain serialized
  files, read without decompression; Unity 6 recompresses cached bundles to LZ4 by default. The port stores them uncompressed,
  as 4.2.1 did. On phone A, LZ4 decompression in a level's first frame fell from 70 call-stack samples to 0.
- **Bundles read in place, Android only** ([CD-071](../technical/compatibility-register.md#cd-071)). The maintainer chose this
  divergence after the installed Android port took about 750 MB. The Android bundles are built LZ4 and read in place from the
  APK, with no cache copy. On a tablet the install then took 244.9 MB plus 7.0 MB of external files. The Windows player and the
  editor keep the shipped flow (LZMA bundles and the cache).
- The dead version-check host is answered as an offline device would see it; see [online services](17-online-services.md).

## Data repaired once

- **Textures** ([CD-025](../technical/compatibility-register.md#cd-025)). 498 textures are stored as native textures holding the
  shipped mip levels: RGBA4444, RGB24 and DXT5 bit for bit, ETC decoded per level because a Windows build refuses ETC1. Unity
  4.2.1 applies the quality level's texture limit to every 2D texture; Unity 6 exempted these 498. With the exemption removed
  ([CD-074](../technical/compatibility-register.md#cd-074)) they draw from mip 1 at the shipped "Fastest" level, like the rest.
  That rule is **proven** by output in both engines, on PC.
- **Asset names** ([CD-037](../technical/compatibility-register.md#cd-037)). The ripper adds a suffix to same-named objects in one
  folder, and Unity 6 names an imported asset after its file. A font's label spacing is chosen by its name, so every label using
  that font was 34 % wider. 58 assets were moved so that the file name is the shipped name; the pause screen's text then equals
  4.2.1's on all 17 labels.
- **Compressed meshes** ([CD-040](../technical/compatibility-register.md#cd-040)). Unity 6 decodes Unity 4's compressed meshes
  differently: normals up to 0.198 off and dragon positions up to 0.014 m. The 48 meshes now carry the values the 4.2.1 editor
  decoded, uncompressed, and 99 of 99 loaded instances are bit-identical to 4.2.1.
- **Export damage.** The exporter garbled the hexadecimal integer arrays in its YAML; 252 of 252 were repaired from the shipped
  values. The shipped tag table starts with an empty tag, which would shift every run-time tag by one; it was removed.

## Editor Play

The project keeps the developers' state: bundle mode off and asset ids resolved through generated pointers, so Editor Play runs
the game's non-bundle path. The build tool writes the shipped state (bundle mode on, the bootstrap scene only) into every player
build. That the developers worked this way is **supported** by the game's non-bundle branches, which keep resolved references.

In the editor, game code writes into bundle material assets during Play. A guard reloads those materials from disk when Play ends
([CD-083](../technical/compatibility-register.md#cd-083)), as a device would. Whether the 4.2.1 editor kept such writes is
**inferred**, not probed.

## Where to go next

- [Shaders](04-shaders.md)
- [Building from source](../release/building-from-source.md)
- [Timing and frame pacing](14-timing-and-frame-pacing.md), for the 2.5-second loading screen hold
