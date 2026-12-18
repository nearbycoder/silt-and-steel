# Models, field office and film

The [Unity project](../Game) ships with finished runtime assets. To author new parts or shots, start from the editable sources below. Use a clean checkout for regeneration. The studio commands replace the corresponding blend files, textures and exports in the working directory.

## Workbench

Install Blender 5.3.1 and the Anomaly Baku CLI 0.7.5, with `blender` and `ba` on your path. The `BLENDER` and `BAKU` environment variables can point to other local installations. Baku runs its own bundled Blender. The shell examples use Node 26 and a macOS QA player. Image plates for the web also use `cwebp`.

```sh
npm install --no-save --no-package-lock @napi-rs/canvas@1.2.1 @resvg/resvg-js@2.6.2
node Tools/studio.mjs typeset
node Tools/studio.mjs models
node Tools/studio.mjs motion
node Tools/studio.mjs cameras
node Tools/studio.mjs fit
node Tools/studio.mjs sound
```

Each studio job saves its output log in a fresh subdirectory of `Builds/Studio`. Open [Foundry.blend](../Art/Blender/Foundry.blend) to inspect the bind pose and [Motion.blend](../Art/Baku/Motion.blend) to view the animated assemblies. Open [Cameras.blend](../Art/Baku/Cameras.blend) for the camera moves. Key source files are linked below.

### Iron and ground

[pack.py](../Art/Blender/pack.py) assembles the model families and evaluates the meshes in Blender. It exports geometry, normals, colour attributes, baked occlusion, pivot hierarchies and a second set of meshes for distance. Changes made by hand to the blend file will be replaced when this job runs. Edit the relevant generator to make a lasting change.

- Chassis, tracks, bucket shells, pipe runs and equipment packages live in [iron](../Art/Blender/iron.py), [running gear](../Art/Blender/runninggear.py), [fleet](../Art/Blender/fleet.py) and [service](../Art/Blender/service.py).
- [The wash decks](../Art/Blender/plant.py), [separation equipment](../Art/Blender/separation.py) and [haul truck](../Art/Blender/hauler.py) have separate assemblies for their moving parts.
- [Portrait sculpts](../Art/Blender/portraits.py), [field clothing](../Art/Blender/outerwear.py) and [gloves](../Art/Blender/gloves.py) share the character rig. See [the neutral face source](../Art/Blender/Anatomy/README.md).
- [Heritage landmarks](../Art/Blender/heritage.py) give the 16 historical sites their own silhouettes. [The photographic surface list](../Art/Blender/surfaces.md) records the sky, ground and workshop textures. `node Tools/studio.mjs forest` rebuilds the distant tree and shrub atlases.

### Motion and contact

[motion.js](../Art/Baku/motion.js) runs inside Anomaly Baku. It authors the character, equipment and environmental motion, solves the hydraulic and hand contacts and samples the evaluated curves. Each clip has a unique binding in the resulting motion library. The studio runner starts with the untouched Foundry scene, checks the foot pins and saves the animated scene separately. [cameras.js](../Art/Baku/cameras.js) keys the opening view, the 25 trailer shots and the closing sequence.

In Unity, [ModelBank](../Game/Assets/Scripts/World/ModelBank.cs) maps a clip to the matching mesh pivots. [Hydraulics](../Game/Assets/Scripts/World/Hydraulics.cs) lets the operator change the joint pose on the sticks. [Gravel](../Game/Assets/Scripts/World/Gravel.cs) and [Fines](../Game/Assets/Scripts/World/Fines.cs) handle the loose load at runtime. How much material lands in the bin depends on the trajectory of the load. Animation does not predetermine the catch.

After changing a boom, hand grip, piston attachment or bin location, run `fit`, then use the [QA player](Building.md) for the `bucket`, `yard` and `slew` trials. A successful render alone cannot verify clearance or payload delivery.

### Printed interface

[Office.blend](../Art/Blender/Office.blend) contains the records desk, survey table and motor pool. The print generator lays out the individual sheets. Blender models the props, paper edges and tabletop. [Baku’s copy stand](../Art/Baku/office.js) supplies the overhead cameras. The photographed objects surround [live Unity controls](../Game/Assets/Scripts/Interface) for the logbook, work orders, crew assignments, site surveys and workshop.

```sh
node Tools/studio.mjs desks
node Tools/studio.mjs office --proof
node Tools/studio.mjs catalog --proof
node Tools/studio.mjs photos --proof
```

