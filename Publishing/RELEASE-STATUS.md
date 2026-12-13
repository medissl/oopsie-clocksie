# Oopsie Clocksie 1.0.0 — release status

Published 2026-12-13 at https://medissl.itch.io/oopsie-clocksie.

- Free browser game plus Windows x64 download. No payment setup is required.
- Public YouTube trailer: https://youtu.be/c6wkKnMKOSI. Featured on itch.io and linked from the description.
- Native itch theme: dark violet, brass headings, pixel header font, original logo/god banner, subtle clock-pattern background, screenshot sidebar. Custom CSS access is unavailable on this account; optional stylesheet is retained as source.
- Source, 33-second H.264/AAC trailer and generated thumbnail are in the GitHub repository. Marketing excludes puzzle solutions and the ending.

## Verification

- Windows non-development build: succeeded, zero errors/warnings; ZIP integrity passed. Standalone process was launched and subsequently closed. Full route verification remains documented in the gameplay notes; it was not repeated for release.
- WebGL non-development build: succeeded, zero errors, one Unity toolchain warning about older Firefox WebGPU support. Export has a root index.html and gzip decompression fallback. ZIP integrity passed.
- Uploaded WebGL starts from itch.io, completes the intro and renders gameplay. Menu/options, intro and gameplay were visually checked in the live embed and fullscreen.
- Fixed browser DPI mismatch by decoupling CSS size from the 1280x720 render buffer at devicePixelRatio 1. The 640x360 pixel surface now renders at exactly 2x internally and fills the 960x540 embed. No WebAssembly rebuild was needed for this wrapper-only fix.
- Local trailer playback verified at 1280x720, duration 32.72 seconds, correctly fitted inside the embed with no playback error. Public YouTube embed resolved to the expected video title and thumbnail.
- itch.io shows Published. Windows upload is marked Windows and downloadable; only WebGL is selected for browser playback.
- Unity left stopped with automatic ticking disabled. No standalone test player remains running.

Archive checksums and sizes: [release-manifest.json](release-manifest.json).

Desktop keyboard is required; touch controls are not implemented. The in-app browser logged an unsupported orientation-lock request from itch.io during fullscreen; fullscreen and game rendering still worked. Unused Unity debug shaders also emitted GPU support diagnostics without preventing the verified game views.
