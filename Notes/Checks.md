# Verification record for version 0.9.0

The campaign tests are automated. A typical playtime for human players has yet to be measured. The [build guide](Building.md) gives the commands for repeating the tests.

## Weekly clock

The first four weeks have seven shifts of 19, 39, 64 and 83 seconds respectively. From week five each shift lasts 104 seconds. Only a weekly settlement can award a certificate. Sixty-four certificates therefore require at least 7 × (19 + 39 + 64 + 83 + 60 × 104) = **45,115 seconds** of active play, or **12 h 31 min 55 s**. Menu time is separate. Missed targets add weeks. A career keeps working after the closing sequence.

### Real-time trials

Two automated careers completed their 64th weigh-in while running at normal speed on an Apple silicon Mac. Both ran without graphics in standalone Unity test players. “Reduced detail” uses the smaller simulation budget on that same computer. It does not measure phone performance or battery life.

| Real-time player | Shifts | Passes | Active game time | Elapsed test time |
| --- | --- | --- | --- | --- |
| [Full detail](Trials/Realtime-Desktop.csv) | 448 | 5,008 | 12 h 31 min 55 s | 45,115.11 s |
| [Reduced detail](Trials/Realtime-Portable.csv) | 448 | 5,008 | 12 h 31 min 55 s | 45,115.02 s |

[Trial.cs](../Game/Assets/Scripts/Trial.cs) runs the fixed 60 Hz simulation against a monotonic stopwatch. The timer starts after initialization. Each CSV row records the settlement before buying the next week’s equipment. All 128 rows matched the original Unity logs. The difference between the scheduled close and the recorded settlement ranged from 0.00 to 0.20 seconds. Neither run paid early.

The two development players started before final art, dashboard and audio adjustments. Their simulation rules, save checks, hydraulics, gravel, pan and campaign drivers match the release source byte for byte. The final assets and a fresh build of the source were checked separately.

### Accelerated trials

| Accelerated desktop QA player | Shifts | Passes | Active game time | Elapsed test time |
| --- | --- | --- | --- | --- |
| [Full detail](Trials/Desktop.csv) | 448 | 5,008 | 12 h 31 min 55 s | 572.00 s |
| [Reduced detail](Trials/Portable.csv) | 448 | 5,008 | 12 h 31 min 55 s | 420.38 s |

The accelerated players advanced the same fixed simulation steps with the clock uncapped. Both completed at week 64.

### Campaign coverage

All four [tours](../Game/Assets/Scripts/TourTrial.cs) covered 86.523 km, 36 hands-on pans, 63 sets of three samples, all 16 historical photographs, 20 caches, 60 loads across all 14 heavy machines and two stockpile runs. The driver used the in-game stroke assistance in hand-wash and direct-control modes. Each sale was compared with the same week restored from a sealed save. An early payout, a duplicate sale or a difference in net proceeds would fail the trial. The final career was exported and reloaded with every certificate intact.

[Balance](../Tools/Balance/Program.cs) separately ran 12 buying and work strategies across four profiles and three seeds. They finished in 64 to 66 weeks, between 12.532 and 12.936 active hours. The suite also checked 5,040 combinations of sluice settings and conservation of the stockpile and sealed gold.

```sh
node Tools/trial.mjs check Notes/Trials/Realtime-Desktop.csv Notes/Trials/Realtime-Portable.csv --real
node Tools/trial.mjs check Notes/Trials/Desktop.csv Notes/Trials/Portable.csv
```

## Machine and environment checks

| Test | Observed result |
| --- | --- |
| Blender fit checks | 3,429 motion samples, 42,977 part pairs and 4,101 detailed mesh tests. No detected strikes. |
| Unity layout and swing checks | 167 yard configurations and 1,037 moving poses passed at each detail level. |
| Routes | 560 routes covering 687.46 km and 162 bridge crossings. No blocked test route. The road network itself is 33.44 km. |
| Hand pan | 24 cases at each detail setting including assisted motion and intentional spills. |
| Full-detail delivery | Across 14 heavy machines, direct cycles delivered at least 87.9%. Aligned assisted cycles delivered at least 93.5%. A 31° aiming error delivered at most 27.5%. |
| Reduced-detail delivery | Corresponding figures were 91.1%, 97.0% and 24.9%. |
| Mesh pack | 131 models, 1,015 nodes, 2,340,216 vertices and 2,296,552 triangles in the source pack. The player uses view culling and a separate distance pack. |
| Audio | The C# web decoder reproduced all 12,187,241 PCM samples from 37 sounds. |
| Film | Baku verified both masters at 1,440 frames, 24 fps, zero black frames and zero audio lag samples. The mix measured −16.05 LUFS integrated and −2.18 dBTP. |

