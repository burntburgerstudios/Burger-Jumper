# Burger Jumper

[![Latest release](https://img.shields.io/github/v/release/burntburgerstudios/Burger-Jumper?label=release)](https://github.com/burntburgerstudios/Burger-Jumper/releases/latest)
[![Downloads](https://img.shields.io/github/downloads/burntburgerstudios/Burger-Jumper/total)](https://github.com/burntburgerstudios/Burger-Jumper/releases)
[![Play on itch.io](https://img.shields.io/badge/play-itch.io-FA5C5C?logo=itchdotio&logoColor=white)](https://burntburgerstudios.itch.io/burger-jumper)
[![Platforms](https://img.shields.io/badge/platforms-Web%20%7C%20Windows%20%7C%20macOS-blue)](https://github.com/burntburgerstudios/Burger-Jumper/releases/latest)
[![Unity](https://img.shields.io/badge/Unity-7000.0.0%20Alpha-black?logo=unity)](https://unity.com/releases/editor/archive)
[![License: MIT](https://img.shields.io/github/license/burntburgerstudios/Burger-Jumper)](LICENSE)
[![Last commit](https://img.shields.io/github/last-commit/burntburgerstudios/Burger-Jumper)](https://github.com/burntburgerstudios/Burger-Jumper/commits/main)

A simple, fast 2D platformer made with Unity. You play as a burger, jump across platforms, and reach the crate at the end of each level without falling.

Free to play in your browser, with Windows and macOS builds available, and open source under the MIT license.

[Play in browser](https://burntburgerstudios.itch.io/burger-jumper) · [Download latest release](https://github.com/burntburgerstudios/Burger-Jumper/releases/latest) · [Website](https://burntburgerstudios.com/) · [Source](https://github.com/burntburgerstudios/Burger-Jumper)

## Controls

| Action | Input |
| --- | --- |
| Move | `A` / `D` or `←` / `→` |
| Jump | `Space` (hold for a higher jump) |
| Back to menu | `Esc` |
| Choose a level | Level dropdown on the main menu |

Falling below the level respawns you at the start. Reach the crate to move on to the next level.

## Play

The release badge above always shows the current version.

- **Browser:** [burntburgerstudios.itch.io/burger-jumper](https://burntburgerstudios.itch.io/burger-jumper)
- **Windows:** download the `Windows` archive from the [latest release](https://github.com/burntburgerstudios/Burger-Jumper/releases/latest), extract it, and run the game.
- **macOS:** download the `macOS` archive from the [latest release](https://github.com/burntburgerstudios/Burger-Jumper/releases/latest), extract it, and open the app.
- **Web build:** download the `Web` zip from the [latest release](https://github.com/burntburgerstudios/Burger-Jumper/releases/latest) and serve the extracted folder over HTTP. Opening `index.html` directly from disk will not work because the build loads Brotli-compressed assets.

## Run the project locally

### Requirements

- Unity **7000.0.0 Alpha** (Unity 7.0 Alpha). Install this exact version through Unity Hub.
- Git.
- Optional: the WebGL Build Support module if you want to build for the browser.

### Setup

1. Clone the repository:

   ```bash
   git clone https://github.com/burntburgerstudios/Burger-Jumper.git
   cd Burger-Jumper
   ```

2. In Unity Hub, choose **Add → Add project from disk** and select this folder.
3. Open the project with **7000.0.0 Alpha**. Package dependencies are resolved automatically from `Packages/manifest.json`.
4. Import the Free 2D Mega Pack (see the note below).
5. Open `Assets/MainMenu.unity` from the Project window and press **Play**.

The first import takes a few minutes. `Library/`, `Temp/`, and build output folders are generated locally and ignored by Git.

> Opening the project with a newer Unity version upgrades `ProjectSettings` and rewrites scenes. If you need to do that, use a throwaway branch and leave the upgrade out of pull requests.

> **Note on the Free 2D Mega Pack:** The [Free 2D Mega Pack](https://assetstore.unity.com/packages/2d/free-2d-mega-pack-177430) by Brackeys is not included in this repository. It is licensed under the standard Unity Asset Store EULA, which does not allow redistributing the asset files, including in a public repository. The pack is still used by the game, and the official builds (itch.io, Windows, macOS and web releases) include it, which the license permits. If you clone this repository, scenes and prefabs that use the pack will show missing sprites until you download the pack from the Asset Store and import it through the Package Manager (**My Assets**). The sprites should then relink on their own.

## Build

1. Install **WebGL Build Support** (or the Windows or macOS platform module) through Unity Hub.
2. Open **File → Build Profiles**.
3. Select the existing **New Web Profile** in `Assets/Settings/Build Profiles`, or create a Windows or macOS profile.
4. Build.

`MainMenu` and all `Level` scenes are already enabled in Build Settings.

## Project structure

| Path | Contents |
| --- | --- |
| `Assets/Scripts/` | Player movement, moving platforms, level goals, and menus |
| `Assets/MainMenu.unity` | Main menu and level select |
| `Assets/Level*.unity` | Playable levels |
| `Assets/Art/` | Burger sprite and `.aseprite` source |
| `Assets/Brackeys/` | Free 2D Mega Pack assets (not tracked in Git; created when you import the pack) |
| `Assets/Settings/` | URP settings and build profiles |
| `Packages/manifest.json` | Unity package dependencies |
| `ProjectSettings/` | Project and build configuration |

## Credits

Full credits for helpers, contributors and partners are at [burntburgerstudios.com/credits](https://burntburgerstudios.com/credits).

- [Free 2D Mega Pack](https://assetstore.unity.com/packages/2d/free-2d-mega-pack-177430) by Brackeys

## License

[MIT](LICENSE) © 2026 Burnt Burger Studios
