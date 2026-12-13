# Oopsie Clocksie

You broke an alarm clock. Unfortunately, it had a dad.

A retro 2D platforming adventure by **Medissl**: five pixel-art chapters and a very personal divine grudge.

## Play

- [Play in your browser or download for Windows](https://medissl.itch.io/oopsie-clocksie)
- [Cinematic gameplay trailer](Publishing/Media/oopsie-clocksie-trailer.mp4)
- [Watch the official trailer on YouTube](https://youtu.be/c6wkKnMKOSI)

Free to play. Desktop keyboard recommended for the browser edition.

## Controls

| Action | Input |
| --- | --- |
| Move | A/D or left/right |
| Jump | Space, W or up; release early for a short hop |
| Climb | W/S or up/down at ladders |
| Self-destruct and retry | Hold R for one second |
| Pause | Escape |

Progress and records are saved locally.

## Open the Unity project

Unity **6000.3.21f1**. Open `Assets/Scenes/OopsieClocksie.unity`. Packages resolve from `Packages/manifest.json`. Native chapters 2–5 live alongside the opening scene. Original pixel rendering, menus, cutscenes, audio and gameplay code are under `Assets/Oopsie`.

## Release builds

The editor menu `Oopsie Clocksie > Release` configures and builds non-development Windows 64-bit and WebGL players. Install Web Build Support for this Unity version before building the browser target. The web template includes a local MP4 trailer player and a click-to-start loading screen.

Build outputs are under `Builds/Release`; distribution ZIPs are under `Publishing/Release`. Generated captures and local media tooling are excluded from Git. The Unity Recorder dependency is editor-only.

## Notes

<details><summary>Developer notes (contains spoilers)</summary>

[Current gameplay design](Documentation/TRAP-REWORK-2026-12-13.md) · [Verification evidence](Verification/CURRENT.md) · [Release plan](Publishing/RELEASE-PLAN.md)

</details>

Copyright © 2026 Medissl. No open-source license is granted by this repository. Development used AI assistance for code and procedural art/audio tooling.
