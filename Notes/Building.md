# Building Silt & Steel

Work from the root of a complete checkout. The [Unity project](../Game) includes the game assets. Blender, Baku and artwork tools are optional unless you change the art or make a new film.

## Tools used for version 0.9.0

- Unity 7 beta **7000.0.0b2** (60b2a45256de). The editor version lives in [ProjectVersion.txt](../Game/ProjectSettings/ProjectVersion.txt). Add the platform modules you need through Unity Hub, including the SDK, NDK and OpenJDK dependencies for Android. Activate the editor before a batch build.
- The [package manifest](../Game/Packages/manifest.json) and lock file pin URP, the Input System and uGUI. Allow Unity to resolve packages on first import.
- Node.js 26.14.0 ran the build and packaging scripts. These use built-in modules. The numerical, audio and mesh tests use .NET SDK 10.
- This release used Apple silicon, macOS and Xcode 27.3 for the native Apple builds. Run iOS and packaging steps on macOS. Other players can be generated on hosts with the corresponding build support.

## Run or build

In Unity Hub, open `Game`, then open `Assets/Scenes/Gannet.unity` and enter Play mode. The scene starts with a single bootstrap object. [ClaimGame](../Game/Assets/Scripts/ClaimGame.cs) assembles the district at runtime.

```sh
node Tools/build.mjs mac
node Tools/build.mjs windows
node Tools/build.mjs linux
node Tools/build.mjs android
node Tools/build.mjs ios
node Tools/build.mjs simulator
node Tools/build.mjs web --pages
```

Each command stages the project under `Builds/EditorCache/<target>`, builds the player and checks the editor log for compilation and shader errors. Reuse the cache for incremental builds. Do not edit the staged copy. Each run replaces its Assets, Packages and ProjectSettings. Keep only one build per target active.

| Environment variable | Purpose |
| --- | --- |
| `UNITY` | Full path to the editor executable if it is outside the matching Hub directory |
| `SILT_OUTPUT` | Player output directory, normally `Builds` or `Builds/QA` |
| `SILT_CACHE` | Root for disposable per-target copies and editor logs |
| `SILT_PLAYER` | Override the QA executable when running a trial |
| `SILT_RELEASE` | Optional destination for packaged downloads |
| `SILT_JOBS` | Maximum simultaneous Xcode jobs per target, eight by default |

When sharing a build, use a neutral path for the cache and output, outside personal folders. Keep backups, local preferences, symbols, private signing files and generated IDE settings out of the source tree and release.

### Apple devices and Simulator

```sh
Tools/apple.sh device
Tools/apple.sh sim
```

The two commands compile the corresponding Unity exports into separate `Builds/Native` directories with signing disabled. The **device** output needs a provisioning profile and signature before it can go on an iPhone or iPad. Use [the installation guide](Playing.md) for a development device. The **sim** output targets Apple silicon Simulator.

The smaller [player project](../Tools/apple-project.mjs) in the Xcode download can be built for both devices and Apple silicon Simulator. It includes the precompiled Unity framework for each SDK. Xcode selects the correct binaries and data via `PLATFORM_NAME` and assembles the game using standard resource and framework build phases. No editor, IL2CPP toolchain or script phase is needed to launch or sign the packaged player. To change C# or content, rebuild the two original Unity exports and native products first.

```sh
node Tools/apple-project.mjs Builds Builds/Native Builds/Preview/iOS
open Builds/Preview/iOS/Unity-iPhone.xcodeproj
```

Use a new output directory. The packager checks which data files are identical before sharing them. It keeps separate copies of the engine, startup configuration and SDK-specific metadata.

### Browser player

The web build stages each WAV as losslessly packed PCM for [the browser audio path](../Tools/Web/pcm.mjs). Other platforms keep Unity’s native audio import. The build corrects one touch callback in [the 7000.0.0b2 web framework](../Tools/Web/touch.mjs) and checks that the modified payload decompresses. When upgrading the editor, retest touch controls and audio on the new framework.

`--pages` copies the loader, data, framework, WebAssembly and streaming assets into [docs/play](../docs/play). It preserves the custom shell. GitHub Pages serves the `docs` directory from `main`. Unity’s gzip fallback makes the static player independent of custom HTTP compression headers. The [.nojekyll](../docs/.nojekyll) marker keeps the build files intact. Preserve relative URLs when hosting under a subdirectory. The player needs a web origin. Opening the HTML directly from disk will not load the game.

