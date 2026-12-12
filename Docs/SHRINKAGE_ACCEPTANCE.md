# Shrinkage measurement preview — 2026-12-11

Current owner radar policy:0mm shortening=100;2mm shortening=0 (2.5% on80mm).79mm measured=50points. This supersedes older0–5% descriptions in retained historical evidence.

Status: owner runtime acceptance complete2026-12-11 for FAST input, Material Detail/Compare results and the0–2mm radar. Source commit a394efa is pushed to master. On explicit owner authorization, the exact accepted candidate was promoted to normal Release and the native Production website was published2026-12-11. Existing major Help/distribution closure remains separate.

## Contract

Fixed 80 mm model, five finite positive measured lengths per material. Shrinkage = (80 − length) / 80 × 100%. Zero shrinkage is measured evidence; blank is absent. Lengths above 80 represent signed expansion. Statistics use sample SD in percentage points, CV = SD / absolute mean × 100% (undefined at zero mean), and existing Tensile count confidence: five samples = 5/10, not a confidence interval. Radar = clamp(100 − 40 × mean shrinkage percent, 0, 100), with missing left unavailable. Overall/Consistency are unchanged.

Canonical shared FAST editor is reused through the accepted Torsion focus-preserving persistence path. This custom grid has no WPF DataGrid BeginningEdit/PreparingCellForEdit/CellEditEnding events. Activation, PreviewKeyDown, commit, changed-row recalculation and destination focus remain owned by MaterialsRenderingPrototypeView. Own reloadAfterApply is false; filters preserve active editor, deferred consumers wait until leaving Shrinkage.

SQLite schema55 adds NativeShrinkageMeasurements, JSON raw slots/notes/date, atomic row upserts, existing-material FK/triggers and delete/rename protection. Backup and governed Excel recovery include the table; supported older snapshots omit it explicitly. Canonical seed is deliberately retained for disposable migration coverage; no owner database is a source.

Material Details, metrics, Comparison, Analytics/radar, Materials membership/filter/export, active-material footer and shared summary completion consume the new results. Ordinary Fully tested requires eight modules. Flexible requires valid Shore, compression and Shrinkage. At least one valid length counts as the measurement, consistent with other module coverage; sample count separately shows completeness of the five slots.

Website generates aggregate mean/SD/CV/count/confidence, measured-only bars, Base Materials summaries and fixed-reference radar including grouped cohorts. Notes and individual raw lengths remain private. Existing live pages require separately authorized publication.

## Automated acceptance ownership

Extend existing guarded disposable CRUD with fixture-only create/edit/restart/invalid-input/zero/cleanup and exact unrelated-state recovery. Full Data Verification covers calculations, typed/metric scoring, payload privacy, renderer missing/zero, completion masks, persistence, historical recovery and template idempotence. Add stable AutomationIds and Help ownership; no broadened scenario, owner-data, Production, FTPS, dialog or process-input authority. Visual layout and human keyboard usability remain manual.

## Owner runtime checklist

Use only the retained disposable preview launcher; the normal owner application is separate.

1. **Where:** preview application → Shrinkage Measurements tab (not Help). **Action:** click a Length 1 (mm) cell once, type 79, press Tab. **Expected result:** immediate typing, saved status, mean1.25%, radar50, next editable field focused. **Do not click:** Production, FTPS, Restore, Delete or Recalculate.
2. **Where:** same row, Length2–5. **Action:** enter79 in each, then use Shift+Tab and arrow keys. **Expected result:** five samples, SD0, CV0, confidence5/10; identity/calculated cells skipped; focus stays in the next editor. Clear a slot then enter80. **Expected result:** sample/statistics update, measured-zero supported.
3. **Where:** same cell. **Action:** enter invalid text then try Tab; correct it or Escape. **Expected result:** rejected value does not alter saved data and focus remains for correction.
4. **Where:** Materials tab → same MaterialID. **Action:** inspect In Shrinkage, Tested Status and bottom status line. **Expected result:** Yes, correct required-module status and active-material count; filters do not change footer total.
5. **Where:** Material Detail → same material → Mechanical/Analytics/Compare. **Action:** inspect statistics and Shrinkage radar/comparison. **Expected result:** matching percent/SD/CV/count/confidence and fixed0–2mm radar.
6. **Where:** Help menu → current-view Help from Shrinkage. **Action:** read Shrinkage Measurements reference. **Expected result:** exact input/save/units/missing/confidence/completion behavior matches the preview.
7. **Where:** local website preview generated in the disposable profile. **Action:** inspect Shrinkage chart and material/group radar. **Expected result:** only measured materials have bars;0% has a visible bar; no missing value becomes zero; aggregate details agree with app. **Do not click:** live publishing controls.
8. **Where:** disposable preview only. **Action:** close and relaunch using the same manifest. **Expected result:** all saved raw lengths and statistics persist.

