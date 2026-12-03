<a id="loop-cx--statiska-mockuper"></a>
# LOOP Cx · static mockups

Open `index.html` directly in a browser. No build, server or network is required. From the repository root on Windows: `Start-Process .\design\mockups\index.html` in PowerShell. GitHub's file view shows the HTML source; it does not run the gallery.

The large index.html gallery is one HTML file with shared inline CSS, embedded Space Grotesk and Google Material Icons. This supports offline viewing and transferring dimensions, color roles, component structure and states to Blazor. The large first CSS rule contains font data; jump to `:root` for design tokens and to the desired screen ID for markup.

<a id="vad-som-gäller"></a>
## What applies

Basalt, English, Space Grotesk, Material Icons and revision 5's direction are approved. Simon approved the exact neutral Basalt palette and launcher background on 13 November 2026; see the [canonical colors and contrast](../../knowledge/ux-design.md#basalt--approved-colors). Except for the explicitly approved references below, new screens and detailed layouts are **preliminary** and await Simon's review. Read the [design decisions](../decision.md) and [product specification](../../knowledge/product.md). Requesting mockups does not approve their design. PDF mockups were removed at Simon's request on 13 November 2026. Earlier revisions remain in Git history.

## Approved integration references

The [Settings integration reference](settings-integrations/index.html) and [History/Health Connect/share/recovery reference](health-export/index.html) are the current approved directions for their identified surfaces under the [14 November decision](../decision.md#m1-integration-approval). Their scope notes distinguish actual approved states from contextual links and static success illustrations. The latest HRR result preview uses a locally color-coded proportional reserve bar and exact-BPM legend under the [scoped chart exception](../../knowledge/ux-design.md#heart-rate-zone-preview-colors), not editable-looking result fields. Audio behavior has one [normative owner](../../knowledge/running-workouts.md#audio-configuration-and-coaching).

These portable references supersede the matching older detailed gallery states, including manual-zone illustrations. They do not approve the wider gallery, revised Ghost details or reader runtime. Both use existing fonts/assets, run offline and perform no real permissions, sensor, save, health or share operations. Run `node design/mockups/verify-integrations.cjs` for the focused browser checks; output shares the existing `qa/` evidence directory and must not be committed. Native and physical acceptance remain separate.

## Approved stored History detail reference

The [stored History detail reference](history-details/index.html) and [scope notes](history-details/README.md) preserve the explicitly approved r4 Splits & phases, Time in zones and Route layouts, including Main/Whole, unknowns, large text and map failure/gap/legacy states. See the [source-bound decision](../decision.md#history-details-r4-approval). These destinations supersede matching preliminary gallery details; wider gallery states remain outside this approval. This is a synthetic offline visual reference, not native Google Maps or measurement acceptance.

## Approved saved-run readability reference

The [revision 7 study](saved-run-readability/index.html) governs time- and distance-based Core split presentation and zone markers in the existing inline Time in zones disclosure. See the [approval and reviewed source identity](../decision.md#saved-run-readability-revision-7-approval) and the [Android acceptance examples](../../knowledge/ux-design.md#saved-run-readability-revision-7). The portable copy preserves the synthetic study and its original review label, with the contextual revision 6 link pointing to the repository decision.

## Approved launch wordmark reference

The [revision 17 study](launch-wordmark/index.html) shows the shared compact wordmark, loading trace, synchronized landing and late first-view reveal. The [approval and reviewed source identity](../decision.md#launch-wordmark-revision-17-approval) and [runtime acceptance](../../knowledge/ux-design.md#launch-wordmark-revision-17) distinguish the synthetic browser playback from actual Android readiness. Other workout proposals shown in the study have their own approval paths.

The [revision 22 timing study](launch-timing/index.html) is approved for the slower first screen, trace and shared landing curve. Its selectable load times are synthetic. See the [approval](../decision.md#launch-timing-revision-22-approval) and [runtime criteria](../../knowledge/ux-design.md#launch-timing-revision-22).

## Approved live-measurements reference

The [live-measurements study](live-metrics/index.html) is the approved visual direction under its [source-bound decision](../decision.md#live-measurement-motion-approval). Its [scope notes](live-metrics/decision-notes.md) distinguish selected heart/pace presentation from uncalibrated comparison and animation parameters. Only outside-phone review text is normalized to English; phone content and behavior are preserved. It uses synthetic values, existing local fonts and no sensors or storage. This does not establish native/physical acceptance or release the reader hold.

## Approved compact zone-first reference

The [compact zone-first reference](compact-zone-first/index.html) and [scope/provenance notes](compact-zone-first/decision-notes.md) prepare the owner-approved 15 November #96 direction. Compact hierarchy and RPE presentation removal supersede matching older Core-first presentation; required Main/Split groups and shortcut starts remain visible. Numerical official C1 zone choices remain undecided. Raw historical RPE, frozen data, doses and the approved pace alternative are retained. This is a static reference preparation, with runtime delivery/native acceptance tracked separately from this reference.

The maintained reference includes the [approved #112 r2 hierarchy](../../knowledge/ux-design.md#core-layout-r2) for the Training cards, early workout controls and the Measurements disclosure.

## Earlier approved Core-first reference

Its RPE rows/help and matching detailed presentation below are historical where superseded by the compact zone-first direction above. Its dose/count/duration/preparation rules, pace alternative and frozen-history behavior remain applicable.


The standalone [Core-first interactive reference](core-variants/index.html) and its [decision notes](core-variants/decision-notes.md) are the approved implementation reference for two Core cards, official C1 variant selection, RPE help, pace OR zone targets, shortcuts, initial C1.2/last selection and global 4/3-minute C1 warm-up/cool-down Settings for new starts. The latest explicit doses are SIT 7 × 30 seconds with 3-minute recovery (28:30 total), HIIT 5 × 3 minutes (30 min) and Threshold 3 × 6 minutes (31 min). C1 Personalise adjusts only repetitions within a 10–60-minute main set including recovery (SIT 4–18, HIIT 3–12, Threshold 2–7); warm-up and cool-down are excluded from that guard. Official defaults remain 7/5/3, and saved shortcuts retain their chosen count. C2 uses fixed target RPE 4 and a 20–120-minute slider in 5-minute steps (45 default), main equals total and no warm-up or cool-down. These are product guardrails, not evidence that every permitted maximal SIT dose suits every runner. See [the design decision](../decision.md) and [owning workout specification](../../knowledge/running-workouts.md) for conditions, frozen-history policy and remaining bounds.

This reference runs synthetic interactions only in browser memory, offline, using repository-relative local resources. It is not production code or native Android acceptance evidence. The older generic workout-builder/editor/favourite-numbering examples in the large gallery are historical, superseded by Core-first; their presence does not authorize arbitrary workout creation. Other preliminary gallery states and the separately approved Ghost scope retain their own conditions; the reader runtime hold remains unchanged.

In the large index.html gallery, the index and captions are review tools, not app UI. Clicking an action follows an anchor to a static example. No data changes; forms are read-only and switches illustrate states. No JavaScript, sensor access, Android permissions, GPS, storage, speech or export runs. Times and measurements are synthetic. The lock screen, notification shade and share sheet belong to Android and may look different on a phone. The map is deliberately a labelled placeholder.

<a id="använd-vid-implementation"></a>
## Approved launch trace reference

The [revision 31 launch trace](launch-trace/index.html) with the finer monochrome breaks supersedes revision 22's app-owned opening as recorded in the [approval](../decision.md#launch-trace-revision-31-approval). Simulated load and replay controls belong to the standalone study. The [UX specification](../../knowledge/ux-design.md#launch-trace-revision-31) owns Android behavior.

## Approved Work and early-end reference

The [revision 10 Work study](work-end/index.html) is approved for the compact Work surface, Training Settings gear and early-end confirmation. Its test data and playback controls are synthetic. See the [approval](../decision.md#work-and-early-end-revision-10-approval) and [owning UX specification](../../knowledge/ux-design.md#work-and-early-end-revision-10).

## Approved C2 chooser reference

The [revision 11 C2 study](c2-chooser/index.html) is approved for the one-card selection and compact workout options. See the [approval](../decision.md#c2-chooser-revision-11-approval) and [owning UX specification](../../knowledge/ux-design.md#c2-chooser-revision-11).

## Use during implementation

1. Read the corresponding product requirement and choose a screen ID below.
2. Reuse `--cx-*` tokens and HTML structure as starting points for small Razor components in the correct vertical slice. `.review-*`, `.gallery`, `.phone` and `.statusbar` are review frames only.
3. Move shared CSS and the embedded font to local app resources. Connect behavior to the shared session model; anchor links must not become workout logic.
4. Verify in the Android emulator and on Pixel against acceptance tests. HTML shows intent, not proof of background recording or Android integration.

<a id="vyer-och-kravkoppling"></a>
## Screens and requirements mapping

### Setup

| Screen | Screen ID | Requirement via product.md |
|---|---|---|
| [First launch](index.html#welcome) | `welcome` | Product and delivery; Android |
| [Permissions](index.html#permissions) | `permissions` | Integration, storage and errors – Android |

### Training

| Screen | Screen ID | Requirement via product.md |
|---|---|---|
| [Training](index.html#training) | `training` | Screens and layout; LOOP Core |
| [No personal favourites](index.html#empty-training) | `empty-training` | Screens and layout – Start a workout |
| [Manage favourites](index.html#manage) | `manage` | Screens and layout – Start a workout |
| [Reordered favourites](index.html#manage-ordered) | `manage-ordered` | Screens and layout – reorder favourites |
| [Delete confirmation](index.html#delete-workout) | `delete-workout` | Screens and layout – delete a favourite |

### Editor

| Screen | Screen ID | Requirement via product.md |
|---|---|---|
| [Choose workout type](index.html#workout-type) | `workout-type` | Workouts and statistics – continuous/interval |
| [Interval favourite](index.html#edit-intervals) | `edit-intervals` | Workouts and statistics 2–4; Feedback |
| [Distance intervals](index.html#edit-distance) | `edit-distance` | Workouts and statistics 2 |
| [Continuous favourite](index.html#edit-easy) | `edit-easy` | Workouts and statistics 1, 3, 4 |
| [Finish condition](index.html#edit-open) | `edit-open` | Workouts and statistics 1; Feedback – open finish |
| [Intensity target](index.html#edit-target) | `edit-target` | Workouts and statistics 3; Feedback |
| [One-off workout](index.html#run-once) | `run-once` | Screens and layout – one-off workout |

### Run

| Screen | Screen ID | Requirement via product.md |
|---|---|---|
| [Warm-up](index.html#warm-up) | `warm-up` | Workouts and statistics 4; LOOP Core |
| [Warm-up extended](index.html#warm-up-extended) | `warm-up-extended` | Workouts and statistics 4 |
| [Work interval](index.html#work) | `work` | Screens and layout – Training view; Workouts and statistics 2 |
| [Timed recovery](index.html#recovery) | `recovery` | Workouts and statistics 2, 6 |
| [Distance recovery](index.html#distance-recovery) | `distance-recovery` | Workouts and statistics 2, 6 |
| [Zone 2 run](index.html#easy-run) | `easy-run` | LOOP Core; Workouts and statistics 1, 3 |
| [Distance-based run](index.html#tempo-run) | `tempo-run` | Workouts and statistics 1, 3 |
| [Open finish](index.html#open-run) | `open-run` | Workouts and statistics 1; Feedback – open finish |
| [Open finish, no cool-down](index.html#open-no-cooldown) | `open-no-cooldown` | Feedback – open finish |
| [Manual pause](index.html#paused) | `paused` | Workouts and statistics 6 |
| [Automatic pause](index.html#autopaused) | `autopaused` | Workouts and statistics 6 |
| [Cool-down](index.html#cool-down) | `cool-down` | Workouts and statistics 4, 5 |
| [Cool-down extended](index.html#cool-down-extended) | `cool-down-extended` | Workouts and statistics 4 |

### History

| Screen | Screen ID | Requirement via product.md |
|---|---|---|
| [Saved locally](index.html#saved) | `saved` | Integration, storage and errors – Local database/Health Connect |
| [Interrupted recording](index.html#interrupted) | `interrupted` | Integration, storage and errors – process death |
| [Run history](index.html#history) | `history` | Screens and layout – History |
| [Empty history](index.html#empty-history) | `empty-history` | Screens and layout – History |
| [Run details](index.html#run-detail) | `run-detail` | Screens and layout – History; Workouts and statistics 5; AI export |
| [Easy run details](index.html#c2-detail) | `c2-detail` | LOOP Core; History; Workouts and statistics 1 |
| [Interrupted run detail](index.html#interrupted-detail) | `interrupted-detail` | Integration, storage and errors – interruption |
| [Phases and splits](index.html#splits) | `splits` | Workouts and statistics 1, 2, 5 |
| [Continuous splits](index.html#continuous-splits) | `continuous-splits` | Workouts and statistics 1 |
| [Recorded zones](index.html#zone-history) | `zone-history` | Workouts and statistics 5; WHOOP |
| [Recorded route](index.html#route) | `route` | Integration, storage and errors – Map |
| [Unavailable map](index.html#route-offline) | `route-offline` | Integration, storage and errors – Map; Workouts and statistics 7 |
| [Share run data](index.html#share) | `share` | Integration, storage and errors – AI export |

### System

| Screen | Screen ID | Requirement via product.md |
|---|---|---|
| [Share sheet boundary](index.html#share-sheet) | `share-sheet` | AI export |
| [Lock screen · warm-up](index.html#notification-warm) | `notification-warm` | Feedback – mini-UI |
| [Lock screen · work](index.html#notification-work) | `notification-work` | Feedback – mini-UI |
| [Lock screen · recovery](index.html#notification-recovery) | `notification-recovery` | Feedback – mini-UI |
| [Lock screen · paused](index.html#notification-paused) | `notification-paused` | Feedback – mini-UI |
| [Lock screen · cool-down](index.html#notification-cool) | `notification-cool` | Feedback – mini-UI |
| [Notification · open finish](index.html#notification-open) | `notification-open` | Feedback – mini-UI |

### Settings

| Screen | Screen ID | Requirement via product.md |
|---|---|---|
| [Settings](index.html#settings) | `settings` | Screens and layout – Settings |
| [WHOOP connection](index.html#devices) | `devices` | Integration, storage and errors – WHOOP |
| [Find a band](index.html#pairing) | `pairing` | Integration, storage and errors – WHOOP |
| [No band found](index.html#pairing-empty) | `pairing-empty` | Integration, storage and errors – WHOOP/Android |
| [Band disconnected](index.html#devices-disconnected) | `devices-disconnected` | Integration, storage and errors – WHOOP |
| [Personal heart-rate zones](index.html#zones) | `zones` | Integration, storage and errors – WHOOP; Workouts and statistics 5 |
| [Zone validation](index.html#zone-error) | `zone-error` | WHOOP – ordered boundaries |
| [Audio coaching](index.html#audio) | `audio` | Feedback during workouts |
| [Distance audio summaries](index.html#audio-distance) | `audio-distance` | Feedback; Acceptance tests 2.4 km |
| [Health Connect settings](index.html#health-settings) | `health-settings` | Integration, storage and errors – Health Connect |

### Export

| Screen | Screen ID | Requirement via product.md |
|---|---|---|
| [Export pending](index.html#export-pending) | `export-pending` | Health Connect – safe retries |
| [Export needs permission](index.html#export-action) | `export-action` | Health Connect – changed permissions |
| [Export complete](index.html#exported) | `exported` | Health Connect; Health Connect → WHOOP |

### Errors

| Screen | Screen ID | Requirement via product.md |
|---|---|---|
| [Permission denied](index.html#permission-denied) | `permission-denied` | Integration, storage and errors – Android |
| [Distance requires GPS](index.html#distance-blocked) | `distance-blocked` | Android – distance required |
| [Sensor loss in a run](index.html#sensor-loss) | `sensor-loss` | Workouts and statistics 7; WHOOP |
| [Distance phase with GPS loss](index.html#distance-wait) | `distance-wait` | Workouts and statistics 7 |

<a id="granskningskontroll"></a>
## Review checks

[Static mockup review](../../.github/workflows/mockups.yml) uses Chromium on GitHub Actions. The check opens the file offline and checks broken anchors, duplicate IDs, the embedded font, scripts and external requests. It measures horizontal overflow at 360, 390, 700, 1024 and 1440 px, follows Start C1 to warm-up and saves representative screenshots and `report.json` as the `mockup-review` Actions artifact. An approximation of 200% text scaling is reported separately; it does not replace Android system text scaling or TalkBack.

Local equivalent with Node and Playwright installed: `node design/mockups/verify.cjs`. `PLAYWRIGHT_MODULE` can select a separate installation; `PLAYWRIGHT_CHANNEL` can select an installed browser such as `chrome` instead of Playwright's bundled browser. Screenshots and the report are written to `design/mockups/qa/` and must not be committed. Record actual local and Actions results in the PR; browser availability depends on the environment. The verifier also follows Ghost route entry, return to session details, and the pause action in each live reference mode. The same CI job also runs `verify-integrations.cjs` and `verify-ghost.cjs` for the approved portable references.

### Present a study for a decision

In the existing design handoff, identify actual data/provenance limits and explicitly required selectable states before broad capture. Check one representative normal-size and 200% view with the longest realistic value first. UX and requirements own this check, consulting the developer or architect where stored facts constrain the presentation; retain the resulting evidence in the same handoff.

Before asking the product owner for a decision, the lead ensures the current interactive study is opened and verified through the intended presentation environment/path, including its relevant navigation/actions and local assets. Bind the request and decision to the version actually shown, using its commit or content identity; preserve earlier bindings and identify later transformations rather than silently presenting a different version as the reviewed one. Use focused changed-state checks during iteration, then a current final binding at review, with unchanged evidence reused only within its valid input/scope. Browser/static evidence does not establish native Android behavior and does not waive required CI or runtime acceptance.

The lead opens all owner-review materials directly in Codex, including HTML, PDF and images, and retains the matching reference link/revision. A link or queued open request alone is not evidence that the material was visible. See the [current review handoff](../../docs/team-workflow.md#current-review-handoff) and the follow-up in [#68](https://github.com/simlindahl/loop-cx/issues/68).

<a id="licenser"></a>
## Licenses

Space Grotesk: [SIL Open Font License](FONT-LICENSE.txt), the full variable font from `google/fonts/ofl/spacegrotesk/SpaceGrotesk[wght].ttf`. Material Icons: [Apache 2.0](ICON-LICENSE.txt), the same icon shapes as `design/icons/`. Do not change icon shapes to create a custom icon library.

## What is LOOP? · approved reader reference

Review [the complete English guide](../../knowledge/what-is-loop.md) and [review brief](../../docs/loop-knowledge-review.md) alongside these representative excerpts. Open the gallery locally, select Settings, then What is LOOP? Simon approved the six reader screens at revision `4a4c971` on 13 November 2026; [conditions](../decision.md#what-is-loop--content-and-layout-review) apply. App implementation remains on hold.

| Screen ID | Review purpose |
|---|---|
| `loop-about` | Introduction, Get started and optional paths |
| `loop-start` | Four-part scrolling reading guide |
| `loop-workouts` | Complete rotation overview |
| `loop-strength` | Representative S1 card, safe limits and home examples |
| `loop-learn` | Dose, evidence and recovery context |
| `loop-sources` | Offline explanations with optional external sources |

All map to **LOOP knowledge — review proposal** in [the reader specification](../../knowledge/loop-knowledge.md). The reader is not a setup wizard and records no progress. Long frames represent scrolling content; Android scroll, back navigation and TalkBack remain future implementation checks.

<a id="ghost-run--preliminärt-tillägg"></a>
## Approved Ghost Run reference

A separate feature from Training; save a continuous main set from session details. All examples are synthetic. The map sketch uses original example geometry, not real map data or working navigation. The race clock and route measurements continue during training pause. Only year best and personal best are supported. The [twenty-one-state Ghost reference](ghost-run/index.html#ghost-routes) is now owner-approved under its [decision and limits](../decision.md#ghost-layout-approval). It supersedes the matching earlier gallery layouts and includes blocked route saving. The table below maps the historical twenty-state gallery context; use the portable reference for current implementation direction.

| Screen | Screen ID | Requirement |
|---|---|---|
| [Ghost Run](index.html#ghost-routes) | `ghost-routes` | Ghost Run |
| [Your routes](index.html#ghost-empty) | `ghost-empty` | Ghost Run |
| [Save route to Ghost Run](index.html#ghost-save) | `ghost-save` | Ghost Run |
| [Park loop](index.html#ghost-choose) | `ghost-choose` | Ghost Run |
| [One run. Both records.](index.html#ghost-same) | `ghost-same` | Ghost Run |
| [Set your year best](index.html#ghost-no-year) | `ghost-no-year` | Ghost Run |
| [Race year best](index.html#ghost-ready) | `ghost-ready` | Ghost Run |
| [Race personal best](index.html#ghost-ready-pb) | `ghost-ready-pb` | Ghost Run |
| [Set first time](index.html#ghost-ready-first) | `ghost-ready-first` | Ghost Run |
| [Ghost Run](index.html#ghost-live) | `ghost-live` | Ghost Run |
| [Ghost Run](index.html#ghost-live-pb) | `ghost-live-pb` | Ghost Run |
| [First time this year](index.html#ghost-first-live) | `ghost-first-live` | Ghost Run |
| [Training paused](index.html#ghost-paused) | `ghost-paused` | Ghost Run |
| [GPS uncertain](index.html#ghost-uncertain) | `ghost-uncertain` | Ghost Run |
| [Return to the route](index.html#ghost-off-route) | `ghost-off-route` | Ghost Run |
| [New year best](index.html#ghost-result) | `ghost-result` | Ghost Run |
| [Attempt saved](index.html#ghost-unverified) | `ghost-unverified` | Ghost Run |
| [End this attempt?](index.html#ghost-abandon) | `ghost-abandon` | Ghost Run |
| [Lock screen · Ghost Run](index.html#ghost-lock) | `ghost-lock` | Ghost Run |
| [Move to the start](index.html#ghost-not-ready) | `ghost-not-ready` | Ghost Run |

## UX review proposal · issue #38

The gallery still contains 90 static screens. The review index is collapsed initially and groups Ghost Run with the other screen groups. Alternate-state links are outside the phone frames so review navigation cannot be mistaken for app controls. The count and navigation describe the actual gallery; they add no product destinations.

The historical #38 review proposed corrections: return from its route list to Training and from Save route to the source run details; show the existing Pause training action in every live reference mode; remove ghost/runner positions from pre-start route overviews, remove the ghost from first-time recording, and show the runner off-route when comparison is unavailable; let comparison rows wrap at word boundaries with enlarged text. Alternate-state links still let reviewers inspect automatic finish, GPS recovery and missing-reference examples. The shared paused screen is a representative state; runtime navigation must retain the selected reference rather than copying a static anchor's example opponent.

At that historical review, these corrections were proposals rather than detailed-layout approval. They do not change workout rules, create new main tabs or alter the approved revision 5 core layout. The six approved LOOP reader articles and guide content remain unchanged. The later twenty-one-state approval above now supplies the layout decision; runtime implementation and physical acceptance remain separate. Review evidence and limitations belong in the PR for #38; static Chromium layout, keyboard and text-scaling checks do not establish Android/TalkBack or outdoor acceptance.

## Approved neutral palette

For a visual change, link the relevant screenshots or local presentation/artifact manifest from the PR's [current review handoff](../../docs/team-workflow.md#current-review-handoff), with the tested revision, approval status and static/runtime limitations. Select affected screens and states; this does not require a new capture of all 90 screens. The HTML, owning specification and design decisions remain authoritative; a local contact sheet is presentation material.

Compare Training, Work, Settings, the LOOP reader and Ghost Run against the previous gallery revision. The approved palette removes green undertones from backgrounds, surfaces, text, dividers and the illustrative map. It keeps one lime accent for action and current-state emphasis, while workout codes, wordmark and historical bars become neutral. Layout, labels, navigation and approved reader content are unchanged. The exact palette and neutral launcher background are recorded in design/decision.md; approved loop geometry is unchanged. Decorative dividers do not replace sufficiently contrasting functional control boundaries; see the specification.

## Motion implementation dependencies

All seven motion studies are approved for implementation under the [canonical motion contract](../../knowledge/ux-design.md#approved-motion-and-interaction-system) and [decision](../decision.md#motion-studies-0107--13-november-2026). The original study's narrower starting recommendation is historical. This table maps approved patterns to real surfaces; it neither adds mockups to the 90-screen gallery nor declares their runtime behavior delivered.

| Study | Real operation/view and delivery dependency |
|---|---|
| 01 · Press | Existing Core start and training actions; preserve immediate commands and full hit areas |
| 02 · Phase/state | Real service-owned phase/pause changes; avoid effects on every timer tick |
| 03 · Navigation | Actual destination changes; full Training/History/Settings navigation must exist, with no fake tabs |
| 04 · Disclosure | Actual approved details/forms; favourites/history surfaces depend on their implementation, and reader runtime remains held |
| 05 · Determinate progress | Only a real known value/denominator; no fake loading, sensor values or invented product operation |
| 06 · Result feedback | Actual confirmed operation outcome; history/export/results depend on those operations and cannot claim success from animation |
| 07 · Coordinated entrance | Real approved view/state groups, up to three; missing or preliminary screens remain dependent on their existing delivery/design gates |

Browser motion studies are static/interactive reference evidence, not Android text scaling, TalkBack, frame pacing or battery acceptance. Apply the existing exact-head review workflow; do not ask again for approval of the already approved seven-pattern family.
