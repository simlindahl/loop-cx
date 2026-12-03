<a id="loop-cx--designbeslut"></a>
# LOOP Cx · design decisions

<a id="gällande-beslut"></a>
## Current decision
Revision 5's approved layout with the Basalt palette chosen by Simon on 13 November 2026. Space Grotesk, Material Icons, a dark default theme and English apply. Colors and roles are specified in [the design specification](../knowledge/ux-design.md#basalt--approved-colors). The [HTML gallery](mockups/index.html) uses the approved neutral palette recorded below. The color choice does not change workout rules or layout.

<a id="statiskt-underlag-för-hela-appen"></a>
## Static reference for the whole app
At Simon's request on 13 November 2026, the [HTML gallery](mockups/index.html) is the ongoing visual reference instead of new PDFs. [Reading guide and requirements mapping](mockups/README.md). The palette, typography and approved revision 5 hierarchy still apply. New screens, states and detailed layouts remain preliminary unless explicitly approved in this record; requesting mockups does not approve their design. Android-owned surfaces are illustrations, not a promise of exact rendering. PDF mockups were removed at Simon's request on 13 November 2026. Earlier revisions remain in Git history.

<a id="historik"></a>
## History
Simon approved the product name, C1/C2 direction, Minimalist Material Design, Material Icons and Noto Sans. The visual design in Lopp-mockups.pdf awaits approval before implementation. Revision 1 remains in Git history.

Simon requested changes to revision 2's palette and layout. English in v1 is approved. Revision 3, Track, explores two views in LOOP-Cx-direction-3.pdf and awaits review.

Revision 4: a dark default theme was approved. Two views in LOOP-Cx-direction-4.pdf propose Barlow Semi Condensed with Noto Sans. Awaiting visual approval.

Revision 5: Simon chose Space Grotesk for all app-owned UI. A dark theme, English and Material Icons apply. Simon approved the layout as the implementation baseline on 12 November 2026. Reference: design/LOOP-Cx-direction-5.pdf in commit 12747f7.

## What is LOOP? · content and layout review

13 November 2026: Simon requested an English guide draft and Settings → What is LOOP? mockup before app code. Approved scope: offline reading, complete Core, four-part Get started, optional deeper learning, no separate main tab and no wearable requirement for following the guide. The [review brief](../docs/loop-knowledge-review.md), [guide](../knowledge/what-is-loop.md) and new `loop-*` gallery screens are **preliminary**. Basalt and the existing typography remain. Neither the detailed layout nor final training copy is approved. At that review stage, repository and Projects visibility remained private; no runtime changes were authorized. The later publication decision below supersedes only repository visibility.


### Approval and implementation hold

Simon approved the English guide and six `loop-*` reader mockups in PR #33 at commit `4a4c97170c858c2206b507b0cd9296795b5ccc84` on 13 November 2026. This supersedes the preliminary status above for this material only. Approval covers the audience and tone, practical workout instructions and home alternatives, Settings → What is LOOP? → Get started flow, and amount of optional learning. The phone frames are representative excerpts; the complete guide is the content baseline.

Simon separately authorized final review and merge of PR #33. App code remains on hold pending a separate instruction to proceed. The implementation split is now defined by the [roles and decision-making rules](../AGENTS.md#roles-and-decision-making); no new split agreement is needed. Static approval does not establish Android navigation, TalkBack, physical exercise safety or outdoor readability. The later approved publication made this repository public; the Project and private source remain private. See [publication review](../docs/publication-review.md). This supersedes the earlier repository-visibility restriction only: the reader runtime hold remains unchanged.

<a id="loop-content-ownership-refresh"></a>
## LOOP content and ownership refresh · 14 November 2026

