# Gannet Basin field manual

[Play in the browser](https://nearbycoder.github.io/silt-and-steel/play/) · [Download version 0.9.0](https://github.com/nearbycoder/silt-and-steel/releases/tag/v0.9.0)

The browser game includes the entire career. Allow about 89 MB for its first load. Use a WebGL 2 browser with hardware acceleration. Click inside the player to give it the keyboard. Press **Z** for full screen where supported. Rotate a phone to landscape.

## Install a preview build

Select a file for your computer or phone from the [release](https://github.com/nearbycoder/silt-and-steel/releases/tag/v0.9.0). Compare its SHA-256 digest to the corresponding line in `SHA256SUMS.txt`. For example, run `shasum -a 256 Silt-and-Steel-macOS-arm64.zip` on a Mac or `Get-FileHash .\Silt-and-Steel-Windows-x64.zip` in PowerShell. The browser game is available if your device policy blocks preview builds.

| System | Download and launch |
| --- | --- |
| Windows x64 | Extract **Windows-x64.zip** into a folder. Open `SiltAndSteel.exe`. Keep the data folder, runtime and DLLs beside it. |
| macOS on Apple silicon | Extract **macOS-arm64.zip**. Launch **Silt and Steel.app**. The app has a local ad hoc signature and has not been notarized. |
| Linux x64 | Run `tar -xzf Silt-and-Steel-Linux-x64.tar.gz` and then `"./Silt and Steel/SiltAndSteel.x86_64"`. Keep the extracted files together. |
| Android ARM64 | **Android-arm64.apk** is a test build. Use the system package installer on a compatible device or `adb install -r Silt-and-Steel-Android-arm64.apk` on your development device. Export your career before changing signing keys or uninstalling. |
| iPhone or iPad | Play in the browser or extract **iOS-Xcode.zip** on a Mac. Open `iOS/Unity-iPhone.xcodeproj`. Choose your development team and signing profile under **Signing & Capabilities**, set an available bundle identifier, select your connected device and run the **Unity-iPhone** scheme. See [Apple’s device instructions](https://developer.apple.com/documentation/xcode/running-your-app-on-simulated-or-physical-devices). |
| iOS Simulator | Pick a simulator destination in the same Xcode project, or extract **iOS-Simulator-arm64.zip** on an Apple silicon Mac with Xcode. Boot an iPhone simulator and drag **SiltSteel.app** onto it, or run `xcrun simctl install booted SiltSteel.app` followed by `xcrun simctl launch booted com.nearbycoder.siltandsteel`. |

The Xcode package includes a compiled copy of the game for each Apple SDK. You can select your own team or a simulator destination without a local copy of Unity. Changes to gameplay and assets require a [full build from the source](Building.md).

The desktop builds do not carry publisher certificates. The Android build uses a test key. **iOS-unsigned.ipa** is a compiled device payload for a signing workflow. It cannot be installed directly on a stock phone. The simulator app runs only in Simulator.

## Day one

Choose an empty career file. At Alder Bend, start panning. Each time the white line reaches green, press the gold action again. Five perfect passes earn three rich loads. The work order tracks gravel washed. You’ll see the weight of the gold when the weekly jar opens.

For a manual wash, select **Wash by hand**. Alternate left and right to settle the heavy grains. Tilt the rim forward into the green range to wash off light gravel, then level the pan. Tip back to gather the last flakes. If you push the rim into orange you can spill gold. Seal the jar when the gravel clears.

The first seven shifts take 2 minutes and 13 seconds of active time. Bank the proceeds in the assay room. A shovel and sluice cost $46 and $67. The $79 Trail 250 lets you scout the valley early. Choosing all three costs $192. What you can afford depends on your first wash.

## Controls

The [hand pan](https://nearbycoder.github.io/silt-and-steel/#learn-pan), [excavator](https://nearbycoder.github.io/silt-and-steel/#learn-excavator) and [loader](https://nearbycoder.github.io/silt-and-steel/#learn-loader) photo guides show each stroke. Select a picture, use the arrow keys or swipe the large photograph to advance.

| Action | Keyboard or mouse | Touch |
| --- | --- | --- |
| Start, time a load or interact | Space or E | Gold button |
| Stop production | X | Lower pause |
| Pause the shift | Esc | Top pause |
| Walk or steer | WASD or arrow keys | Left stick |
| Mount or dismount, cycle lights | V, L | Drive or Dismount, light switch |
| Change view and zoom | Tab, scroll | Camera button, pinch |
| Look around | Drag the view | Drag the scenery |
| Manual pan | G, alternate A and D, then W | Wash by hand, drag across the bowl and forward |
| Enable direct hydraulics | G at a machine | Direct control |
| Lift and swing | W/S and A/D | Left stick |
| Reach and curl | I/K and J/L | Right stick |
| Change feed, service | F, R | Feed, machine panel |
| Wash plant | P | Shift log → Wash plant |
| Supply, crew, map | B, C, M | Bottom toolbar |
| Shift log, field manual | J outside direct control, H | Week or Log, help |

### Your first bucket

Start the rig. Press **G** or tap **Direct control**. The left stick handles lift and swing. The right stick handles reach and curl. You can press **Space** or tap the gold button to guide one stroke and take over again for the next one.

1. **Curl.** Hold **J** briefly at the pile. A load weight appears.
2. **Lift.** Hold **W**. On an excavator, hold **I** at the same time to reach out. The loader’s reach is fixed.
3. **Swing.** Use **A** to swing left. Correct with **D**. Keep the bucket curled. Center the dot on the hopper and line up the height bar. Both turn green when the bin guide reads **Aligned**.
4. **Tip.** Hold **L** and let the gravel fall. The percentage in the bin counts the load that made it across. The first loads on a new bench may move barren cover without washing any pay gravel.
5. **Return.** Tap **Return to cut** for a guided reset. To return by hand, swing right with **D**, curl back to level with **J**, then lower with **S**. Use **K** to bring in the excavator stick.

## Running the cut

1. **Find the channel.** Route to orange stakes from the map. Compare the three grades in the core log. The next cut needs new samples. Roads cross the river at bridges. The map also tracks supply caches and photographs.
2. **Move the cover.** At deeper sites strip the barren layer before feeding pay gravel. In the cab, watch the bucket dot and height indicator. Lift, swing above the hopper and uncurl. Material that lands outside the bin reduces the delivered load.
3. **Match the plant.** An oversized excavator can outrun the wash plant. Check the capacity dial and the stockpile. Use the valve to balance water and gravel, then compare recovery and throughput. Weather changes the supply. Drain stored gravel before moving to another claim.
4. **Staff the shift.** Each hire receives 1.6% of weekly sales. Match the star on a crew card to its work assignment for a 30% bonus to that worker’s contribution. The crew can keep working at reduced capacity while you travel.
5. **File the receipt.** Complete the seven days, weigh the concentrate and collect the net proceeds. Four certified cuts open the next permit. Unfinished work carries forward. The 64th certificate unlocks the ending. You can still explore, finish the album or continue production.

## Keep your career

Save and exit to the title screen, then open **Career files**. The three slots are local to this app or browser profile. Closing the game stops production. Back up before clearing storage, changing devices or uninstalling.

- In the browser select **Download file**. Restore a `.silt` backup with **Load backup** in an empty slot.
- In the native game choose **Copy save code** and keep the entire string in a plain text file. To restore, copy it and select **Paste save code** in an empty slot.
- The file and the code contain the same text. To move to a browser, save the exact code as a UTF-8 text file with the `.silt` extension. To move to the app, open the file as text and copy the complete code. Review the career before confirming the import.

When changing machines, keep the original save until you’ve opened and checked the new one.
