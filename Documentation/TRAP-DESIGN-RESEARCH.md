# Deceptive traps for Oopsie Clocksie

Research date: 2026-12-04. Scope: primary-source research and an original course proposal; no game code, assets, builds, or runtime changes.

## Decision

Replace the three prescribed time-field lessons with a continuous platforming course whose scenery betrays ordinary platformer expectations. Keep the player's movement reliable. Make the environment dishonest, then let the player exploit what they learned. Use local, fixed triggers and visible aftermath; give each encounter at least two workable responses.

The course below is an original design inference, not a reconstruction of any reference game's levels. Persistent trap changes are the user's requirement; the consulted sources do not establish that these reference games preserve all trap states across deaths.

## Primary-source findings

### Syobon Action / Cat Mario: scenery can lie about its role

The port's README credits original creator Chiku and port developer Mathew Velasquez and identifies Cat Mario as another name for Syobon Action. [OpenSyobonAction README](https://github.com/akemin-dayo/OpenSyobonAction)

Actual source evidence, kept separate from interpretation:

- `atype == 82` draws using block graphics, although it belongs to the actor collection; `atype == 85` draws a false goal pole. [main.cpp, lines 309–389](https://github.com/akemin-dayo/OpenSyobonAction/blob/master/main.cpp#L309)
- Player overlap with `stype == 100/101` spawns an actor and moves the trigger far away, preventing another activation in that loaded state. `stype == 102` contains staged changes to trigger position/type. [main.cpp, lines 2517–2582](https://github.com/akemin-dayo/OpenSyobonAction/blob/master/main.cpp#L2517)
- Landing can latch a platform's falling state; a separate platform type emits fragments and removes itself. [main.cpp, lines 2772–2841](https://github.com/akemin-dayo/OpenSyobonAction/blob/master/main.cpp#L2772)

Design inference: the useful unit is a recognizable object with a violated promise, followed by an exploitable state. Increasing enemy speed alone does not provide that structure.

Provenance limitation: the requested `rofl0r/openSyobonAction` repository and raw source URLs were inaccessible during this research. The code inspected was the readable akemin-dayo port above; do not attribute those inspected lines to rofl0r. No source code or assets were copied into the game.

### Level Devil: a clear destination supports hostile surprises

Unept explicitly identifies Level Devil as their game. The developer-owned Steam listing presents it as a 2D platformer and uses deliberately reassuring descriptions of spikes and difficulty. [Unept's developer post](https://www.unept.com/2025/03/i-made-level-devil.html), [Unept's Steam listing](https://store.steampowered.com/app/3242750/Level_Devil/)

The developer's official distribution page describes a simple exit-door objective, collapsing floors, closing ceilings, and moving spikes. It also documents control reversals. [Official Level Devil game page](https://poki.com/en/g/level-devil)

Design inference: keep the easy-to-read objective and environmental reversals. Control reversal is a documented reference technique, but it conflicts with this user's request for freedom and should not be imported. The player should choose when to jump, wait, bait, retreat, or change route.

### TrapAdventure 2: repeated failure is an explicit premise

The developer's App Store listing identifies Hiroyoshi Oshiba and describes intentional unfairness and repeated failure. Its Japanese listing frames advancement as something the player must figure out. [English developer listing](https://apps.apple.com/us/app/trapadventure-2/id1110037150), [Japanese developer listing](https://apps.apple.com/jp/app/trapadventure-2/id1110037150)

Design inference: a death can be the reveal, but the next attempt must let the player apply the information. The listing alone does not prove exact trap timings, hidden-block locations, or restart behavior; those are not asserted here.

### Trees Hate You: surprise works as a character's intention

Tykenn's Steam description explicitly frames the game around traps, gags, and using player expectations against them. The developer's own demo page starts with an apparently ordinary hike home and lists keyboard and left-stick movement. [Tykenn's Steam listing](https://store.steampowered.com/app/4171850/Trees_Hate_You/), [Tykenn's official demo](https://tykenn.itch.io/trees-hate-you)

Design inference: scenery should appear to make a petty decision against the player. In Oopsie Clocksie, the angry clock god's garden can act offended: a branch swats, a minute hand refuses a landing, a ceremonial doorway dodges its guest. This gives surprises a coherent personality without copying Tykenn's scenes.

## Course rules inferred for this project

1. Stable inputs and jump physics throughout the course. Time powers animate platforms, shutters, and clock hands; they do not disable or reverse movement.
2. Fixed first trigger, fixed trajectory, fixed endpoint. A trap may look surprising on first contact, but the same approach produces the same event. No rerolling after a death, adaptive targeting, or death-count escalation.
3. Telegraph the mechanism during the reveal: a hinge, seam, track, shadow, or visible wind-up. Avoid identical red warning bars before every trap; that turns the course back into a tutorial.
4. After revelation, leave the mechanism visible and spatially understandable. A trapped floor remains open; a branch remains extended; a pendulum remains in its revealed rhythm. The next attempt is a changed, known challenge.
5. Keep a refuge on both sides of a hazardous motion where practical. Surprise may punish commitment, but it must not require frame-perfect reactions for the only surviving route.
6. Checkpoints are honest and protected. Never disguise a lethal fake checkpoint as the actual checkpoint art. Put them after complete encounter groups, beyond all trap bounds.
7. Preserve activated state across ordinary deaths and checkpoint retry. Explicit full-run restart may reset the course. Reset only a transient motion that cannot be restored safely; preserve its revealed/activated identity.
8. Camera framing must show a trap's source and outcome. A lethal object appearing from outside the camera is weak information; a visible object misbehaving is a stronger joke.

## Nine original trap motifs

All dimensions and timings below need tuning against actual player jump range. Every permanent gap must be shorter than a reliable standing jump or have a permanent alternate route. Response alternatives are acceptance criteria, not instructions shown to the player.

| ID / trap | Bait and reveal | Two or more responses | Persistent aftermath, recovery, and first-death readability |
| --- | --- | --- | --- |
| M1. The late floor | A normal garden slab follows several honest slabs. Crossing its fixed seam slides one slab sideways, opening a small gap behind its leading edge. A metal rail becomes visible. | Leap the seam from a distance; approach to trigger, back off, then jump; drop onto the lower garden wall and climb out. | The slab stays displaced. The gap and rail remain visible after death. Both banks are stable, with a lower nonlethal ledge. Spawn is before the mechanism and never on the slab. |
| M2. The congratulation bell | A shiny optional bell hangs over an easy crossing. Entering its fixed approach volume releases a toothed clock ornament over the high-jump arc. It descends once and stops. | Take the low route without touching the bell; bait the ornament and retreat; use a short hop beneath it after release. | The ornament stays down as an obvious ceiling hazard. The ground route always remains open. Do not make the collectible required or change the player's jump strength. Its chain visibly pays out during the reveal. |
| M3. The polite tree | A tree appears to shelter the next landing. Crossing a root seam makes its branch sweep horizontally at a fixed height, then stop across the path. | Jump over the sweep before it reaches the crossing; retreat outside reach, then use the branch as a platform; go below through an existing root opening. | The extended branch becomes stable traversable geometry with a dangerous tip. Its full sweep is visible. A protected approach shelf and lower opening prevent the branch from sealing the route. |
| M4. The shy landing | A broad clock-hand platform looks like the easiest landing across a gap. Entering its fixed near-side volume makes it rotate away from the expected landing and lock at a diagonal. | Land on the lower shelf; trigger from the edge and jump onto the stopped hand; use an upper route that bypasses the hand. | The hand stays diagonal, creating a new route. Permanent shelves on both banks guarantee reachability even if it moves while the player is airborne. The pivot and arc explain exactly what happened. |
| M5. The suspicious refuge | Beyond a small honest hazard is a comfortable alcove. Entering its fixed threshold releases a hanging clock face onto its center, punishing the instinct to stop there. | Continue through; stop on the near lip rather than center; bait the drop and wait outside, then cross on the fallen clock's rim. | The clock stays grounded, with safe clearance around one side and an upper crossing. The broken suspension and impact mark remain. The alcove never becomes a sealed box. This is a fixed location trap, not a dynamically predicted landing. |
| M6. The missing beat | A pendulum makes two ordinary passes while visible from a safe ledge. Entering a fixed threshold arms a delayed second sweep from a smaller hand behind it. | Wait in the safe pocket until both sweeps pass; cross immediately after the first and use the lower shelf to avoid the echo; take the upper route outside both arcs. | Activation persists; both hands continue a fixed repeating cycle with an observable pause. On death they resume from a safe, deterministic phase with the player outside their bounds. The second pivot remains visible, eliminating repeated mystery. |
| M7. The impatient dais | A ceremonial step before the throne looks like a resting point. Crossing its lip raises its center instead of dropping it, exposing spikes on its sides while leaving its top safe. | Jump onto the top during the rise; retreat and use a side stair after it settles; use the high branch route and skip the center. | The dais stays raised. Side spikes remain visible, the top stays safe, and permanent side stairs remain reachable. It reuses the player's seam-reading knowledge but reverses the expected floor motion. |
| M8. The evasive doorway | A convincing decorative throne arch appears to be the exit. Nearing it sends the arch along a visible rail, exposing a hanging shutter that drops once behind its old position. The true throne is now visible farther right. | Stop before the shutter and go over it once settled; continue forward under its fall window; use the lower maintenance passage. | The arch stays moved and the shutter stays down with a climbable side. The actual completion trigger belongs to the true throne beyond it. No fake win state, forced walk, or input lock occurs. The rail and second doorway explain the gag on retry. |
| M9. The applause bridge | The final approach repeats M1's slab proportions. This time entering the seam drops the middle span into a lower maintenance route rather than sliding it sideways. The far throne remains stationary. | Clear the span with a long jump; fall with it and use the lower route; trigger it, retreat, then cross the exposed fixed support posts. | The span stays down as the lower route's floor; support posts remain above. Both routes join before the actual victory volume. The fall must not land on lethal geometry. Once the player reaches the true throne, victory is immediate and reliable. |

## Original three-act course: The God of Time's Bad Morning

### Act I — The garden is offended

Create a short stretch of honest running and two ordinary jumps, then use M1, M2, and M3 with open ground between them. Establish that the player controls their body normally while apparently harmless scenery can change roles. The optional bell provides temptation; the tree supplies the first unmistakable personality gag. Give enough approach space to stop or backtrack. Place honest checkpoint A after the branch, outside its maximum reach.

The first act's intended discovery is spatial: inspect seams, overhead space, and pivots. Do not display “now jump / now stop” prompts or timed control lessons. Make at least one initially suspicious object completely safe so the player does not learn that every prop is automatically lethal.

### Act II — The garden knows your habits

Use M4 and M5 to challenge two habits developed naturally while playing: aiming for the widest landing and pausing just after danger. Put a stable connecting shelf between them so one reveal cannot throw a player blindly into the next. M6 then creates a readable timing encounter after the one-shot transformations. A returning player chooses the exposed lower route or the slower upper path rather than replaying a mandatory sequence. Put honest checkpoint B beyond both pendulum arcs.

This act should feel more cunning because it exploits common player decisions. Do not inspect input history or choose a trap based on how the player died. The apparent mind-reading comes from authored placement.

### Act III — The throne does not want visitors

M7 deliberately recalls the first floor seam but moves upward. M8 delivers the conspicuous false finish and reveals the real destination. M9 resolves the course with a floor betrayal that can be survived by falling into the revealed route, rewarding exploration as well as precise jumping. Compose sightlines so the true throne is visible after M8 and stays put. No extra lethal surprise follows actual victory.

The final act combines recognition and choice. Avoid adding another new movement mechanic. Use the original cream/teal world, gold clock machinery, and red lethal surfaces documented in FIRST-PLAYABLE.md; distinguish dangerous tips from safe surfaces on each transformed object.

## Persistence and softlock contract

Persist a small state per encounter: dormant, activating, settled; retain a separate revealed bit only if motion must safely restart. Never restore a dormant disguise after an ordinary death. Preserve moving-hazard activation but restore a deterministic phase from a spawn position outside its path. This is a proposed behavior contract, not a demand for a new generic framework.

For each checkpoint, validate the all-dormant course, each individual settled trap, every settled prefix, and the all-settled course. Also check dying during each activation. The proposed route makes structural changes independent: each local encounter has an unconditional bypass, so later state cannot remove access to an earlier bypass.

If a moving platform would be essential for reaching the next stable surface, either add a permanent shelf or restore only its movement phase. Do not erase its revealed appearance. If a permanent hazard intersects a checkpoint or blocks all paths, correct the geometry; broad state resets would conceal the defect and violate the requested persistence.

## Focused playtest acceptance criteria

- After a first death, a player can point to the cause and identify a changed approach without an explanatory tutorial panel.
- Each encounter is completed using at least two distinct approaches in testing. “Jump earlier” and “jump one frame earlier” do not count as distinct approaches.
- All-settled traversal remains possible from both checkpoints, including after death during movement.
- Normal running, short hops, high jumps, waiting, and retreating remain available; no cutscene or trap commandeers directional input.
- The camera shows each initiating mechanism and its aftermath before respawn. Keep the respawn delay short enough for repeated learning, without erasing the cause instantly.
- Difficulty rises through combinations and reversals. Do not increase it by shrinking every landing, randomizing timing, or lengthening the replay commute.
- A trap that kills twice for the same opaque reason needs clearer aftermath or framing. A trap that becomes trivial after revelation may remain useful as a comic beat between harder encounters.

## Verification and limitations

Read the primary pages linked above and inspected the referenced actual source sections. Read this project's first-playable note to preserve its premise and controls. No reference games were built or run, no third-party source or assets were admitted, and no game build was requested or performed. The nine motifs and course are proposals; reachability, timings, camera composition, collision behavior, and player response variety still require implementation-time runtime verification.