Under [#97](https://github.com/simlindahl/loop-cx/issues/97), Simon requested clearer WHY, assumptions and deliberate tradeoffs in What is LOOP?, migration of the four generic LOOP source texts into this repository, and a canonical system explanation of optional competition/self-competition/Ghost. The [LOOP system reference](../knowledge/training/system.md) is the proposed general training-rule owner; the [guide](../knowledge/what-is-loop.md) is its pedagogical projection. [Migration scope and provenance](../docs/loop-source-migration.md) exclude personal event goals, results and organizer context and leave the private pointer/wrapper change for a separate PR.

These are content directions, not approval of the final revised wording or a new reader layout. Keep the prior `4a4c971` approval as the historical baseline. Get started stays actionable, with short rationale and visible critical safety guidance; deeper theory/evidence belongs in optional learning/reference. Reader runtime remains on hold pending a separate instruction. General training doses do not change through this migration, and archived plans/raw/export data are not rewritten.

Simon separately directed removal of RPE from app presentation in favor of zone-based effort guidance and exploration of reduced vertical scrolling. The revised reader draft follows the no-visible-RPE direction. The [#96](https://github.com/simlindahl/loop-cx/issues/96) app contract and concrete layout remain separate: no new official zone defaults, pace-retention decision, live-data hiding or production change is inferred from this text request. Earlier app clauses remain delivered/historical context until that bounded replacement is approved and implemented.

Subsequent #97 feedback first required substantially deeper, independent training theory. Simon then explicitly replaced the overly formal academic presentation with a professional, evidence-based training reference and advanced practical programming, approximately 6/10 formality. The audience is informed athletes, coaches and practitioners; the voice should be authoritative, explanatory and coaching-oriented, with engaging continuous prose and useful set/repetition/rest tables. Remove journal-style framing and repetitive study-method/sample-count/caveat paragraphs while preserving substantive physiology, precise near-claim citations, the full reference list and consequential uncertainty. This is a genre change, not a request for new research or programming changes.

The reference remains about the training system only, without product/feature/implementation links or migration framing. Generic voluntary self-competition remains a training rationale, not Ghost-feature rules. Product and guide links may point to the reference one-way; source provenance stays in the migration record. Preserve calisthenics as the primary strength method, loaded RDL as its deliberate complement, technical failure as simple autoregulation with qualified low-volume evidence, and all practical doses/order/progression/safety. The direction authorizes this prose revision, not approval of its final wording or new reader layout. The reader runtime hold and paused delivery goal remain unchanged.

<a id="essens-foundation-for-loop"></a>
## ESSENS as LOOP's foundation · 15 November 2026

Simon approved the training-reference content at `6184542cd1377e6bf442c4d4dcdeb39b04716931` (system blob `5b58ea67105d260dd4fcd7d128152dd39f242cfe`). He then supplied ESSENS and clarified the intended relationship: LOOP should be permeated by and built on ESSENS, **not migrated or renamed to ESSENS**. The briefly proposed identity replacement is superseded; no such migration or rename was performed.

The authenticated source was read at version 4, commit `ea16ad9c96734dc0a0c81ff8a32d7c574083650f`. Its minimalism, Pareto and humor principles guide meaningful simplicity, useful effort, warmth, self-distance and enjoyment. Explicit training/software examples support easy starts, movement joy, the simplest adequate solution and real user benefit. These are values, not scientific validation, numerical efficacy claims or new workout prescriptions.

Apply the foundation in the system reference, explanatory guide, product/UX priorities and LOOP-specific team principles. Preserve training doses, research qualifications, safety, honest measurements and optional self-competition. Do not infer new features, compulsory reflection, a new visual identity or technical identifiers. The existing LOOP identity, M2 transition boundaries and reader runtime hold remain; the source does not authorize a reader implementation or change the Site's ownership/audience. [Provenance and boundaries](../docs/loop-source-migration.md#essens-source-and-boundary) remain outside the independent training reference.

## Ghost Run · 13 November 2026

Simon approved a separate feature with routes saved after continuous workouts and racing only against year best or personal best. The race clock continues through all stops and pauses; a pause alone does not disqualify. On 13 November, mockup additions were requested before specification and the feature was added to overnight work. See the [Ghost Run specification](../knowledge/ghost-run.md) and mockups/index.html#ghost-routes. The 20 new states are preliminary. These product rules are approved; detailed layout is not approved for app UI or integration prototypes. Existing Basalt decisions apply.

## Android launcher icon · 13 November 2026

Simon approved the concrete launcher preview, revision 1, and authorized native integration and a data-preserving phone update on 13 November 2026 (issue #37). The originally approved mark is a continuous running-track loop tilted 35 degrees, with Basalt background `#10120F` and accent `#C4DA73`. The neutral approval below supersedes only that background color. Keep the original 108 × 108 layered geometry and its central safe area; do not add a second foreground padding step. Android controls launcher masks and themed coloring.

Original revision 1 SHA-256 identities (background and preview superseded by the neutral approval below): foreground `0A8D12E031F7E0366AB1598686371F9AAC57A000FA9FA9388956B60F9AFE79F6`; background `86A2D9A7AFD7C53EA0F59FA53B0C144ED40543A0560FAA8588CF0A85F03295ED`; preview `C6CEB661833BF044A437DDF5447808C3AA242C90348CCE010E2629A81A802755`. The production sources are `src/LoopCx/Resources/AppIcon/appicon.svg` and `appiconfg.svg`. Verify generated Android resources and the installed icon against the approved preview. Themed-launcher behavior is not established by standard icon verification.

Approval is limited to the app icon. It does not approve a wider UI redesign, Ghost detailed layouts or the held What is LOOP? app implementation. Preserve package identity, signing compatibility and existing run data; do not uninstall to refresh launcher artwork.

## Neutral Basalt approval · 13 November 2026

Simon approved the exact neutral palette and launcher background shown in the review: ‘Godkänn palett och ikonbakgrund’. Approval covers the [canonical color table](../knowledge/ux-design.md#basalt--approved-colors), including #111111 background, #1C1C1C surface, #F2F2F2 primary text, #ADADAD secondary text, #505050 decorative dividers and the unchanged #C4DA73 single accent. Review material: PR #40 at commit `2b690b47d47693104b1b49cbc98136cc8e18c1de` and its neutral UI/launcher previews. This supersedes the earlier green-tinted base colors and the launcher's #10120F background only.

The approved continuous forward-tilted loop geometry, foreground color, 108 × 108 layers, native integration authorization and data-preserving phone update remain. Regenerate and verify icon assets for the neutral background; the original background/preview hashes above identify historical artwork. Keep #505050 decorative; functional control/state cues require the contrast described in the specification. This color approval does not approve Ghost detailed layouts, release the What is LOOP? runtime hold or change any other product/design condition.

Neutral native artwork SHA-256: background `711099AF8751DDA5F2C370699E7C615B535053356FEE6D9B0F55E3C8A6768FA3`; foreground remains `0A8D12E031F7E0366AB1598686371F9AAC57A000FA9FA9388956B60F9AFE79F6`. Apply the approved #111111 background to both the SVG layer and MauiIcon color metadata; preserve all foreground geometry and sizing.

## Health Connect diagnostic rationale — 13 November 2026

Simon explicitly approved the exact offline **About this test** page and English text before implementation, against main `193fb70909737011016a50e8bce5ee1a1980e2d7`. The reviewed local artifacts are `artifacts/design/health-connect-rationale-proposal.html`, its normal/text200 PNG previews and `health-connect-rationale-decision.md` in the shared LOOP Cx workspace. This approval covers only the debug, dedicated account-free emulator compatibility probe: existing neutral Basalt, locally bundled font, four explanatory sections, scrollable text and one Back action finishing to the caller. It grants no production health-export policy or personal-phone write authority. Normal exports remain disabled. Native permission routing, text scaling, Back behavior and alias protection require verification; the static preview is not that evidence.

## Motion studies 01–07 · 13 November 2026

Simon explicitly approved the complete seven-study motion proposal and exact values, superseding the earlier 01–02-only starting recommendation. The shared local review material is `artifacts/design/motion/LOOP-motion-forslag.md` and `LOOP-motion-study.html`, based on `193fb70`; [#62](https://github.com/simlindahl/loop-cx/issues/62) records the owner decision. The [canonical motion contract](../knowledge/ux-design.md#approved-motion-and-interaction-system) owns values, reduced motion and runtime acceptance; [mapping](mockups/README.md#motion-implementation-dependencies) owns real-surface dependencies. No new general approval checkpoint is required before implementing the approved family. New material layouts still require their existing approval; absent product operations, reader runtime hold and preliminary Ghost layouts are not approved by this motion decision. Motion is not implemented merely because the studies and decision exist.

## Final C1 preparation decision · 13 November 2026

Simon explicitly decided to **retain the existing C1 app default: 10-minute warm-up and 5-minute cool-down**. Five 3-minute work efforts and four 2-minute recoveries remain a 23-minute main set and 38-minute total, matching the training-source dose. This final owner decision supersedes the earlier request for 3/2-minute app defaults in [#65](https://github.com/simlindahl/loop-cx/issues/65). That provisional implementation was not delivered or merged; its preserved work does not authorize future delivery. The current app already matches the final decision: no factory, template revision, stored plan, runtime or installation change is required. Do not revive the superseded 3/2 authorization in a later chat; a new change would require a new owner decision. This records the choice without claiming that research established universally optimal preparation durations.

## Official C1 revision 2 · 13 November 2026

In [#70](https://github.com/simlindahl/loop-cx/issues/70), Simon explicitly chose **8-minute warm-up and 4-minute cool-down as official C1**, replacing the preceding 10/5 default decision. Five 3-minute work efforts and four 2-minute recoveries remain 23 minutes; the new official total is 35 minutes. This updates the training guide as well as the app default and is an owner programme decision, not a claim of scientifically optimal preparation durations.

New C1 plans use template revision 2; existing active/saved revision 1 plans remain 10/5 with 38 total/23 main, and old unknown metadata stays unknown. C2 remains 45 minutes at target RPE 3 with no preparation. Global Settings may override C1 preparation defaults for new starts, resolved and frozen with the original plan; there are no per-run preparation options. This small delivery changes the official default, not a Settings editor/storage implementation.

The latest Core-first direction allows bounded C1/C2 personalizations rather than an arbitrary workout builder. Earlier generic builder/flow/numbering approvals and unmerged Time/Distance/Open prototypes are held pending the Core-first redesign; preserved work is not shipping authority. This supersedes the earlier 3/2 request and the subsequent keep 10/5 decision for current official C1 only, without rewriting historical runs. Reader runtime/design holds, identity/signing and physical acceptance remain in force; no phone update is authorized by this decision alone.

<a id="core-first-approved-variants"></a>
## C1 official variants and Core-first design · 13–14 November 2026

Simon clarified C1.1 as maximal SIT, C1.2 as aerobic HIIT and C1.3 as threshold intervals. The [owning specification](../knowledge/running-workouts.md#c1-variant-purposes-and-evidence) records the approved final doses and research limits: seven 30-second SIT efforts/six three-minute recoveries at RPE 10/2; five three-minute HIIT efforts/four two-minute recoveries at 7/3; three six-minute threshold efforts/two three-minute recoveries at 6/3. Shared preparation is 4 minutes up/3 minutes down, with runtime extension/skip retained. Default main/total times are 21:30/28:30, 23/30 and 24/31 minutes. These latest decisions supersede controlled 1:1/30:30 C1.1 proposals, earlier SIT counts/recovery, seven-minute threshold efforts and earlier differing or 6/3 preparation proposals. The guide and specification agree. High-zone minutes remain a follow-up aim, not a stop condition or physiological guarantee.

Simon explicitly approved the interactive Core study's design direction and choices: two Core cards; compact C1 variant selection; nearby short RPE dialog; target pace or heart-rate zone; saved shortcuts; initial C1.2 and retained last selection; one global C1 preparation Settings pair resolved at each new start, including existing shortcuts. Earlier started/historical plans stay frozen. The reviewed study was `core-variants/index.html`, SHA256 B86EEF1771FE49F2FE23BA3626A8FA16150395587B933D16F2A8375CCF51988B, with script AAACD3E71776B312A16ECD683890E9370214236B20DE5D45A750666CFC654378 and notes 84479C044744E4A06C1823BFA05DD4CD0E5B1FC3F357ADD2D1D9E91753F17E6D. The subsequent explicit SIT dose/recovery and six-minute threshold changes update content within that design; they do not require reapproval of the same layout. The repository's [Core study reference](mockups/core-variants/index.html) preserves the approved direction with those content corrections.

This approves the bounded Core-first flows, not the old generic builder or every gallery screen. RPE is visible/read-only initially; the accessible information dialog explains the relevant variant. Simon corrected C2 target RPE from3 to4 and then replaced intermediate presets with a20–120-minute slider in five-minute steps, default45. He also explicitly authorised C1 repetition-count selection with10–60minutes planned MAIN SET INCLUDING RECOVERY (preparation excluded), clarified in direct response. This gives SIT4–18 reps/default7, HIIT3–12/default5, threshold2–7/default3. Work/recovery times and fixed RPE remain unchanged. The counts/slider reuse the approved compact adjustment surfaces; this does not approve an arbitrary phase/unit builder. C2 retains no preparation; legacy revision1/RPE3 plans stay frozen. The current app's delivered C1 revision2 and immutable history remain unchanged until separately reviewed implementation; design approval is not runtime acceptance. Other reader/Ghost holds, identity/signing and physical gates remain in force.

## Autopause state and controls conformance · 13 November 2026

The team lead adopted UX's bounded mapping to implement the existing requirement to distinguish automatic/manual pause and preserve manual precedence in PR #73. This is conformance within the existing active-run surface/action group and styles, not approval of a new layout, information architecture or preliminary gallery screen. Auto shows **Autopaused**, **Move to resume automatically.**, existing **Resume** and secondary **Pause manually**; Manual shows **Manually paused**, **Use Resume to continue.** and **Resume**. Keep the current phase and frozen values. Standard Android notification titles/text/actions distinguish the same states. The old gallery's five-second explanatory copy is not adopted. Actual tap-to-manual behavior, notification text/actions and reachable ≥48 dp controls at large text require new native evidence; backend-only ADB promotion is insufficient.


Paused notification action priority: Manual shows Resume only; Auto shows Resume and Pause manually. Preparation +1/skip notification actions return while running, avoiding four actions being truncated by the system. Existing app preparation commands remain unchanged. Standard notification subtext retains phase/countdown while title/body explain pause reason. This is the lead-confirmed bounded state mapping, not a new Core dose or layout approval.

## M2 identity and fresh installation · 14 November 2026

Simon explicitly chose full technical as well as visible LOOP naming, then removed the migration requirement because he is the only installed user and accepts reinstallation. The [owning M2 roadmap](../knowledge/loop-core-roadmap.md#rename-at-the-start-of-m2) now requires a consistent technical rename and verified fresh installation after M1 acceptance, without a local-data bridge or history/settings import. This supersedes the prior data-preserving package-transition gate for the M2 rename only. No actual rename or app removal is performed by this specification update.


## Global Core preparation opt-out · 14 November 2026

Simon explicitly chose 1–15 whole minutes for each global C1 preparation phase, with independent opt-out: Off stores 0 and omits that phase from the resolved new plan. Defaults remain 4/3. This is one global Settings pair applying at every future C1 start, including saved shortcuts; no per-run preparation switch. C2 never inherits preparation. Started/historical plans remain frozen and +1/skip apply only to existing runtime preparation phases. This replaces the reference's earlier unresolved zero/bounds note.


## Timed workout without GPS · 14 November 2026

Simon explicitly approved a user-started ongoing workout timer without GPS. On Android14+, use eligible Location only with granted location access and enabled location; otherwise declare/select Special Use with a truthful subtype for ongoing timed workout phases and visible notification while locked. This adds no health/BLE runtime permission and does not fabricate a device connection. Unknown GPS is not standstill or zero distance. Native denied/disabled checks remain required. Future Google Play Special Use review is an obligation, not guaranteed approval; M4 distribution/payment discovery does not waive it. Human-facing shared labels use **Warm-up and cool-down**, never preparation as the name of cool-down; historical decisions/serialized contracts remain unchanged.

<a id="m1-integration-approval"></a>
## M1 Settings, audio, sharing and recovery approval · 14 November 2026

Simon explicitly approved all four presented groups: Settings HR connection/zones/audio; History, Health Connect and JSON sharing; Core/shortcut audio policy; and interrupted-recording/storage-error flows. His latest conditions require brand-neutral Heart-rate connection, the two-input HRR calculation/preview and clear actionable-versus-static detail rows. The Settings and History references below preserve the approved phone contents with portable repository-relative resources; review-status text outside the phone frames records approval rather than adding product behavior.

The former manual-zone editor is superseded by entered resting/maximum HR and a read-only calculated preview. The current requested presentation uses a proportional reserve bar and always-visible exact-BPM legend rather than input-like results. At the owner's subsequent explicit request, the bar and small decorative legend swatches use the [local zone-chart color exception](../knowledge/ux-design.md#heart-rate-zone-preview-colors); the preceding neutral-bar presentation is historical. Only the two source values are editable. These visual revisions change no calculation, rounding, saved-input or frozen-history policy. The [integration owner](../knowledge/integrations-data.md#personal-heart-rate-zones) defines those rules; no exact WHOOP calibration/import or medical acceptance is claimed.

The five-minute audio default and previously proposed summary/coaching interpretations are now product decisions. Their single normative owner is [Audio configuration and coaching](../knowledge/running-workouts.md#audio-configuration-and-coaching). Earlier illustration values were not prior authority. Existing Core warm-up/cool-down defaults and historical runs remain unchanged.

Implement the identified existing Settings/History/detail/Work surfaces and behavior without another approval of the same direction. Real permissions, provider acknowledgement, retry/idempotency, persistence, accessibility and physical checks still need verification. No READ permission, server, account integration or automatic WHOOP credit is authorised. External links from a reference provide context and do not approve their destination layouts. Ghost details and the reader runtime hold were not included.

| Reviewed input | SHA-256 |
|---|---|
| Original four-group Settings HTML | `25a30a9bc9fe41e8ca04051f5b5048f9bd304aa380e5802619b8b2a762db0568` |
| Original four-group Settings script | `f3275fa3c8bb6c3ed3f2f1d86ee59fe2ea7781449b01748b58ac641f543101f5` |
| Latest requested HRR color presentation HTML | `95dc86967a58d8a36f94d9b04bd22bf59297e0a8cb5a8b7f29d71e43293c16e4` |
| Latest HRR color presentation script | `38552acf6b618f9e6688495a76a3720c50f96fafd2a3c0bd9ada732bd5e12c99` |
| Latest HRR color presentation stylesheet | `77dccf9c49727d930e61a8a8e5e01d7cf0060a69437079b78608b24d3fa298ee` |
| History/Health Connect/share/recovery HTML | `7b42aae5e282a8c26188c4f3e9f8b897d2af87d980280b56448644da711112b0` |
| Core/shortcut audio policy proposal | `d37bad7c4301212aff2a58b39625d3791f86f1f1c5fc0d42f831c7bc10bd5bcf` |

Current portable references: [Settings](mockups/settings-integrations/index.html) and [History/export/recovery](mockups/health-export/index.html), with their scope notes. Original review hashes identify the supplied inputs, not the later portable file bytes. Font bytes are reused from the existing app asset; replacing private absolute resource links, extracting shared-font CSS and updating review captions does not approve a different phone layout. Browser evidence remains static/synthetic, not native or provider acceptance.

<a id="ghost-race-identity-decision"></a>
## Ghost Run competitive identity · 14 November 2026

Simon clarified: “Ghost Run behöver särskiljas från Cx som en separat tävlingsfeature. RPE behöver i Ghost Run inte definieras/visas, och extra targets som tempo/pulszon är inte heller relevant – det är ju tävling!” The [Ghost owner](../knowledge/ghost-run.md#race-identity-and-applicability) now distinguishes race start/execution/history/export from Core/Cx identity, with no RPE or optional pace/zone targets. Measured HR/pace and race comparisons remain measurements.

This changes race identity and target applicability only. Completed-continuous main-route capture, immutable source C2 history, race-clock/reference/quality/pause rules and physical acceptance are unchanged. It does not broaden source eligibility or authorise a fake C2 template/RPE sentinel. This identity clarification and the four-group approval above did not themselves approve Ghost layouts; the subsequent concrete layout approval below supplies that decision. The reader runtime hold remains separate.

<a id="ghost-layout-approval"></a>
## Ghost Run detailed layout approval · 14 November 2026

After opening the concrete study, Simon replied “Ghost-förslaget ser bra ut!” to its layout question. This approves the identified twenty-one-state route/reference/start/live/pause/quality/result direction, including the blocked route-save state, uncertainty/off-route Pause training and End attempt actions, and the warning that stops/pauses count in race time. The reviewed HTML SHA-256 is `df9555cc62a38f1208399912a83d5fff2430c031ae8449db1f5bc3d00c3eba92`; the original race-identity binding described a proposal before this later response, not a continuing hold.

Use the [portable Ghost reference](mockups/ghost-run/index.html#ghost-routes) and its scope notes. This approval resolves the prior detailed-layout gate for these states only. It does not approve every gallery destination or any later material redesign. Race identity remains separate from Core/Cx, without RPE or optional pace/HR-zone targets; measured pace/HR remain measurements. Completed-continuous main-route eligibility and immutable source history are unchanged.

Original browser evidence comprises eighteen focused checks and eight visually inspected previews. Portable resource, DOM and CSS verification supports the reference transfer, not app/native/physical acceptance. Static maps/results are synthetic illustrations, not working Maps/GPS, actual Verified records or personal bests. Runtime service integration, real command/navigation behavior, quality thresholds, storage/retry, accessibility, locked-screen and physical acceptance remain required. No account, health permission/write, provider setup or reader-runtime release is implied; the reader hold remains unchanged; live-measurement motion has its separate subsequent approval below.

<a id="live-measurement-motion-approval"></a>
## Live measurements · visual direction approved 14 November 2026

After the latest interactive trend-animation revision, Simon explicitly answered “Godkänn den reviderade riktningen”. The [portable reference](mockups/live-metrics/index.html) and [source binding](mockups/live-metrics/decision-notes.md#version-actually-reviewed) preserve the version seen: original HTML SHA-256 `d77580cb31199580d198f7a7771d8fe93a60e4a3221c5ce3823031bd45df74f8`, CSS `a3474ea3580fcc000ce0aedba2c9ca0e0c2bd015daa2a5c4dd54f40e300c910f`, script `e19dee6aab23b15b1a6338f7e7f3840f18adabf0ee5276e71b2a6d684629e0c4`. Earlier approvals and original historical evidence are retained; this final direction replaces the state-change-only arrow alternative. Original evidence comprises sixteen focused checks and three visually inspected previews, not native acceptance.

The approved direction is stable BPM with a softly pulsing neutral right-hand heart, symbolic 60000/BPM rather than actual beat timing, and neutral Faster/Steady/Slower pace information. Faster/Slower arrows repeat restrained directional motion with speed linked to current running speed; Steady/reduced motion is static. Compare recent supported comparable pace rather than split accumulated mean. Fresh actual HR may keep pulsing during Manual/Auto pause; pace/trend becomes unavailable and stops its arrow. Invalid/unknown/hidden/pending states remain truthful and stop applicable effects. [UX](../knowledge/ux-design.md#live-measurement-motion) and [running workouts](../knowledge/running-workouts.md#pace-trend-direction) own the applicable presentation and comparison contracts.

The two 10-second windows, 5 sec/km deadband and arrow-duration clamp(sec/km × 4, 900, 1800) ms remain explicitly uncalibrated test proposals. Visual approval does not lock these production parameters or establish accuracy, measured cadence, ECG or real-beat timing. No app, GPS, sensor, permission, backend or recording change is delivered by this reference. Normal implementation/review, native lifecycle/accessibility and physical acceptance remain required. The existing reader runtime hold is unchanged.

## Expanded isolated Health Connect verification approval · 14 November 2026

Simon explicitly approved the presented three-record isolated Health Connect test and its exact Back-only English information copy. The current offline asset is [health-connect-rationale.html](../src/LoopCx/wwwroot/health-connect-rationale.html): title About this isolated Health Connect test, the presented synthetic-data paragraph and one Back action, reusing the existing Basalt/font/layout. This supersedes only the earlier exercise-only diagnostic scope/copy for this expanded test; the 13 November approval and its historical evidence remain attributed to that earlier exercise-only test.

Approval is restricted to the dedicated account-free API35 emulator emulator-5580 / LOOP_Cx_QA_API35_193fb70, no WHOOP or real data, and the fixed synthetic [version-1 fixture](../src/LoopCx/Features/HealthConnectExport/HCProviderVerification.cs). Payload SHA-256 is f60667a541e9c1fdb5845256201fe76a7f5c384f76571a043138bb38a61d1824. It contains one 2025-01-01 12:00–12:01 UTC running session (pause seconds 20–30), one synthetic 100-metre distance record and one HR record with synthetic 100/120-BPM receipts at seconds 5/15. Each type retains its dedicated client ID and version 1 on replay. Only WRITE_EXERCISE, WRITE_DISTANCE and WRITE_HEART_RATE are in scope. Readback/deletion/reconciliation is limited to the exact owned type/client IDs and source package, never broad history/time-range access or new READ permissions.

The existing fresh scope/hash token, runtime allowlist and version-2 settled-operation safeguards remain mandatory. Pending/unknown outcomes retain their marker and cannot authorize cleanup, a new insert or a claimed pass. The fixture remains DEBUG/synthetic and cannot become a normal eligible export or production ACK. This decision authorizes that test scope, not normal export UI, a phone test, general provider access or an implementation claim. Final merged-main composition, exact package/independent review and the lead's scheduled QA execution still precede any actual device/permission/provider action.

## RPE information-icon conformance — 14 November 2026

Simon requested a smaller, round information icon. Both existing Core RPE controls use the approved 22px circled information glyph inside an unchanged 48×48px transparent touch target. Their English accessible names, dialogs, trigger IDs, focus return and reduced-motion behavior remain unchanged. This is a correction to the approved Core reference, not a new layout or a change to RPE.

## Normal Health Connect prospective consent — 15 November 2026

Simon explicitly approved **Godkänn förslaget** against proposal `404314fa328fbd02e73d3286d7a7c4c0b0f6d7eb`. [The integration owner](../knowledge/integrations-data.md#normal-health-connect-delivery) records the approved prospective-start intent, denial/Off/re-enable behavior and faithful production privacy route; the existing M1 Settings/History WRITE-only layouts remain the visual baseline. This authorises implementation, not normal Release provider execution, permission changes, device operations, READ access, historical backfill or WHOOP credit. Positive normal provider acceptance needs the separately scoped execution plan/authority in [delivery acceptance](../knowledge/delivery-acceptance.md#normal-health-connect-delivery). The isolated DEBUG three-record fixture retains its separate approval and guards.

## Compact zone-first layout approval — 15 November 2026

Simon explicitly approved implementation of the corrected compact zone-first study for issue #96. The reviewed HTML SHA-256 is `0f543989848e325a32cdfee7eccf51bd832490c61bd036fcd64e2c856cd2ec43`, CSS `72929f6232b577914deaa2ca23d38af7871e24916f524324ec39fbdd1c01e674` and JavaScript `ec73b3b08080b4aaeab15bd2200f59ba66bae791fdc3b3826d077230139d0af4`. Required Main/Split and shortcut visibility are retained. This approval covers compact layout and RPE presentation removal, not inferred numerical C1 defaults, removal of the approved pace option or dose changes. Versioned reference promotion and runtime implementation belong to #96 after normal Health Connect delivery; this record adds no concurrent #96 app changes.

<a id="history-details-r4-approval"></a>
## Stored History detail approval · 15 November 2026

Simon explicitly answered “Godkänn de tre detaljvyerna” for **history-detail-map-r4**: Splits & phases, Time in zones and Route, including Main/Whole, unknown facts, 200% reflow and loading/error/gap/legacy states. The original frozen binding at `artifacts/design/history-detail-map/binding.json` identifies HTML SHA-256 `0d72bea9e24c55e3b6dda08482c56818adbef87af6c1978bcf7bc6179dd51520`, CSS `740f556e8615d97f767266ceefaee0b77996d841ffa3771a1ac71ea0ef3ce206` and JavaScript `65ecd9b621ca75da5e709f2b16d1e400e020315b5c7e5a0e10400d8904a3c6d9`. Original files and historical review evidence remain unchanged.

The [portable approved reference](mockups/history-details/index.html) changes only outside-app review status; resource paths already resolve correctly. This supersedes preliminary status for these three destination layouts only, not the wider gallery, reader hold or other feature states. Frozen split/zone facts and honest unavailable phase measurements remain governed by the [data contract](../knowledge/integrations-data.md); approval adds no inferred aggregates, targets or measurement rules. The illustrated route does not establish accepted distance, complete runtime-gap reconstruction or Ghost Verified quality. Legacy quality stays unknown. Google Maps SDK configuration/functionality, native accessibility/200% behavior, persistence and physical acceptance still require implementation and verification; missing key/network must not block recording, data or export. No SDK, key, billing, cloud or permission activation is authorized by this visual decision.

## Compact interval dose copy · 15 November 2026

Simon explicitly requested ordinary dose summaries such as `4 × 6:3 min` instead of separate work/recovery counts. Apply work:recovery notation to ordinary Core/shortcut summaries and matching maintained reference copy; same-unit minutes use `5 × 3:2 min`, mixed-unit SIT uses `7 × 30 sec:3 min`. This supersedes only that summary wording, not layout, planned N−1 recovery, durations, saved facts or detailed scientific phase explanations. The [workout owner](../knowledge/running-workouts.md#compact-interval-dose-presentation) records the rule. Earlier reviewed reference hashes retain their historical identity.

<a id="ghost-hc-explicit-end-eligibility"></a>
## Ghost HC eligibility for an explicitly ended Incomplete race

This entry records the owner's previously received approval in [issue 18](https://github.com/simlindahl/loop-cx/issues/18); it does not assign a new approval date. A positive-duration Ghost race explicitly ended with a known actual end is eligible for HC mapping while remaining Incomplete and creating no race record. Use actual accepted training distance and raw HR, frozen start consent and current required grants. Unknown-end Interrupted remains local/JSON, including after local saved-part confirmation; zero elapsed does not create a positive HC session. The [integration owner](../knowledge/integrations-data.md#ghost-health-connect-pure-projection) owns typed finality and frozen clock/measurement rules. This decision adds no provider execution authority or new UI/layout, and does not establish SDK/provider/physical acceptance.

## Core Splits r3 approval

Simon approved the exact r3 study for [#111](https://github.com/simlindahl/loop-cx/issues/111) and explicitly authorized implementation. Study anchor: `artifacts/design/splits-layout-study/index.html#split-decision-r3`. Reviewed HTML SHA-256 `21fd90e83ab4db60ab807a01ac2653c71cbd269805a928fb0f4002ef2f0169e3` and JavaScript SHA-256 `35f66af88040f423aa7438d53d61bb58c84c42aee1428cc277093bd0f5d16521`.

The decision covers [Settings and before-start display](../knowledge/ux-design.md#core-splits-settings) and the [Core split policy frozen at each start](../knowledge/running-workouts.md#core-split-policy). The layout proposals in [#112](https://github.com/simlindahl/loop-cx/issues/112) remain separate decisions.

## History and Ghost Maps SDK approval

Simon approved Google Maps SDK for Android for History Route and the separately scoped Ghost live map. The History slice applies the [existing exact r4 design](#history-details-r4-approval) and [stored Route contract](../knowledge/integrations-data.md#history-route-and-google-maps). Google supplies map content and LOOP renders the saved GPS overlay locally. The app retains offline recording, stored History and export.

Simon reserved Google Cloud activation, billing, API-key provisioning/use and applicable provider terms for separate clearance. The keyless implementation can proceed. Visible Google tiles and physical acceptance remain separate verification steps.

## Ghost English audio approval

Simon approved [#18](https://github.com/simlindahl/loop-cx/issues/18) short spoken route-deviation warnings and fresh optional comparison speech with an off default. Deviation warnings have priority and share the ordinary audio queue. The [Ghost audio cue contract](../knowledge/ghost-run.md#ghost-audio-cue-contract) governs source behavior and observable acceptance. The previously approved Ghost screens supply the existing race and pause presentation. A visible comparison control requires its own scoped design approval.

The preliminary Settings → Ghost audio study uses the existing Audio coaching pattern, with Spoken comparison off by default and Save applying to new races. Study HTML SHA-256: `243aedf88558790ade7fb66ec4dfc9ebf3633b6f910fb3b6c9ae3c4c91dc05ca`. Browser checks cover focus, keyboard operation and 200% text. The layout decision and Android acceptance remain pending.


## Core layout r2 approval

On 22 November 2026 Simon approved the three presentation directions in `splits-layout-study-r2` for [#112](https://github.com/simlindahl/loop-cx/issues/112): shorter Core cards, Pause/Resume immediately after phase and target, and consolidated measurement quality with numerical coverage in a disclosure. The historical `binding-r2.json` records the reviewed HTML SHA-256 `6688e6cc5ef973a32ea3e88f25d95ac55e786e53b39508581bc95742a6d216c4`, CSS `91c3e111375576d2c6e299999f4c124195c47cf1e7941b461d96c57465a72e3e` and JavaScript `c7e445c85598ad88142f6a5b4d8038235f753a1b8c80bad9f1bc7e9a51dda131`. The retained r2 notes and matching captures document these directions independently of the later r3 Settings study.

The [owning UX specification](../knowledge/ux-design.md#core-layout-r2) defines implementation and acceptance. The approval covers Core presentation. Workout rules, commands, recording and save behavior, and the separate r3 Settings design retain their existing contracts.

## Focused live-run and History layout

Simon approved the [focus study](mockups/live-focus/index.html) for local implementation on 30 November 2026. The reviewed standalone HTML has SHA-256 `66caabdcc2448a6fabc1caf0c11c0041a7f8ac59c46b87c9f982248d46659c81`. The repository copy removes one trailing space in the embedded font licence (SHA-256 `8b563def6ce584c8d151cba290d2c93745d69668bb3f7e41bd1e969dca0cf032`). It uses synthetic data; the approval is for layout and hierarchy. Native verification remains separate. [UX](../knowledge/ux-design.md#focused-run-layout) owns runtime presentation.

## After-run layout approval

Simon approved local implementation of the [after-run study](mockups/after-run/index.html) on 30 November 2026. The reviewed standalone HTML SHA-256 is `a5ea8eff945b29b81e11ef55b05ce258aac1b7e35ba6d889c0d60a02d465fc52`. The repository copy removes one trailing space in the embedded font licence (SHA-256 `d8c1d3a0e327a21108938f7854f6a17ed3562e3f648eae4bc15d5601fe750b58`). The synthetic examples approve the finish, saved run and Run details hierarchy. Actual recording, storage, export and Ghost eligibility retain their owning contracts. The [UX specification](../knowledge/ux-design.md#after-run-layout) defines observable behavior.

## Workout visualizations approval

Simon approved local implementation of the [workout visualization study](mockups/workout-visualizations/index.html) on 30 November 2026. The reviewed HTML SHA-256 is `5f6cff67af589c231de4bb01336a0906b2cd022409966605d1ec867d5d962258`. The repository copy removes one trailing space in the embedded font licence (SHA-256 `badfb942727650911d3156592b4810205f5d5436faa1f12ff56fc5c5aa22b628`). Approval covers the current-phase progress track, saved interval pace comparison and recorded heart-rate zone track. The reviewed source contains synthetic values and visual comparison controls; the [UX specification](../knowledge/ux-design.md#workout-visualizations) governs runtime behavior.

## ESSENS experience revision 6 approval

On 2 December 2026 Simon approved implementation of the revision 6 study under [#143](https://github.com/simlindahl/loop-cx/issues/143). The reviewed standalone HTML SHA-256 is `96aed4b05d6ec79a71ad6c622e35e3b8f69f2810e31d272e600b51605f404667`. The independent requirements and browser checks apply to that synthetic design study. [The ESSENS experience specification](../knowledge/ux-design.md#essens-experience-revision-6) owns the runtime acceptance.

This approval covers the compact Training hierarchy, visible whole-run and current-split figures during Core, fresh live heart rate with the approved pulse effect, and a single scrollable confirmed Core result with inline interval pace, interval heart rate and zone distribution. It supersedes the earlier Core presentation requirements where they differ. The standalone study controls, synthetic measurements and navigation shortcuts are review aids. Approved workout, storage, sensor validity, Ghost, Settings and Android integration contracts continue to apply.

## Saved-run readability revision 7 approval

On 2 December 2026 Simon approved the exact [revision 7 study](mockups/saved-run-readability/index.html) for implementation in [#145](https://github.com/simlindahl/loop-cx/issues/145). The standalone HTML shown in Codex has SHA-256 `f79af6634ea2195f6799d2f15e506e9a520581742039810c9303749dfd37962b`. The repository copy changes only the contextual revision 6 link to the portable decision record, SHA-256 `ec5d4b0e89c675f0b3ee0e62ac02cbffe6752e108cf006809c14706fde57acf7`. Its preliminary label records the status when shown. It uses synthetic data and separate browser review controls. Independent Chromium checks covered keyboard navigation and 200% browser text reflow. The [saved-run readability specification](../knowledge/ux-design.md#saved-run-readability-revision-7) owns Android acceptance.

The approval covers scannable split cards in the existing time- and distance-based Core split view, and shared zone markers for the distribution and exact durations in the existing saved-run disclosure. The study is a visual reference for those changes. Other saved-run content and existing recording, coverage and scope rules continue to apply.

## Launch wordmark revision 17 approval

Simon approved the [revision 17 study](mockups/launch-wordmark/index.html) for implementation in [#148](https://github.com/simlindahl/loop-cx/issues/148) on 2 December 2026. The reviewed standalone HTML shown in Codex has SHA-256 `6e1eee76c6d89398d7de0df4cf80caef3274fb7470906c24a8ca34b5d17b7e19`. The portable copy remaps the two contextual source links to repository decisions, SHA-256 `3a343fe1c481a472d41f62c1a577002ffbae5a4c5d07b8fe1a23ec1b33409e34`. The app uses real readiness instead of the study's simulated loading. The [owning UX specification](../knowledge/ux-design.md#launch-wordmark-revision-17) governs implementation and acceptance.

Approval applies to the shared compact wordmark and the startup sequence. The C2 chooser and early-end actions in the study are contextual proposals under their own issues.

## Launch timing revision 22 approval

On 3 December 2026 Simon approved implementation of the displayed [revision 22 study](mockups/launch-timing/index.html) in [#153](https://github.com/simlindahl/loop-cx/issues/153). The shown standalone HTML SHA-256 is `15e3d52ae3e7c0313d0977b5f42a22aed0916c40e4c8a55040580548468f9eb4`. The portable copy remaps one contextual link to the prior approved repository study and has SHA-256 `f5b7df44129f28aaaf04ba85152f77dec2c73067097755fd08f6337be7f87eff`.

Revision 22 supersedes the revision 17 opening timing for eligible cold launches with motion enabled. It gives the first app-owned visible lockup at least two seconds before the shared move, with a 1,750 ms trace. The drawing and landing share `cubic-bezier(.8, 0, .2, 1)`. Android prepares the view in parallel and uses actual readiness in place of the simulated fast and slow times. The [owning UX specification](../knowledge/ux-design.md#launch-timing-revision-22) defines accessibility and runtime verification.

## Launch trace revision 31 approval

On 3 December 2026 Simon approved Android implementation in [#155](https://github.com/simlindahl/loop-cx/issues/155) of the displayed [revision 31 variant with fine monochrome traces](mockups/launch-trace/index.html). The exact playable HTML SHA-256 is `f9bfd352183f556f0ad62898465fc4eb753cc100efcb7d3c3a3a6e00128f8007`. The portable copy removes one trailing space from the bundled font license comment, SHA-256 `e0f98c3d80e906d5e27949825d518a21fc7f56980f0aea6213953084b45d9899`. The narrower partial cuts are part of the approval. The review controls simulate readiness and are only for the study.

The approval covers the app-owned launch opening and shared landing. The [owning UX specification](../knowledge/ux-design.md#launch-trace-revision-31) defines the superseding opening behavior and Android acceptance. Existing native launcher and system splash assets, app identity and destination wordmark are unchanged.

## Work and early-end revision 10 approval

On 3 December 2026 Simon approved [revision 10](mockups/work-end/index.html) for [#147](https://github.com/simlindahl/loop-cx/issues/147). The exact playable HTML SHA-256 is `ebf2aab57918aca3b4a321db96a094d2197305642b3310a295eb4349a90c3f4e`. The portable copy remaps the revision 6 decision link and keeps the revision 9 attribution as text, SHA-256 `dc25b7dd6dd0ea2583b9e81e19ba0976aecb43077f40a3bee702c7091fd3f2eb`. The approval covers the focused Work layout, Training Settings gear and the Keep Running, local Save and confirmed Discard outcomes. Other prototype surfaces retain their separately governed behavior. The [owning UX specification](../knowledge/ux-design.md#work-and-early-end-revision-10) links the runtime and durability acceptance.

## C2 chooser revision 11 approval

On 3 December 2026 Simon approved the [revision 11 C2 chooser](mockups/c2-chooser/index.html) for [#150](https://github.com/simlindahl/loop-cx/issues/150). The exact playable HTML SHA-256 is `c6d902a9b55da29b3da4fb0f1cf39421261c620de35a68b072dbdca3df565497`. The portable copy remaps the revision 6 decision link and keeps the revision 9 attribution as text, SHA-256 `c2e75d9529e8c4559bb29ebae798dde0ab5facadaede946edbbe22a7697b8c90`. Approval applies to the single C2 card, the variant chooser, compact options, and C2.2 for new Race recordings while retaining old C2.3 recordings. The synthetic variant detail buttons illustrate the layout. The [workout specification](../knowledge/running-workouts.md#steady-protocols-and-manual-race-finish) owns applicable settings and recorded behavior.
