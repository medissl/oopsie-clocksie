# Oopsie Clocksie — accepted direction

## Workflow and current scope

Work in the Unity project. Do not create player builds unless requested. Preserve the accepted menu/intro/art and chapter-one native scene. Rebuild only 2–5 for the absurd campaign. No repeated full-course replay loops; validate specific interactions and rendered story beats.

The current encounter revision is Documentation/TRAP-REWORK-2026-12-13.md, applied over Documentation/ABSURD-CAMPAIGN.md. It supersedes CAMPAIGN-REWORK.md and older three/five-course notes. Existing score/unlock records are preserved.

## Identity and pacing

A retro pixel rage platformer where a petty time god deliberately messes with familiar habits. Chapter one is an honest, very easy scam that resembles an ordinary platformer. Later courses mix concealed danger, false danger, fake bugs, bait rewards, long pointless effort and occasional genuinely helpful geometry. Pattern knowledge and different inputs enable progress. No random attack rolls, input swapping, countdown/chase timer, cooldown bar, checkpoint counter, stage-name HUD or bottom navigation legend.

User correction: time-wasting traps must last long enough for the player to become invested. The bonus basement is a 120-unit branch with eight easy two-spike jumps before its fake return device. The useless upper walkway is 81 units each way, reached by a real ladder after four rejected jumps. Its far wall prevents getting down there. The optional commuter takes almost thirteen seconds out and back. The teasing cache can reject eight jump attempts.

User correction: this is not a reading simulator. Exactly TWO world text boards exist across chapters 2–5: the basement endpoint and upper-walk endpoint, each as a final punchline. No routine invitations, mocking panels, trap instructions or narrated explanations around the courses. Use motion, visual cues, sound, fake art and interaction instead. Story cutscene dialogue is separate from these gameplay-board limits.

## Course rules

Chapters 2–5 have 42 authored encounters including the basement punchline, false chapter machines and sealed cheat vault, built from scratch. No former ScriptedEncounter, DeceptiveTrap or TimeParadox objects remain in those native scenes. Chapter five uses six new appointment attack waves rather than the former ten-wave arrangement.

Overhead ambushes start inactive at y22, outside the camera. Underground ambushes start inactive below paving. Visible ordinary scenery can disguise a change; intentional cardboard teeth or a painted wall can betray collision expectations. Do not expose surprise rigs before activation. The god's visible throws originate at his hand, then follow fixed trajectories without homing.

The first time-spike lesson lets the jump visibly take off, then steals lift/carry. Trying to cross while time is stolen dies; a little jump from safety spends it, then an ordinary jump clears the same spike patch. Directional input remains available. No sky timing dials. A real nearby jump, block bump, landing, spatial crossing or retreat triggers a fixed one-shot response. Four refusals follow the relocated obstacle rather than accepting repeated distant jumps.

Every death resets the whole current chapter: geometry, hidden hazards, gag counts, ladder, text visibility, enemies, blocks, coins, local motion effects and god waves. No checkpoints. Optional dead ends have reachable spikes and hold-R self-destruction, plus a real return path where promised. The basement camera follows the deep room and soul; physics stays suspended during death and revives atomically at chapter start.

## Five chapters and progression

1. FIRST, finish112: unchanged native course. Honest rewards, slow enemies, small visible gaps, generous jumps; no concealed kills or time tricks.
2. CRUEL, finish144: familiar habits betrayed, including the long bonus basement, painted wall, shrinking cardboard danger, reward deliveries, retreating cache, fleeing enemy and false checkpoint.
3. STOLEN, finish176: delayed slow takeoff, invisible-but-solid bridge, sealed secret vault, visible toothed invoice, floor refund, rush overshoot, reversed impact, wide rewinding gap and local vertical freeze.
4. MALICE, finish208: four rejections and long useless upper route, retreat punishment, angry gift, ceiling terms on a lift, sealed vertical sightseeing lift, real danger after fake danger, false failure overlay and false finish ribbon.
5. THRONE, finish240: visual gags mixed with a following god and six fixed attack waves. Reaching the honest throne begins the full outro.

The first four real machines save chapter records, unlock and load the next scene. Later native scenes can be opened directly for iteration. Normal entry is the main menu in chapter one.

## Deaths, coins and records

The HUD death count is cumulative for the campaign, persists across scene changes and Continue sessions, and is quoted by the god in the outro. Start begins a new campaign count. A separate chapter-death count controls the clear bonus, so earlier deaths do not penalize the next chapter's scoring. Retry resets neither death count.

Coins give 100 points; clear bonus is max(100, 1000 - 100 × chapter deaths). Unfinished-attempt points/coins reset on death. Each chapter keeps its highest cleared score and most cleared coins; totals sum the five records. Better replays replace records rather than farming duplicate clears. Existing records are retained. No unfinished-attempt save on app exit.

## Presentation

Original 640×360 point-filtered pixel art; indigo ink, ivory, patinated teal/mint, plum stone, aged brass and coral danger. Keep consistent clock casing proportions and purposeful size roles. Scenery footprints must be supported. Ducks are decoration unless deliberately used in a gag. Player retains six ground poses plus rise/apex/fall, braking and landing; buffered/coyote jump, short-hop and smooth turning.

Enemy stomps use bounce, particles and sound only. Death retains failure sting, fragments/red particles, soul flight to chapter start and halo revival. No enemy-kill full-screen impact flash. Fake failure is a deliberate one-off gag, does not stop movement, and does not increment deaths.

## Menu, intro and outro

Keep the accepted menu → blink/fade → full-screen intro → gameplay flow. Wordmark remains mixed-case Oopsie Clocksie with first capital O suggesting an alarm. Menu has Start, Continue, Options, Exit. Options only BGM/SFX sliders and Back. Continue retains locked/unlocked chapter selection. The accepted ceiling/bed/alarm/window/god intro is preserved.

The ending is approved; the preview menu entry and bypass are removed. Touching the actual final throne suspends the actor, fades the world out over .65 seconds, then fades in the full-screen story. Intro/outro share caption typography and speech sounds run only while letters appear.

Outro: god flies down and sits → relaxed welcome → player's thousand-yard stare → alarm son is in Hell under Death → offer to retrieve him → player's incredulous objection → smug admission and actual death-count taunt → player lunges → freeze/impact → dismissive throw → floor opens → exactly seven seconds of down-shaft POV through dirt, rock, basalt and growing red destination → thud/black → eyes open to a red God of Death → sweaty traumatized player → comic TO BE CONTINUED banner.

Dialogue is original, short and typed in phrases, with synchronized character chirps and sound cues. Use anticipation, pose changes, cuts, held reactions and impact frames; avoid repeated shock/air loops. Enter reveals/advances dialogue; Escape returns to menu. Final card offers R replay/Enter menu and clickable controls. The outro is its own full-screen presentation state; gameplay physics remains suspended.

Holding R for one second charges and self-destructs, using the ordinary fragments/failure/soul/halo sequence and counting one death. Release early to cancel. It must be released before another charge after respawn. This is the explicit escape from intentional secret dead ends. The quiet HUD has score, progress and total deaths; no second coin tally.
