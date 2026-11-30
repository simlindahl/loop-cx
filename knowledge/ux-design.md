---
type: Product Specification
title: Screens and design
---
# Screens and design

[Product entry point and ownership](product.md). M1 requirements unless explicitly marked otherwise.

## ESSENS in the experience

Make it straightforward to start and return: few necessary decisions, directly visible key facts and a useful next action. Simplicity must not hide safety, controls or honest unknown measurements. Prioritize user benefit over another optimization task. ESSENS does not itself authorize new features, scores, streaks or obligatory reflection steps.

Use warmth and self-distance in suitable explanatory copy, with room for movement enjoyment and voluntary self-challenge. Avoid guilt or pressure to make every easy session a race. Keep errors, consent, safety and measured values factual and unambiguous. Continuing the training sequence after a life interruption is different from recovering an interrupted recording; the latter must retain its actual technical limits.

Retain approved Basalt, typography, layouts, accessibility and reduced-motion behavior. ESSENS is a value foundation, not authorization to copy the Site's branding or add new motion/screens. Material design changes still follow the existing approval process; reader runtime remains held.

<a id="vyer-och-utformning"></a>
## Screens and layout
- **Start a workout.** Show two Core cards using the [approved compact zone-first reference](../design/mockups/compact-zone-first/decision-notes.md) with retained [Core-first behavior](../design/mockups/core-variants/decision-notes.md): initial C1.2 and retained official selection, bounded counts/targets, a C2 duration slider and named saved shortcuts. Shortcuts retain count/duration/target, while current global warm-up/cool-down Settings resolve at each new C1 start. Start offline. The former arbitrary one-off builder is superseded; shortcut management beyond the approved flow remains separately tracked. Show GPS and heart-rate status without requiring an extra confirmation when everything is ready.
- **Core training view.** At the top, show the phase, repetition and remaining time/distance when defined, with one honest intended pace/zone target or explicit unset state. RPE is absent from app presentation under the 15 November decision; frozen raw values remain unchanged. Two clearly labelled groups show the main set and current split, each with time, distance, average pace and average heart rate. Show live pace and heart rate largest at the bottom. During warm-up, show that phase's own data. Reset main-set counters to zero at main-set start. Main-set results are final during cool-down. Ghost races have a [separate identity and target applicability](ghost-run.md#race-identity-and-applicability).
- **History.** Most recent run first. Details show the main set, total including warm-up/cool-down, splits, time in heart-rate zones, a map of the complete GPS track, export status and Share workout data. Editing a favourite or zone boundary must never change a past result.
- **Settings.** Brand-neutral heart-rate connection, personal HRR inputs with a read-only calculated zone preview, Health Connect status and default warm-up/cool-down durations. The [audio owner](running-workouts.md#audio-configuration-and-coaching) defines global Core defaults, explicit shortcut values and legacy missing-metadata behavior; shortcut editing must not change global audio defaults.
- **Approved visual direction.** Minimalist Material Design with Space Grotesk and tabular numerals, a neutral background, high contrast and one accent for the active phase or primary action. Use Android text scaling, clear units and touch targets of at least 48 dp. Check reading order with TalkBack, large text and outdoor readability. Status needs a text label even when color is used.

<a id="uiux--designkontrakt-för-v1"></a>
## UI/UX – design contract for v1
Minimalist Material Design is this project's selection of Material Design conventions. Use a flat list, a primary filled button, secondary text buttons, subtle dividers and a navigation bar with three named destinations. One accent color; use elevation only to distinguish overlapping surfaces. Show focus, pressed, selected and disabled states.
- **Typography:** bundle Space Grotesk locally for app-owned screens, regular and bold; test å/ä/ö, system text scaling and stable numeral width.
- **Icons:** use Google's Material Icons, Filled, 24 dp by default. Use play_arrow for start, pause for pause and history/settings for navigation. Label actions with visible text or an accessible name. Hide decorative icons from screen readers. Standard notifications follow Android system typography and layout.
- **Design tests:** check Space Grotesk and icons in airplane mode, the selected tab with text and shape, and direct start from each Core template.

Minimalism is measured by the number of decisions the runner makes. After initial setup: one start action from Core or a saved shortcut, zero mandatory taps for ordinary phase transitions, automatic saving on completion. Separate primary actions from editing. The home screen shows the two Core cards and saved named shortcuts without a required menu. There is no generic Create first workout flow. Cancelling a Core editor, Settings or shortcut dialog preserves committed values.
- Navigation: Training, History and Settings. During a workout, prioritize phase and controls. Reopening from a notification shows the same run. The map appears in session details after completion.
- Visual hierarchy: phase, remaining time/distance and target at the top; main set and split with the same order and units in the middle; live pace/heart rate largest at the bottom. Use understandable empty values for missing data. Allow wrapping into two columns at larger text sizes.
- Typography scale: Space Grotesk with tabular numerals. Heading 28–32 sp, live measurement 40–48 sp, group heading 18 sp, body 16 sp, label 12–14 sp. Spacing in 4/8/16/24 dp, outer margins 20–24 dp. Dark default theme: Basalt, as specified in the color table below. No decorative chart in the training view.
- Actions: at least 48 × 48 dp touch targets. Phase-specific button names explain their effect. Distinguish manual pause from autopause with text. The app must work with TalkBack and large system text without losing values or actions.
- Acceptance: test first start, recurring favourite, standing recovery, warm-up +1 min, finish, disconnected heart-rate band and pending export. Check contrast (4.5:1 for normal text), reading order and text at 200%. Lock-screen examples prioritize content and actions; Android determines exact rendering.
- Review material: [static HTML mockups](../design/mockups/index.html) with [requirements mapping and reading guide](../design/mockups/README.md) are the ongoing visual reference for the whole app. Simon approved the layout direction on 12 November and chose Basalt on 13 November 2026. The [approved integration references](#approved-settings-history-and-recovery-references) and [Ghost direction](#approved-ghost-reference) supersede their matching older gallery states; other new detailed layouts remain preliminary. PDF mockups were removed at Simon's request on 13 November 2026. Earlier revisions remain in Git history. HTML does not replace workout rules, acceptance tests or Android verification. Record decisions in design/decision.md before implementation.

## Core Splits settings

The [approved r3 direction](../design/decision.md#core-splits-r3-approval) places one Basis/Interval field in Settings → Splits. Use the [Core split bounds and defaults](running-workouts.md#core-split-policy). Switching basis initializes the unsaved draft for the selected basis. Reject an empty, invalid or off-step interval on Save. Cancel and Back retain committed Settings and return focus to the opener. The edited setting applies only to new Steady runs, including shortcuts. New C1 runs split automatically by Work and Recovery. Identify the applicable policy before start and the frozen basis in live details and History. Preserve the approved compact Basalt hierarchy, readable units, 48 dp controls, 200% text and accessibility.

## Approved Settings, History and recovery references

The [Settings integration reference](../design/mockups/settings-integrations/index.html) and [History/Health Connect/share/recovery reference](../design/mockups/health-export/index.html) are owner-approved directions under the [14 November decision](../design/decision.md#m1-integration-approval). Their stated scope includes brand-neutral deliberate BLE connection, the HRR form, shortcut audio form, existing History/detail rows, Health Connect opt-in/status, full-file sharing disclosure and the four interrupted/storage-error states. Earlier manual-zone illustrations are historical, not an alternative current editor. Native permissions/provider delivery, actual persistence/retry, accessibility and physical acceptance remain unverified until implementation.

Actionable detail rows use native anchor/action semantics, a separate decorative chevron and visible focus/pressed feedback with at least 48 dp targets. Static metrics and the read-only HRR preview have no action marker or false interactivity. Label/value/chevron must reflow at large text without inventing extra drilldowns. Links into the wider gallery provide context only and do not approve their destination layouts. The subsequent [stored History r4 decision](../design/decision.md#history-details-r4-approval) separately approves Splits & phases, Time in zones and Route through the [portable reference](../design/mockups/history-details/index.html), including Main/Whole, unknowns, 200% reflow and loading/error/gap/legacy states. Broader gallery states retain their own scope; native SDK and measurement acceptance are not established by that visual approval.

Recovery labels distinguish last-saved values, Partial/Interrupted and unknown actual end. Saved success depends on commit; failure/Retry remains tied to the same recording and operation. Announce a live storage error on transition, preserve focus and avoid replaying an alert on each timer tick or stealing focus from Pause. Keep native 200% text, TalkBack, reduced motion and safe-area acceptance. Behavior and unknown-data rules belong to [integrations and data](integrations-data.md#interrupted-recordings-and-storage-failures), not to static success-path links.

### Approved Ghost reference

The owner separately approved the concrete [twenty-one-state Ghost reference](../design/mockups/ghost-run/index.html#ghost-routes) under its [recorded decision](../design/decision.md#ghost-layout-approval). It shows separate race identity and route/reference/comparison facts without RPE or optional pace/zone editors/labels, retaining measured statistics and distinct race versus training-active time. The earlier Core/Work and integration approvals did not themselves approve Ghost; this subsequent decision resolves the identified detailed-layout gate. It does not establish working maps, race quality, actual Verified records, native accessibility or physical acceptance. New material changes retain their normal decision rules, and the reader runtime hold remains unchanged.

<a id="live-measurement-motion"></a>
### Live measurement motion

The owner approved the [live-measurements visual reference](../design/mockups/live-metrics/index.html), under the [recorded source-bound decision](../design/decision.md#live-measurement-motion-approval). Keep actual BPM digits, units and layout stable; a neutral Material Filled favorite symbol in a fixed slot to their right pulses symbolically at 60000/BPM. BLE receipt is not a heartbeat, and this is not ECG or beat-precise timing. Actual fresh HR may continue during Manual/Auto pause without implying active training time; stale/contact-invalid/unknown HR stops the effect and remains unavailable. Only the live numeric pace/HR cells render missing readings as an em dash with the full accessible name Unavailable; existing visible quality text remains. Aggregate and History formatters are unchanged. Center the 24px SVG inside its fixed 28px heart slot; neither baseline spacing nor the animation may move digits.

A neutral arrow and explicit Faster/Steady/Slower label accompany live pace. Faster/Slower uses restrained repeating directional motion whose speed follows current running speed; Steady is static. Keep digits and labels stable, decorative symbols hidden from screen readers and avoid repeated announcements, flashing or good/bad color judgment. [The workout owner](running-workouts.md#pace-trend-direction) defines comparison/reset semantics and the uncalibrated parameter boundary. This narrowly approved data-indicative motion does not relax the wider motion contract or permit decorative background loops.

Pending/hidden/reduced-motion states stop effects, retaining truthful static information. Resolve the existing native motion preference before first effect and after background return; reuse its bridge and dispose effects/listeners on unmount. No interpolation, measured step-frequency or GPS-rhythm claims. The `live-metrics-motion-pilot-v1` implementation uses the approved symbolic heart cycle (60000/BPM), neutral heart scale 1→1.18→1 and directional arrow displacement (2px, ±3px). The arrow duration hypothesis remains clamp(current live sec/km × 4, 900, 1800) ms; this is not calibrated physiology or measured cadence. Use fixed decorative slots, actual freshness and the existing native preference/visibility/WAAPI lifetime, with no new timer. Unresolved native motion preference keeps these repeating effects static; a background return waits for its native refresh. Runtime lifecycle, accessibility, battery and physical acceptance remain to be verified; the pilot is not field-validity evidence and does not complete all seven motion families in issue #62. No new sensor/recording policy, animation framework or reader-runtime release is authorized.

### Focused run layout

Use the [approved focus study](../design/mockups/live-focus/index.html) for the Core live layout and interval History grouping. Keep the phase and clock primary and put Pause or Resume next to them. For C1 Work, lead with the selected target metric; default to pace without a target. For Recovery, show current heart rate and the next phase. For C2 Easy, show current heart rate and measured zone. For C2 Race, show elapsed race time, live pace and Finish alongside the existing pause control. Finish remains available during training pause. Put other live readings, elapsed time, Main/Split summaries and measurement coverage in a closed-by-default Run details disclosure. Preserve phase-specific actions, pause guidance, save status, stable focus and large-text reflow. A missing reading retains its labelled unavailable state. Keep compatible existing pace/heart motion and reduced-motion behavior on the visible readings.

Acceptance: during Work with a pace target, pace and target appear below the clock; on transition to Recovery, the clock and Pause stay in place and the same area shows heart rate and the next phase. Opening Run details reveals the other metrics. In History, work and recovery are visibly distinct within each interval and partial GPS-supported pace is marked.

<a id="basalt--beslutade-färger"></a>
### Basalt – approved colors

Simon approved this exact neutral palette and launcher background on 13 November 2026, superseding the earlier green-tinted Basalt base. This is the canonical color table for app-owned screens.

| Token / role | Color | Usage |
|---|---|---|
| `--cx-bg` / background | #111111 | App and launcher background |
| `--cx-surface` / surface | #1C1C1C | Groups and navigation bars |
| `--cx-text` / primary text | #F2F2F2 | Headings, timer and measurements |
| `--cx-muted` / secondary text | #ADADAD | Labels, units and neutral graphics |
| `--cx-accent` / accent | #C4DA73 | Primary actions, active phase, selected destination and focus |
| `--cx-on-accent` / on accent | #111111 | Text and icons on filled accent buttons |
| `--cx-line` / decorative divider | #505050 | Subtle separators, not required control/state cues |

Use a single lime accent for primary actions, the active phase, selected destination, focus and route/runner identification. Workout codes, the wordmark, start-screen plan diagrams and historical zone bars are neutral. Ghost map illustration surfaces and roads have no green tint. Retain text and shape for status and overlapping map markers; color never replaces labels. System-owned Android notifications follow system colors and layout. Distinguish disabled actions from active ones with state and accessibility information.

<a id="heart-rate-zone-preview-colors"></a>
#### Heart-rate zone preview colors

The owner explicitly requested one narrow semantic-chart exception: the calculated HRR preview's reserve-bar segments and small decorative legend swatches may use Zone 1 `#8CB8D3`, Zone 2 `#8FC2B4`, Zone 3 `#D8CE83`, Zone 4 `#DCA16F` and Zone 5 `#D98279`, with Below Zone 1 neutral `#505050`. Scope these colors to the local zone overview; do not change global Basalt controls, lime action/focus accents, historical zone bars or other charts. Keep the number/name and exact BPM range always visible, with segment separators; meaning must not rely on color alone.

Use `#111111` text on the colored segments and primary text on the neutral below-range segment. The supplied palette's minimum calculated text contrast is 6.67:1; that arithmetic does not establish empirical color-vision, Android or TalkBack acceptance. The bar represents HRR proportions, not measured time in zones, and the preview remains read-only. Earlier neutral-bar/table presentations are historical; the latest [Settings reference](../design/mockups/settings-integrations/index.html) owns the current presentation.

Acceptance: home and training views use this table. Primary/secondary text and accent text achieve at least 4.5:1 against background and surface. Calculated text contrast against surface: primary 15.22:1, secondary 7.59:1 and accent 11.06:1; on-accent text 12.25:1. Background contrast is higher. The #505050 divider has only 2.11:1 contrast against surface and 2.34:1 against background; reserve it for decoration. If an editable field boundary or another non-text cue is needed to identify a control or state, use an existing sufficiently contrasting role such as secondary text and verify at least 3:1 against adjacent colors ([WCAG non-text contrast](https://www.w3.org/WAI/WCAG22/Understanding/non-text-contrast.html)). Static read-only field illustrations do not establish editable runtime accessibility. Verify actual Android text scaling, TalkBack, focus and outdoor readability during implementation.

The launcher uses #111111 behind the unchanged approved #C4DA73 continuous tilted loop and 108 × 108 geometry. Preserve package identity, signing compatibility and existing data during the authorized native integration and phone update. The approved LOOP reader content and its runtime hold, revision 5 layout, three tabs and the separately approved Ghost reference retain their own scopes.

## Approved motion and interaction system

Simon approved **all studies 01–07 and their proposed values** on 13 November 2026 in [#62](https://github.com/simlindahl/loop-cx/issues/62). This supersedes the earlier recommendation to start with only 01–02; the other patterns are approved implementation scope, not merely optional reference. [Design decision](../design/decision.md#motion-studies-0107--13-november-2026) records that approval. Apply each pattern to its real owning operation/view; a missing surface remains a delivery dependency, not permission to fabricate a screen or success state.

| Shared value | Approved value |
|---|---|
| Press / quick / standard / exit | 80 / 160 / 220 / 120 ms, where applicable |
| Easing | `cubic-bezier(.2,0,0,1)` |
| Group stagger | 24 ms across at most three groups |
| Movement | At most 4 px for state changes and 8 px for composed entrance |
| Press scale | Visual scale .98; the actual hit area never shrinks |

The approved family covers 01 press feedback, 02 phase/state changes, 03 navigation, 04 disclosure, 05 truthful determinate progress, 06 actual result feedback and 07 coordinated entrance. [The mapping](../design/mockups/README.md#motion-implementation-dependencies) identifies real-view dependencies. No extra general implementation-plan approval gate is required for this approved family; genuinely new material layout/product choices still follow the existing decision rules. Motion approval did not itself approve Ghost layouts; their separate later approval is recorded above. The reader runtime hold remains unchanged.

Respect system reduced motion with immediate equivalent content and function: no movement/animation, no loss of state, actions, focus or reading order. Commands and accessible values update immediately and never wait for an effect. Do not animate timer/sensor numbers, invent progress or saved results, run continuous decorative loops, or queue obsolete transitions. Preserve at least 48 dp targets, 200% text/scrolling, neutral Basalt, local Space Grotesk and icon geometry. Use small CSS transform/opacity effects first, without a new animation framework; actual Android WebView, TalkBack, touch, frame pacing and battery evidence remain implementation acceptance, not established by the browser studies.

### Settings and Splits navigation motion

Apply approved studies 03 and 07 from [#62](https://github.com/simlindahl/loop-cx/issues/62) to the existing [r3 Settings → Splits flow](#core-splits-settings). An actual transition between Settings and Splits uses the shared 120 ms heading exit and 220 ms entrance. On opening Splits, stagger the existing heading and form by 24 ms. On return, stagger the Settings heading and the original Splits opener by 24 ms.

Verify that Back, Android system Back and Cancel return to the same opener and discard the draft, and that a valid Save shows the new committed policy there. Changing the draft, validation, Settings refresh and returning from another Settings destination do not replay this transition. Rapid departure and re-entry leave only the current destination's effects. Reduced motion renders the same content and focus immediately. At 200% text the existing form and controls remain readable and reachable.

### Interrupted History result feedback

Apply study 06 from [#62](https://github.com/simlindahl/loop-cx/issues/62) to the existing local save confirmation in interrupted Core and Ghost History. Use the existing 160 ms result outline once on the same selected confirmation after [Save recorded part commits a new acknowledgement](integrations-data.md#interrupted-prefix-local-save-disposition). The existing status and focus update immediately, with the same result under reduced motion.

For acceptance, compare a newly committed save with reopening or refreshing a saved result and with a transaction failure. Only a new acknowledgement for the still-selected recording may trigger the outline, including after a successful retry. Repeated acknowledgement, failed or unavailable saves, and leaving the result before feedback do not trigger it.

### Core/Manage motion delivery boundary

The bounded Core slice applies press feedback to existing buttons through a visual backplate only; the button box, text, focus outline and at-least-48-dp hit area do not scale. Real service phase/pause labels receive state feedback only when their state key changes, not on timer/sensor refresh. Actual Training/Manage navigation and modal/target-field disclosure use the approved standard/exit timings without awaiting animation completion. Focus and saved values update through their existing paths. Reduced motion cancels active visual effects and leaves equivalent immediate content and operation.

Result feedback is a short outline on the existing updated region only after successful preferences persistence. It is not a toast, save queue or fabricated history/export result. Entrance choreography uses at most three existing groups with 24-ms stagger; dose/timer/sensor values never count up or receive an individual number animation. The C1 card keeps the short `C1 · Intervals` header with protocol detail in its dose section, reorder icons remain visually secondary with unchanged hit areas, and the C2 slider uses the approved accent.

All studies 01–07 remain required on their real surfaces. This slice provides only local Training/Manage navigation, not the future full Training/History/Settings destination system. Determinate progress (05) still requires a real approved progress surface with an honest numerator/denominator; no progress bar is added to demonstrate it. Other history/export/reader/Ghost applications retain their feature dependencies and holds. Native reduced-motion, focus, 200% text and touch verification is required; source code and browser checks do not establish TalkBack, frame pacing, outdoor or battery acceptance.

### History navigation and entrance boundary

Apply approved navigation (03) and coordinated entrance (07) to the existing Training → History list → stored Core/Ghost overview and Back paths. Use the existing heading and one neutral content group: 220 ms entrance, 24 ms between groups and 4 px movement. Do not animate individual rows, metrics, timers or export-status changes. The existing 120 ms exit is an inert, aria-hidden visual heading copy; navigation, data loading and focus do not wait for it. Keep layout, reading order, normal scrolling, 48 dp controls and 200% text unchanged.

The History destination identity is its list or selected recording, never a render counter, polling result or export status. Do not consume an entrance while the existing asynchronous load is busy: a Back render showing Loading must still animate the actual list once ready. Refreshing that same list or selected recording remains static when loading finishes. Rapid navigation cancels obsolete effects and exit copies; hidden state, reduced motion and shared navigation-owner disposal clean up their effects without deferring commands or changing data. Child disposal cancels its detached entrance effects without cancelling the new destination; the shared owner's inert exit copy expires within 120 ms. Native WebView/focus/accessibility acceptance remains required and distinct from the [focused browser lifecycle check](../tests/BrowserChecks/history-motion.cjs).


The approved [r4 Splits & phases and Time in zones details](../design/decision.md#history-details-r4-approval) use the same two-group entrance and inert heading exit when entering from or returning to that recording's overview. Use the selected recording ID and detail depth together for motion identity. Opening either detail focuses its heading. Back and Android Back restore the original opener in the same recording. A busy render does not consume the entrance, and refreshing the same recording and detail does not replay it or move focus. Verify both details and their Back paths, rapid Back/reopen before pending rendering, reduced motion, and 200% text. No changes to stored metrics or detail layouts are required.

The existing [Share workout data disclosure](integrations-data.md#disclosed-android-json-sharing) uses the same heading and content entrance and inert heading exit for its selected recording. Back restores the original Share workout data opener in that recording. Preparation, inline failures, Retry, Android chooser dismissal and background return do not replay the disclosure entrance. The system chooser keeps its own motion. Verify these paths and reduced motion with the existing Core and Ghost disclosure content, sensitive-data notice, and late-handoff cancellation.

Existing interrupted Core and Ghost results use the same grouped entrance and inert heading exit between the History list and the selected [recorded prefix](integrations-data.md#interrupted-prefix-local-save-disposition). The interrupted destination retains the same recording ID and depth through loading, Save recorded part, Retry and refresh. Back and Android Back restore focus to the selected list opener when the list is ready. Back during an interrupted Ghost load cancels that visit, restores the same opener and ignores late results. Verify both recording kinds, including Ghost loading, same-ID reopen and rapid departure. A newly committed acknowledgement may still use the separate study 06 outline. Neither that outline nor an unavailable or previously saved result restarts the navigation entrance.

The approved [r4 History Route](../design/decision.md#history-details-r4-approval) uses a 220 ms entrance on the independent History heading and the existing 120 ms inert heading exit between the selected run and Route. The Route body, Back control, map slot and all its ancestors stay static throughout. The entrance waits for the first stored Route read to settle, including an unavailable result. Whole/Main scope, Retry, gaps, map status and same-route refresh never replay it. Back and Android Back restore focus to the original Route opener in the same run. Verify with a keyless stored shape and sample the map-slot rectangle during the heading motion. Configured provider and physical verification retain their separate requirements.

### Stored Core History disclosures

Apply approved study 04 to Workout plan and Recorded measurements and coverage on the existing stored Core overview. Keep the native disclosure summary, focus, hit area and reading order. Opening reveals the existing content with a 220 ms vertical expansion and fade on that content group. Native collapse hides the content immediately and cancels an active reveal. Refreshing the same open disclosure never starts a new effect. Reduced motion shows the expanded content immediately.

Verify each summary with touch and keyboard, including rapid toggles, retained focus, closed content unavailable to navigation, same-open refresh and 200% text. Other disclosures and stored data retain their existing behavior.

### Work values delivery boundary

The timed Core Work view reads its phase, repetition and phase-appropriate target from the frozen service snapshot; raw RPE remains stored but is not presented. Main set and the current split under the frozen policy share time, measured distance, full-scope average pace and valid-time-weighted average HR rows, with explicit known/unknown coverage. During warm-up, total-so-far is labelled as warm-up rather than main. During cool-down, the final main and last recorded split remain unchanged; live values and total may continue. Missing evidence is unavailable, not a fabricated zero. Live pace is the separately versioned service-owned trusted-edge estimate described in [running workouts](running-workouts.md#live-pace-technical-pilot); it never replaces the strict aggregate average. Native rendering, text scaling, accessibility and actual GPS-to-journal acceptance must be verified for the delivery candidate. This does not add pairing, personal-zone settings, coaching, new navigation or an arbitrary workout editor.

### Approved compact zone-first presentation

The [portable reference](../design/mockups/compact-zone-first/index.html) and [scope notes](../design/mockups/compact-zone-first/decision-notes.md) govern the 15 November compact direction. Matching older Core RPE rows/help and detailed layout are superseded for presentation only. Keep two Core cards, purpose/dose/main-total/preparation facts, directly visible shortcut starts and the existing complete editors. The subsequent [focused run layout](#focused-run-layout) governs live hierarchy and places Main and current/final Split aggregates under Run details. Use normal page scrolling without a separate pane or shrink-to-fit layout. Longer coverage/plan explanations in History may use native disclosures without hiding essential saved facts/actions. Preserve 48dp controls, ordinary wrapping/scrolling at 200%, Back/focus/reading order and reduced-motion behavior. Numerical official C1 zones remain undecided; pace remains a supported alternative and raw historical RPE/JSON/doses remain immutable. A measured zone needs fresh valid HR and that run's frozen personal boundaries; unavailable and known outside-zone readings remain distinct.

### Core layout r2

The [approved r2 directions](../design/decision.md#core-layout-r2-approval) refine the existing Core surfaces. On Training, show the C1 dose, planned time and preparation, and actual target or no-target status before direct Start. Keep Change, Personalise, Save shortcut, Manage and shortcut starts. Make optional C1 purpose available under About this workout. Show the C2 duration, intended conversational Zone 2, configured target when present, and no preparation before direct Start.

During Core, follow the [focused run layout](#focused-run-layout). Retain the explicit manual pause action during automatic pause and the existing warm-up/cool-down commands. Show GPS and HR quality, supporting live metrics, all four Main/Split aggregate rows and numerical GPS/HR coverage in Run details, including warm-up and final values where applicable. Preserve unavailable values, errors, final-save confirmation and focus targets.

Verify direct and shortcut starts, C1 with and without a configured target, C2 intent and duration, preparation/manual and automatic pause controls, active and final Main/Split rows, and known and unavailable GPS/HR. Verify on Android at 200% text with ordinary wrapping and scrolling, 48 dp controls, keyboard disclosure operation, Back and TalkBack reading order. Save and error behavior use the existing acceptance flows.
