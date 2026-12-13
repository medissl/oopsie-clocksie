# First playable verification — 3 December 2026

## Result

`Assets/Scenes/OopsieClocksie.unity` contains one complete level with three challenge sections, two checkpoints, story opening, time curse, death/retry and throne victory. The Windows development build is at `Builds/Windows/OopsieClocksie.exe`.

The final scene passed all 17 live integration checks in `smoke.cs`; see `smoke-result.txt`. These exercise queued Input System keyboard events, real physics collisions and triggers, slow/haste/freeze, curse expiry, checkpoint recovery, pause, victory and scene restart. The test runner did not discover the attempted PlayMode assembly; that duplicate test scaffolding was removed. The repeatable live integration script is the verified test path.

The final Windows BuildReport returned **Succeeded**, **0 errors**, **0 warnings**, **167,717,914 total bytes**. The executable exists at **667,136 bytes**. See `build-result.json`. The player launched successfully, rendered its title and story screens, and accepted the start button through a native mouse click. Computer-use synthetic key presses did not reach the standalone Input System polling; physical keyboard/gamepad playtesting remains a user check. Queued keyboard movement and jumping were verified in the live Unity simulation.

The final editor console ground truth showed **0 errors, 0 warnings**, with compilation successful. Two initial tilemap editor errors, an invalid tooling command, a corrected duplicate test reference and one corrected smoke assertion occurred during development; none remain as current console errors. No console-clearing command was used.

## Visual review

Reviewed real title, gameplay, checkpoint and character close-up captures. Unity initially auto-sliced disconnected character pixels, cropping the protagonist to its head. Explicit Single/FullRect imports fixed this for every sprite. The final smoke pass ran after regenerating those sprites. The title button was moved clear of the character, and the bitmap atlas now explicitly preserves its non-power-of-two dimensions.

Palette discipline: 4/5 — cream, teal, ink, mint, red and gold consistently connect world, HUD and menus.

Style uniformity: 4/5 — original sprites share 16 pixels per unit and point filtering; bitmap UI follows the same treatment.

Outline discipline: 4/5 — gameplay silhouettes use dark outlines, with softer scenery behind them.

Silhouette: 3/5 — the full pajama-clad protagonist reads distinctly from clock enemies; further animation can add personality.

UI intentionality: 4/5 — custom bitmap typography, time-pattern cues, aligned counters and game-specific menus.

Feedback visibility: 3/5 — checkpoint message, bursts, warnings, sound and rapid death/retry answer player actions.

The Unity craft skill's 3D lighting/shading floors do not apply to this flat 2D sprite game. Original sprite art and outline discipline provide the 2D equivalent. This is a starter level, not a completed campaign or a difficulty-balanced release.

## Project changes and recovery

Added original PNG art and its editable C# pixel source, focused gameplay components, a scene builder, the native level scene, an editor build menu, documentation and integration verification. Added Unity Pipeline 1.0.1 for local editor control. Updated build settings to the new scene, added Ground on layer 6, and set product/window/background settings for the desktop game. No asset-store content or external art was imported.

The original SampleScene remains. The initial Assets, Packages and ProjectSettings are archived in `Backups/before-first-playable.zip`. Editor Play mode is stopped after verification; temporary close-up camera changes were not saved. Temporary editor auto-ticking and background settings were restored.

## References consulted

EngineeringSuite router and incremental-implementation; Ponytail entry and ponytail; code-review-and-quality. Unity using-unity, craft-game-floors, create-2d-physics, unity-cli and unity-pipeline; craft references art-direction, camera-rigs, playable-loop, game-feel, game-audio, game-shell and visual-scorecard; CLI references build-run-test, integration-advanced and playmode-verification-loop. Global frontend and design guides and the provided game screenshots supplied the implementation and visual direction.

Version-matched official API checks: [Unity 6.3 Rigidbody2D.linearVelocity](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/rigidbody2d/linearvelocity) and [BuildReport.GetLatestReport](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityeditor/build/reporting/buildreport/getlatestreport).

## Next milestone

Human playtest the whole route with a physical keyboard, tune jump distances and time warnings, then build a second level combining the learned tricks. Controller mappings exist but have not been verified on physical hardware. Checkpoints are per run; campaign persistence and input rebinding are deferred.
# Historical verification snapshot

This report describes the earlier 2026-12-03 playable and build. Its timer, time zones, visuals, tests and player build have been superseded. Use [CURRENT.md](CURRENT.md) for the current native Unity project. No new player build was requested or created for the current changes.

