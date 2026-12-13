# Current verification — 13 December 2026

No player build. Changes are in native Unity scenes 2–5 and shared runtime scripts. Chapter-one scene SHA256 remains A4870DC2D59DB6D9A7FE7CB2763964DF0AD1469C5BF4A5E5D8671C4F0763C037. The approved ending/menu bypass is removed.

## Current evidence

- Current/chapter-2-route-result.txt: continuous actual keyboard-input route from start to real next-chapter exit, including the fake-machine setback, sliding teeth and enemy crossing. No hazards disabled or test teleports after the start.
- Current/chapter-3-route-result.txt: continuous route through slow-jump bait, rush overshoot, reverse impact, wide rewound landing, stop-time bait and fake-machine setback. Updated script also crosses the entry-triggered replacement floor.
- Current/chapter-4-route-result.txt: continuous route through four local refusals, moving teeth, short-hop ceiling, lift/shaft crossing, real collapsing-floor gap, false finish and genuine exit.
- Current/chapter-5-route-result.txt: continuous start-to-throne route through all six active waves, four retreat gates, sixteen authored projectiles, floor replacements, local slowdown, low ceiling and fake final machine; approved ending starts. Current/chapter-5-remaining-route-result.txt additionally records the second-wave-to-ending route while refining the learned timing.
- Current/hold-r-and-refund-result.txt: entry-triggered lower replacement shelf has a reachable exit; jumping into the secret machine enters the sealed vault; short R hold cancels; full hold increments deaths once, suspends physics, runs soul return and revives at level start; keeping R held does not repeatedly kill; attempt state resets.
- Current/proximity-movement-result.txt and earlier runtime progress: distant jumps do not trigger local traps, slow jump actually takes off, blind forward slow jump dies, bait then normal crossing succeeds, rewound platform reaches far bank, stop-time counter works, four refusals follow relocated teeth, short tap clears lowered ceiling, scenic lift stays vertical in a sealed shaft.
- Current/proximity-runtime-result.txt: shared intro caption style, voice AudioSource silent after text finishes, menu choice count four, real throne touch fades the visible world actor before entering ending.
- Current/absurd-native-result.txt: 42 encounters (11/10/11/10), zero old course/checkpoint components, six boss waves only in five, concealed top/bottom surprises, exactly two terminal punchline boards.

Rendered and inspected actual game output: intro-unified-caption.png, outro-revised-line.png, invoice-visible-teeth.png, sealed-scenic-lift.png, fake-cheat-vault.png, plus production captures of four local refusals and short-hop ceiling. The approved full ending storyboard and seven-second falling sequence remain covered by the preceding outro-integration evidence; that earlier preview workflow is historical.

## Test corrections and limits

The first invoice check jumped beside its block rather than beneath it; corrected the starting coordinate. The visible-tooth inventory initially counted an inactive damage mask; corrected the assertion to the five visible teeth. A voice assertion initially sampled the next phrase because screenshot rendering advanced the timeline; changed it to wait for the actual completed-text pause. Boss wave two killed incorrectly timed solver jumps; the successful route waits for the high shot, then jumps over the low shot. These failed attempts are not represented as passes.

These checks prove specific intended routes and reset/transition behavior. They do not prove every possible input sequence is bug free or establish a human difficulty/enjoyment rating. Chapter one was preserved rather than replayed. The remaining milestone is the user's playtest of humor and difficulty, then targeted tuning from concrete failures; no further full replay loops are planned.

Source review uses Current/*.cs.diff against Backups/before-proximity-and-campaign-polish.zip because the directory is not a Git repository. No new dependencies. Scripts and native authoring compiled without errors. Tests restore touched player records and keyboard/input settings in finally. Final editor/console status is recorded separately after Play is stopped.

Final state: Play stopped, Assets/Scenes/OopsieClocksie.unity active and clean, automatic ticking restored off. Live console groundTruth: zero errors/warnings, compilationFailed=false. See Current/final-editor-state.txt. Player records and input settings restored.