Review the contact sheets. Repeat the last three commands without `--proof` to render three office photographs at 3600 × 2160, 46 equipment and tool images and 12 individual crew portraits. The jobs use Baku’s native sequence renderer with Cycles and remove workstation paths from the optional PNG metadata. The inspection bay itself renders the live model.

### Game photography

Build a new QA player after changing any runtime asset. The capture arguments exist only with `SILT_QA`. Use a graphical session and keep the render window unobscured. The player quits after writing the sequence.

```sh
node Tools/build.mjs mac --qa
PLAYER="$PWD/Builds/QA/macOS/Silt and Steel.app/Contents/MacOS/Silt _ Steel"
mkdir -p Builds/Studio/press
node Art/Brand/press.cjs Builds/Studio/press.json
"$PLAYER" -screen-fullscreen 0 -screen-width 2304 -screen-height 1296 \
  -still "$PWD/Builds/Studio/press" -angles "$PWD/Builds/Studio/press.json" -look 4 \
  -logFile "$PWD/Builds/Studio/press/player.log"
node Tools/Web/presskit.mjs Builds/Studio/press
```

[The album negatives](../Art/Brand/plates.cjs) use the same still camera with a 3∶2 frame. The catalog generator reads [Basin.cs](../Game/Assets/Scripts/Simulation/Basin.cs) for prices, requirements and machine descriptions.

The [illustrated controls](https://nearbycoder.github.io/silt-and-steel/#learn-pan) use a second set of 13 exposures. The [shot list](../Art/Brand/controls.cjs) selects specific stages from the in-game pan and hydraulic controls. Each stage uses the same motion and loose gravel simulation as the player. With the QA player above and `cwebp` on your path, run these commands from the project root.

```sh
mkdir -p Builds/Studio/controls
node Art/Brand/controls.cjs plan Builds/Studio/controls.json
"$PLAYER" -screen-fullscreen 0 -screen-width 1280 -screen-height 720 \
  -still "$PWD/Builds/Studio/controls" -angles "$PWD/Builds/Studio/controls.json" \
  -logFile "$PWD/Builds/Studio/controls/player.log"
node Art/Brand/controls.cjs pack Builds/Studio/controls
```

## Trailer

The film uses the same world, people, machinery and materials as the game. The Unity player evaluates Baku’s [negative](../Art/Baku/Negative.json) at 24 frames per second. It writes 1,440 numbered images, starting with `frame_0001.png`. Use a **new** project directory for an independent cut. The following commands continue in the same shell as the capture example.

```sh
export SILT_REEL="$(mktemp -d "$PWD/Builds/Studio/film-XXXXXX")"
mkdir "$SILT_REEL/frames"
"$PLAYER" -screen-fullscreen 0 -screen-width 1920 -screen-height 1080 \
  -film "$SILT_REEL/frames" -reel "$PWD/Art/Baku/Negative.json" \
  -logFile "$SILT_REEL/frames/player.log"
node Art/Sound/score.cjs --film-only
ba edit conform --project "$SILT_REEL" --args '{"canvas":[1920,1080],"clips":[{"images":"frames/*.png","range":[1,1441]}],"audio":{"path":"divide.wav","pad_to_video":true}}'
node Art/Baku/mix.cjs "$SILT_REEL" > "$SILT_REEL/mix-ops.json"
ba edit apply --project "$SILT_REEL" --rev 0 --id FilmMix --ops "@$SILT_REEL/mix-ops.json"
ba edit build --project "$SILT_REEL" --rev 1
ba edit verify --project "$SILT_REEL" --rev 1 --stems
ba edit sheet --project "$SILT_REEL" --rev 1
```

Use the master directory returned by Baku. [The original score](../Art/Sound/score.cjs) and [field sounds](../Art/Sound/foley.cjs) are synthesized locally. [The mix](../Art/Baku/mix.cjs) places the tracks against shot boundaries and supplies the levels and spatial information for Baku’s editor. Keep the project history and source frames. For a retake, capture to a new path and use `ba edit apply` with a `media.set` operation on the current revision. Repeat the build, verification and sheet steps against the new revision.

For the website, repeat the capture and conform in a separate project at 1280 × 720. Deliver the verified web master to `docs/media/trailer.mp4`. Keep it below 100 MiB. The release uses the 1920 × 1080 master. Update the [caption track](../docs/media/trailer.vtt) and [descriptive transcript](../docs/media/trailer.txt) if the cut changes.