Commit/push is owner requested after completion; it remains pending required owner runtime acceptance and applicable gates. Preexisting unrelated changes are preserved.

## Automated evidence — current run

Final isolated Debug and Release: PASS, zero warnings/errors. Full Data Verification:513/513 PASS,0 failed,0 N/A in disposable schema55 profile20261211021857-59fdb5db. Guarded CRUD PASS with exact business-state recovery. Before/after business SHA-256:16EC5146BFA2E190EC5BBD06D4F2BD2D281D828F4ACCE93C2F213AE801358A9F. Source seed unchanged. Targeted Shrinkage/BaseMaterials/Torsion/Flexural Node contracts PASS. First two failed profiles retained for investigation: outdated prior schema/coverage contracts, then mismatched preview informational identity, corrected without weakening acceptance.

Retained candidate: `.private/shrinkage/candidate`. Owner launcher: `Tools/Start-ShrinkageAcceptance.cmd` (copies canonical tester seed to a new disposable profile; normal owner DB and live publishing blocked). Pass the printed manifest path to the launcher to reuse saved measurements after restart.

Independent XML/registry Help audit PASS:814 inventory rows,29 top-level/16 nested tabs,11 custom column registries and15 runtime surfaces; all812 prior inventory rows retained. Official PowerShell hosts stalled before executing even a console-write probe; no official-script PASS is claimed. Equivalent independent Node release-documentation audit PASS with0 blockers and54 baseline-bounded historical warnings. Evidence retained in `.private/shrinkage/evidence`.

One Help range typo (partial completion one-to-six corrected to one-to-seven after adding the eighth module) was corrected after runtime automation; final build and direct text check own this cosmetic correction. No result or input behavior changed.

Final presentation alignment reuses the Tensile three-row layout:22px heading/instructions, bordered summary with right-side Reset Columns, and grouped FAST editor. Summary shows measured active-material/sample counts. Shared editor, save callback and deferred focus behavior are unchanged; owner visual acceptance covers the layout. Final Debug/Release and existing calculation/input contracts own the presentation-only adjustment.

Local reports scenario PASS:2103 catalog/root artifacts verified and hashed; all public report builders and PDFs completed, with exact business-state recovery. Evidence `.private/shrinkage/evidence/accepted-reports`. Final presentation smoke PASS with513/513 Full Data Verification,0 failed/0 N/A and exact business-state recovery.

Final candidate DLL SHA-256: E15BFCD3DA356AEC68F242F6C24AEDA257FB11BC4D3C3171711F439D62AA269C. Final smoke profile20261211023050-141476c1. Historical status at that build: owner runtime acceptance, commit/push and live publication remained pending.

Owner preview launched in disposable profile `shrinkage-owner-94f76a55b1424289802a52ceca00fc27`. To preserve this exact profile across restart, run `.private/shrinkage/Resume-OwnerPreview.cmd`; the normal Start launcher creates a new profile. `artifacts` contents cleaned after all tester/build/report consumers finished; candidate/evidence retained and normal owner Release directory preserved.

## Owner feedback — Material Detail and Compare follow-up (2026-12-11)

Owner accepted Shrinkage FAST input. General results moved to the first group and separated into mean, SD, CV, n/confidence, length/date/reference fields. Mechanical and Charts receive dedicated read-only cards. Compare adds missing Torsion and Flexural measurement evidence; no changes to accepted input, calculations, stored measurements or live website. Visual acceptance of these output surfaces remains pending. Existing CRUD and Full Verification extended for safely deterministic consumer checks; no new scenario/authority or low-value layout tests.

### Material Detail follow-up validation and owner handoff

Debug/Release PASS with0 warnings/errors. Full Data Verification515/515 PASS and guarded CRUD PASS with exact business-state recovery. Persisted/restarted Shrinkage General/Mechanical/Charts consumers are checked; Torsion/Flexural Compare fixture verifies missing/zero, per-metric statistics and series selection. Independent XML/source Help audit PASS (814 inventory rows,29 top/16 nested tabs,16 runtime surfaces); documentation audit PASS. Existing PowerShell hosting limitation remains documented. Final-only cosmetic Compare metric-label wrapping has Debug/Release coverage and remains part of owner visual review.