After changes to the equipment catalog, regenerate the marketing stills and catalog together using [the art guide](Workshop.md). Update fixed release URLs in [the page](../docs/index.html) and [download checker](../Tools/verify-downloads.mjs) together.

## Tests

```sh
dotnet run --project Tools/Balance -c Release
dotnet run --project Tools/MeshCheck -c Release
node Tools/Web/test.mjs
```

The balance suite links the game’s production code and runs several buying and working strategies. The binary mesh test decodes the packed scene. The audio test passes the browser payloads through the C# decoder and compares every PCM sample with its source.

The standalone QA player includes the `SILT_QA` driver. Keep it separate from downloads. Substitute the matching host platform for `mac`.

```sh
node Tools/build.mjs mac --qa
node Tools/trial.mjs roads
node Tools/trial.mjs bucket
node Tools/trial.mjs yard
node Tools/trial.mjs slew
node Tools/trial.mjs tour
node Tools/trial.mjs tour --lite
```

Results are in `Builds/Trials`. A new directory is created for every invocation. Modes `pans`, `hands`, `ground`, `heaps` and `valves` isolate the corresponding tests. The `bucket` mode checks every heavy machine. The `--lite` flag chooses the reduced-detail physics and presentation settings used on mobile and web. It does not emulate a phone.

- `accelerated` plays the production path as fast as the host permits.
- `tour` also performs manual washes, visits sampling flags, collects photographs, drives routes, runs loads on the sticks and clears the stockpile.
- `real` and `realtour` pace those two drivers against a monotonic clock. Allow over 12½ hours on an awake computer. These are automated campaigns.
- `node Tools/trial.mjs check path/to/trial.csv --real` verifies a real-time ledger including each payout deadline. Omit `--real` for an accelerated ledger.

The runner checks a save before each settlement, attempts a second sale, compares both payout calculations and checks the final career export. The CSV columns record week, cumulative shift time, elapsed time, certified cuts, equipment and roster indices, cumulative passes, weekly washed volume in m³, gold in grams, net income and end-of-week cash.

### Test the public site

Run `node Tools/Web/published.mjs` from a checkout of the deployed site. This compares the public release against its checksum manifest, walks the published site files, and requests the first 4 KiB of large downloads to check range support, bytes and total lengths. With `--full`, it streams and hashes every byte, including the native downloads and both films. Allow about 1.5 GB for the full pass. Neither mode uses a GitHub login.

The browser test uses Playwright in a temporary profile and writes the test career and screenshots under `Builds/Trials`. It opens the public game, starts panning, checks the shift after a reload, exports the career, restores into slot two and compares both files. It uses a fixed 1360 × 765 canvas. The browser needs working WebGL 2 support.

```sh
npm install --no-save --no-package-lock playwright-core@1.66.1
node node_modules/playwright-core/cli.js install chromium webkit firefox
node Tools/Web/career.cjs chromium
node Tools/Web/career.cjs webkit
node Tools/Web/career.cjs firefox
```

Run `node Tools/Web/controls.cjs chromium` or `node Tools/Web/controls.cjs webkit` to check the illustrated controls at 21 viewport sizes. This script tests the marketing site without fetching the player or trailer.

To check another deployment, pass its player URL as the second argument to `career.cjs` or its site URL to `controls.cjs`. Set `SILT_BROWSER` to use a specific executable, or `SILT_HEADED=1` to show the test browser. An isolated Linux environment with Xvfb and Mesa can run the Firefox test when the host lacks a suitable browser profile.

## Package downloads

On the macOS build host, place the verified 1080p film at `Builds/Release/Silt-and-Steel-Trailer-1080p.mp4`, then run the following commands after generating all targets.

```sh
node Tools/package.mjs all
node Tools/verify-downloads.mjs
```

Individual package keys are `mac`, `windows`, `linux`, `android`, `xcode`, `device` and `sim`. The next two arguments optionally select the Unity output and Xcode product roots. Regenerate `SHA256SUMS.txt` with `node Tools/package.mjs checksums` after replacing a download. Run the verifier again. It checks archive integrity, entry points, notices, release links, hashes, browser compression and file size limits. Build products belong in release attachments. Only the playable web build, marketing media and static site live under `docs`.
