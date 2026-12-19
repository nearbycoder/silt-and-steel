[![Silt and Steel. An excavator tips a bucket of gravel into a wash plant in Gannet Basin.](docs/media/cover.jpg)](https://nearbycoder.github.io/silt-and-steel/play/)

# Silt & Steel

[Play in your browser](https://nearbycoder.github.io/silt-and-steel/play/) · [Watch the one-minute trailer](https://nearbycoder.github.io/silt-and-steel/#trailer) · [Get the game](https://github.com/nearbycoder/silt-and-steel/releases/tag/v0.9.0) · [Browse the equipment](https://nearbycoder.github.io/silt-and-steel/#equipment)

Kneel in the creek at Alder Bend with an empty sample jar and a hand pan. Your first weigh-in is seven shifts away. Will you use the proceeds for a better sluice, a crew member or a four-wheeler to scout the next bend?

Silt & Steel is a single-player placer mining game. Each week you work a cut, fill the jar and weigh your gold. The weigh-in pays the crew, covers expenses and certifies one completed cut. If you miss the target, your progress carries over. Restore all 64 cuts across 16 claims to finish the story. You can stay in the basin afterward.

## Your first week

1. Select a career file, then choose **Start panning** or press **Space**. Press again when the marker crosses the green band. For a hands-on wash, select **Wash by hand**, rock the pan and tip it until the light gravel clears.
2. Check **Shift log** for your target, forecast and contract. The opening shifts last 19 seconds each. The clock pauses in menus. The jar stays sealed through day seven.
3. Weigh in and bank the proceeds. The Trail 250 costs $79. The gravel shovel and stream sluice let you move and wash more pay dirt at camp.
4. Use **Map** to route to survey flags. Compare the samples in the core log. Each claim has four cuts. Buy the next permit at the supply depot when it opens.

**H** opens the field manual. On a phone, play in landscape. Follow the photo guides for the [hand pan](https://nearbycoder.github.io/silt-and-steel/#learn-pan), [excavator](https://nearbycoder.github.io/silt-and-steel/#learn-excavator) and [wheel loader](https://nearbycoder.github.io/silt-and-steel/#learn-loader). See [controls and installation](Notes/Playing.md) for the wash plant, platform setup and transferring a save.

| At the creek | On the controls |
| --- | --- |
| ![Sorting the last flakes by hand](docs/media/grade.webp) | ![Bucket and hopper seen from the operator’s seat](docs/media/swing.webp) |
| ![Worker portraits on the crew board](docs/media/staff.webp) | ![The district survey map and claim ledger](docs/media/map.webp) |

## Up the Gannet

- **Work the river.** Explore a 4.2 by 4.96 km district with 12 bridges, 48 sampling flags, 24 supply caches and 16 historical photographs to find.
- **Grow the operation.** Hire 12 specialists. Choose from 17 digging tiers, 17 recovery tiers and six ways to get around, including your starting gear and walking. Buy 181 levels of workshop improvements.
- **Operate the bucket.** Lift, reach, swing and curl with two sticks. A moving bucket, physical rocks and a finer granular stream determine how much of a load reaches the hopper. Spillage costs production. Switch to assisted cycles when you want to focus on the crew.
- **Run the plant.** Strip cover, stockpile gravel, tune the feed and water, and watch for tailings loss. The crew can keep working while you survey.
- **Keep a record.** Review past weigh-ins, find old sites and build a field album. The minimum campaign takes 12 hours, 31 minutes and 55 seconds of active shifts. [Two real-time automated runs](Notes/Checks.md#real-time-trials) finished in that time. Menus pause the clock and missed targets add weeks.

## Make a build

Open [Game](Game) in Unity **7000.0.0b2**, load [Gannet.unity](Game/Assets/Scenes/Gannet.unity) and press Play. All runtime assets are included. To make a standalone player from the repository root, install the matching Unity platform module and run `node Tools/build.mjs mac`, substituting `windows`, `linux`, `android`, `ios`, `simulator` or `web` as needed.

- [Build and test guide](Notes/Building.md) covers Unity, Xcode, browser audio, release checks and running the campaign tests.
- [Art and film workshop](Notes/Workshop.md) follows the models from Blender 5.3.1 through Anomaly Baku, Unity and the trailer mix.
- [Design and field references](Notes/Fieldwork.md) explain the placer operation, equipment dimensions and gameplay simplifications.
- [Verification record](Notes/Checks.md) lists which targets ran, the test conditions and what still needs hardware coverage.

## Project map

| Directory | Contents |
| --- | --- |
| [Simulation](Game/Assets/Scripts/Simulation) | Production, contracts, grade, crew, upgrades, payouts and save validation |
| [World](Game/Assets/Scripts/World) | Hydraulics, gravel, traffic, sites, vegetation, water and terrain |
| [Interface](Game/Assets/Scripts/Interface) | Work orders, operating instruments, map, inspection bay and record books |
| [Art](Art) | Editable Blender scenes, Baku scripts, print artwork, original music and field sounds |
| [Tools](Tools) | Player builds, balance tests, mesh checks, web conversion and packaging |
| [docs](docs) | The static GitHub Pages site, trailer and playable Unity web build |

## Credits

Gannet Basin, its workforce and the equipment marques are fictional. This independent game has no affiliation with a television production or machinery manufacturer. It uses [Poly Haven surfaces](Art/Blender/surfaces.md), [neutral anatomy from Blender Studio](Art/Blender/Anatomy/README.md), and Anton and IBM Plex typefaces. Read the [third-party notices](Game/Assets/StreamingAssets/Notices.txt) for attribution and license texts.