Candidate: `.private/shrinkage-details/candidate`. **Close only the previous SHRINKAGE-PREVIEW / DISPOSABLE window**, then run `.private/shrinkage-details/Resume-OwnerPreview.cmd` to reopen the same saved test profile. Do not close the separate normal owner application.

Owner visual steps (read-only):
1. **Where:** Materials → select the measured MaterialID → Material Detail → General. **Action:** inspect the first Shrinkage group. **Expected:** separate mean%, sample SD, CV, samples/confidence, mean/raw length and date fields match saved readings.
2. **Where:** Material Detail → Mechanical. **Action:** inspect Shrinkage card beside Izod/Charpy. **Expected:** mean%, SD/CV/n/confidence and raw lengths/date.
3. **Where:** Material Detail → Charts. **Action:** inspect Shrinkage Score. **Expected:** score and fixed0–2mm reference;79mm mean gives50points,80mm gives100; missing remains unavailable.
4. **Where:** Material Detail → Compare. **Action:** select materials A/B and scroll Measured properties. **Expected:** separate Torsion Flat/Upright and Flexural source/method/orientation plus per-metric statistics; Torsion Score under score inputs. No invented Flexural score.
**Do not click:** Delete, Restore, Recalculate, Production or FTPS. Accepted FAST input does not need renewed acceptance; these output cards require visual review. Commit/push remains authorized after that review and all closure gates.

Launcher correction: Resume-OwnerPreview.cmd and .bat now start the retained executable directly without relying on Node in the owner shell. Both candidate/profile existence checks remain explicit. Corrected BAT executed successfully; Computer Use app inventory confirmed the shrinkage-details candidate running with the exact saved shrinkage-owner-94f76a55b1424289802a52ceca00fc27 window identity.

## Radar reference correction — owner2026-12-11 (current policy)

This supersedes earlier0–5% radar descriptions:0mm shortening=100points;2mm shortening=0points, linear and clamped. On the fixed80mm model the endpoint is2.5% shrinkage.80mm measured=100,79mm=50,78mm=0; larger shortening remains0, expansion is capped100. Raw lengths, displayed percentages, SD/CV, sample counts/confidence and completion are unchanged. Policy `shrinkage-80mm-fixed2mm-v2` is shared between typed/metric scoring, exported website data and reports. Generated website templates upgrade the owned old reference note; existing live outputs require explicit regeneration/publication. Verification and guarded CRUD expected scores updated in the same increment. Owner visual review remains pending; no new input/scenario/authority or seed changes.

Radar2mm acceptance:Debug/Release PASS,0 warnings/errors; Full Data Verification515/515 PASS; guarded CRUD/restart/invalid-input/zero and exact business-state recovery PASS. Node website/stale-template/grouping and independent XML Help/documentation gates PASS. Final candidate includes a subsequent wording-only Analytics source correction with Debug/Release coverage; score formula is identical to the runtime-tested candidate. Retained bytes `.private/shrinkage-radar2mm/candidate`; direct same-profile launcher `.private/shrinkage-radar2mm/Resume-OwnerPreview.bat`. Previous launcher links now route to this candidate. Close the older DISPOSABLE preview before reopening; accepted saved input remains in the same profile. No normal owner Release files or live publication changed.

## Owner acceptance and source closure — 2026-12-11

Owner explicitly confirmed: “Ég er búinn að prófa þetta, niðurstöðurnar í Material Detail og Compare eru réttar og radar-kvarðinn er í lagi. Þú mátt commita og push'a breytingunum.” FAST input was accepted earlier. This closes the requested application input/output/radar acceptance for source commit. Earlier pending-owner notes above are historical.

The accepted source commit necessarily includes the pre-existing Torsion/Flexural implementation and supporting website/CSP/test/documentation dependencies: those files were not present in HEAD, and Shrinkage completion/Compare/full verification consumes them. Unrelated AGENTS.md, README.md, WorkflowPreferencesService.cs whitespace and tmp contents remain outside this commit. No owner database, canonical seed, normal Release executable, website/FTPS, installer or update-feed publication is authorized by this source-only closure. Retained accepted candidate bytes remain unchanged. Website visual/publication and earlier major Help/distribution closure stay separately governed.

