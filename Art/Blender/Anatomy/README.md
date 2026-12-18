# Crew anatomy

The two neutral face surfaces in [collar.json](collar.json) derive from the **Realistic** meshes in Blender Studio’s [Human Base Meshes v1.4.1](https://www.blender.org/download/demo-files/). The bundle’s README releases the supplied assets under [CC0](https://creativecommons.org/publicdomain/zero/1.0/). The unrelated Rain Rig is not used.

Only the head and neck are retained. The file contains paired point coordinates in millimetres from the midpoint of the eyes, facing +Y, and one set of shared faces. Body topology below the collar, drivers and animation data are excluded. Each miner gets a separate sculpt in [portraits.py](../portraits.py), including brow, jaw, eyes, hair, age, skin, expression and field equipment. The characters are fictional.

Game and art builds use the checked-in coordinates. To regenerate them with Blender, [download the original bundle](https://download.blender.org/demo/asset-bundles/human-base-meshes/human-base-meshes-bundle-v1.4.1.zip) and check the archive SHA-256 against `811f43accbb31a88266d932f8f5563b2d13586fca0ba2693aad1f5fe582b3515`. Unzip it and run the following from the repository root.

```sh
blender -b --disable-autoexec /path/to/human_base_meshes_bundle.blend --python-exit-code 1 --python Art/Blender/Anatomy/prepare.py
```