The clean build repeated the accelerated full-detail tour in 539 seconds of elapsed test time. It completed all 64 weeks in 45,115 active seconds. In that run the total recovered was 718,519.400 g, compared with 717,526.880 g in the first full-detail test. Physical load delivery can vary a little between runs. Timing, the seven-day payout gate and save checks are independent of those differences.

The percentages describe controlled loads in the game. Real excavator performance and commercial recovery rates are outside the scope of this simulation.

## Platform coverage

- **macOS** — Opened the extracted Apple silicon player on Metal. Verified its ad hoc code signature. Also built a QA player from a clean export of the source.
- **Windows** — Launched the extracted x64 download with Wine and Vulkan through MoltenVK on Apple silicon. The compatibility layer reported an unsupported unused URP decal-clear shader and a presentation timeout. The game initialized. Native Windows, Direct3D drivers and a broad range of GPUs still need testing.
- **Linux** — Launched the extracted x64 tarball on Debian in a virtual machine with x86 translation and software rendering. Captured the title and opening river shift. This is a functional smoke test.
- **Android** — Verified the APK signature. On an ARM64 Android API 36 emulator, finished an opening week, bought and drove the ATV, installed the updated package over it and resumed in week two. Performance on physical devices remains unmeasured.
- **iOS** — Compiled both SDKs from the Unity exports. Rebuilt the device app and Simulator app from the extracted player-only Xcode project and compared their complete Data folders with the original builds. Ran the simulator package on an iPhone 17 Pro simulator and exercised the depot, inspection bay, workshop, crew board, map, ledger and settings with touch input. Repeated the depot, crew, map, shift log and hand pan checks in landscape on iPhone 13 mini and iPad (A16) simulators. The device build is unsigned. No physical iPhone or iPad test was performed.
- **Web** — Exercised the public player with a keyboard, mouse and emulated touch. Checked a weekly weigh-in, browsing and rotating equipment, manual washing, the plant valve and a career backup transfer. The marketing site was tested at 14 viewport sizes, including keyboard navigation, all equipment entries, all photographs, trailer playback and the caption track.

## Public browser and download tests

[The browser test](../Tools/Web/career.cjs) started a career on the [public site](https://nearbycoder.github.io/silt-and-steel/play/), panned for gold and reloaded the page. It verified progress and a zero bank balance before the weekly weigh-in. After exporting the first slot and loading the file into the second slot, both exports matched byte for byte.

| Browser | Environment | Reload and transfer |
| --- | --- | --- |
| Chrome 159.0.8154.112 | macOS | Passed |
| WebKit 27.2 | macOS, Playwright | Passed |
| Firefox 162.0.1 | Debian 13 virtual machine, Xvfb and Mesa | Passed |

In a separate public Chrome playthrough, the QA player supplied a week 64 checkpoint from the clean source tour. The checkpoint had 63 certificates and placed the player at Alder Bend. The browser ran all seven shifts of the last week at normal speed, including a 5.31 km drive to Crown Divide and a two-stick load with the Continental. Keyboard input alone brought the bucket back to the pile. The bin caught 89% of the load. Separate tests of the local web build covered the Pika 28 and Grouse 90 with the same controls.

The final weigh-in was reloaded before payment. Both copies showed 25.602 kg and a net $1,953,435.86. Gross sales less crew shares and expenses matched that amount to the cent. The browser played the closing sequence and returned to mining. A fresh export after the next reload showed 64 unique certificates, two more loads on day one of week 65 and the balance from that one sale. Replaying the ending from the claim book preserved the completed record.

In Safari on the iPhone 17 Pro simulator, the portrait prompt cleared on rotation. The player washed by hand and used assisted panning, weighed 1.46 g at the end of day seven and banked $128.47. After buying the $79 Trail 250 and reloading, the save resumed in week two with $49.47 and the ATV. Steering, headlights and the map worked with touch controls.

[The illustrated controls](../Tools/Web/controls.cjs) were checked at 21 viewport sizes in Chromium and WebKit, covering all 13 photographs, keyboard commands, taps and direct links. The gallery loads its photos on demand.

[The delivery check](../Tools/Web/published.mjs) read all 134 public site files and all nine release files without a GitHub login. The site content matched the checkout. The release manifest matched GitHub’s digest and all eight downloads matched the manifest. A second pass verified HTTP byte ranges on the large files.

The local packaging test opens all player archives, checks the expected executable or Xcode project, compares the included notices and validates the WebAssembly and data headers. This version is a preview built with a beta editor.