## Normal Release and live website delivery — 2026-12-11

Owner explicitly authorized normal Release promotion and Shrinkage website publication. Promoted54 exact accepted runtime files from `.private/shrinkage-radar2mm/candidate` to the continuing normal `App/FilamentDbApp/bin/Release/net9.0-windows` directory; predecessor files were backed up and every promoted SHA-256 verified. No rebuild or version substitution: identity remains71.0.35-SHRINKAGE-PREVIEW. Accepted DLL SHA-256:B0F4F6E79F1DCCC522AEAA00F2704980B659DA9A79D8AEC281AF8B13C9439B56.

Used the application-owned current owner-data Production workflow, including automatic rebuild of all six stale public-report families, exact allowlist validation, encrypted FTPS, verified remote backup, staging and root-index-last activation. Completed21:25:20 UTC:5,213 files/257,541,259bytes; native success and public page/policy verification. Managed CSP added3 script/1 style hashes with verified backup. No raw database or disposable test measurements were published.

Independent validation PASS: all5,213 local plan entries match their recorded sizes/hashes; all6 generated JavaScript blocks parse; HTTPS200 body matches local HTML exactly after reversing only validated Cloudflare email protection; all6 inline script and13 style hashes are allowed by CSP; independently downloaded material PDF matches its exact planned SHA-256. Live browser shows Shrinkage chart with0 measured materials, Shrinkage radar axis/N/A and the0–2mm reference, with no console errors/warnings. Current snapshot:275 active materials,273 public-report materials,18 measured Torsion and21 Flexural. There are currently0 actual Shrinkage measurements in the owner database; missing stays unavailable and creates no material bar.

Evidence and predecessor runtime: `.private/shrinkage-live-delivery/`. Publication metadata and rollback locations remain private. Existing515/515 Full Verification, guarded CRUD/recovery and Debug/Release acceptance apply to these unchanged bytes; no new runtime behavior or tester contract was introduced by promotion/publication. `artifacts` verified empty after consumers finished. Normal Release remains runnable; installers and update feed were not changed.

## Materials saved-layout correction — 2026-12-11

Owner reported In Shrinkage absent beside the other Materials membership fields. Native normal Release reproduced: a previously saved v4 layout had In Flexural followed immediately by Notes. Shrinkage reused layout contract4, so that layout never ran the new coverage migration; missing columns fell to the far end. Upgrade to contract5 inserts In Shrinkage after In Flexural once, repairing missing and appended cases while retaining unrelated order/widths and any saved Shrinkage width. A missing-column guard also repairs incomplete current-version layouts. No measurement or editor behavior changes.

Tested Status already consumes all eight required ordinary modules, including Shrinkage; no formula change is needed. Existing exhaustive completion-mask and saved-result checks remain. Extend the existing Materials completion Full Verification contract with v4 migration eligibility, missing/appended placement, unrelated layout preservation, idempotence, serialization/restart and read-only-column checks. No new automation scenario, AutomationId or authority boundary. Existing Materials Help destination now explains the upgrade,59 columns, measured-zero membership and ordinary/Flexible completion. Help registry/control ownership is unchanged; no new control registration is needed.

Debug/Release and disposable Full Verification results and runtime review are recorded below when completed. No website publication is part of this layout correction.

Validation: final Debug/Release PASS,0 warnings/errors. Disposable smoke PASS with exact logical and business-state hashes before/after. Full Verification includes the extended Materials layout/completion contract. Final two Help enumeration corrections are wording-only and have final Debug/Release and independent Help destination/tag-count audit coverage; retained smoke bytes are under `tested-before-help-wording`. Final Release bytes were promoted54 files with prior-runtime backup/hash evidence. Native owner runtime v4→v5 upgrade PASS: In Flexural index18, In Shrinkage19 (previously58), Notes20; every unrelated key/order/width is identical. Visible MAT0106 has all other seven ordinary modules and Shrinkage No, correctly Partially tested; MAT0134 has Shrinkage Yes but missing other required modules, correctly Partially tested. Seven measured Shrinkage materials remain. Help inventory814 rows/11 custom registries/16 runtime surfaces PASS via independent audit; official PowerShell startup limitation remains. Owner read-only layout/Help acceptance remains pending before commit/push. Evidence `.private/shrinkage-materials-layout/evidence`.

Full Verification result: 515/515 PASS;0 failed,0 N/A.
