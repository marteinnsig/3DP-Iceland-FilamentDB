# v71.0.9 — Legacy Test publication and Flexible tooltip correction

State: remediation candidate after failed owner Test acceptance of v71.0.7. Normal Release and live remain accepted v71.0.5. No live/Test remote files are changed during this increment. v71.0.8 delivery remains blocked until this remediation receives runtime acceptance.

## Reproduced cause

A read-only FTPS inspection downloaded /web.config, /index.html and /preview/index-test.html into private evidence. Root Production page is allowed by its parent CSP. The old isolated Test page is already blocked by that policy and no scoped /preview/web.config exists. Pure preparation of a new scoped policy passes. Thus v71.0.7 stopped in its strict predecessor-trust check before remote mutation, exactly matching the owner's error screenshot; this was not a failure to calculate new local hashes.

WebsiteCspDeployment now distinguishes only the legacy isolated Test case (Test path, no scoped config, structurally supported policy, old inline hashes missing). The local generated page is eligible for its own scoped hashes; blocked predecessor hashes are never imported. Existing trusted Test predecessors retain seamless old/new permission. Production and already-managed Test predecessor trust remain strict; unsupported policy structures still fail closed. During legacy migration, HTTPS preflight verifies new local permissions, and final success still requires exact new page/body and CSP. A failed migration restores exact original page/config bytes, including its previously blocked state, without pretending to repair or trust that old code. Parent/root/managed page concurrency guards and paired recovery remain.

Evidence: `.private/v71-csp-test-fix/evidence/inspection.jsonl` contains secret-safe booleans. The exact downloaded remote snapshot is replayed entirely in memory by `.private/v71-csp-test-fix/replay/Replay.csproj`: new local hashes only, original blocked scripts still refused, unchanged root/Production, exact original Test/config recovery. No FTP write API is used by the inspector; replay has no network/credentials. Private configuration contents are not documentation/public artifacts.

## Duplicate Flexible tooltip

Each Flexible bar added both dataset.tip (the intended dark custom tooltip) and an SVG title (Chrome's delayed light one-line tooltip). Removed only the native bar title. aria-label, escaped custom statistics, Shore within-specimen details, hover/click pin and Enter/Space/Escape behavior remain. Main Filament Database bars already use the custom mechanism without the extra native title. Regenerated exports refresh the Flexible script even for reused portal templates.

Tools/Test-FlexibleTooltip.cjs executes actual drawing/tooltip functions with a DOM double: no native bar/ancestor title, accessible text/custom stats, zero/missing rows, keyboard pin/close and Shore details PASS. Existing Flexible Full Verification also verifies emitted resource has the custom/accessibility contract without a native bar title. No new Help destination or input-handler change for this unintended-overlay correction; CSP Help adds the supported legacy Test case and strict Production distinction.

## Automated acceptance scope

The existing managed CSP gate now covers12 transaction groups, including blocked legacy migration success and final-HTTPS-failure rollback. Existing untrusted predecessor tests still reject Production and already-managed Test injection before writes. Plan/config isolation, admin drift and current source/coverage contracts remain. Existing disposable smoke owns final Full Verification; no new remote-authorized scenario, schema/seed/owner-data change. Owner Test publication and delayed-hover visual acceptance remain required.

## Owner test

1. Where: close v71.0.7 normally, then open .private/v71-csp-test-fix/candidate/3DPIcelandFilamentDB.exe (v71.0.9). Action: open Help > Documentation and read Website Export controls/fields > Publish Test and Publish Production. Expected: the already-blocked legacy Test exception is clear; Production still has strict checks. Do not click Recalculate, Restore, Delete, Update or Production controls.
2. Where: actual app menu Navigate > Publishing > Website Export. Action: click Publish Website Test; inspect and confirm its isolated Test scope. It regenerates the local Preview first. Expected: no previous "does not verifiably allow" error from the blocked legacy Test; after completion, log includes Managed CSP and public HTTPS page/policy verified, with blocked legacy replacement identified if applicable. Root /index.html and root /web.config stay unchanged. Do not click Generate Production, Publish Website Production or Restore Last Production Backup during this test.
3. Where: https://3dpiceland.is/index-test.html after publication explicitly reports success. Action: Ctrl+F5, open Flexible Testing, hover a bar for several seconds, then click it and test Enter/Space/Escape. Expected: only the dark custom tooltip; no delayed light one-line popup; statistics and pin/close work. MAT0281/Shore and Izod/Charpy data remain visible. Do not judge the still-unchanged Production page as this new Test build.

Production receives this tooltip correction when the accepted new build is subsequently used to publish Production. No manual hash intervention is required for that supported path.

## Final candidate gates — 2026-12-06

Debug and Release isolated builds PASS (NU1900 vulnerability-feed availability warnings only). Candidate bytes retained in `.private/v71-csp-test-fix/candidate`, SHA-256 inventory in `candidate-files.json`. Disposable smoke `20261206003141-3688899c` PASS; v71.0.9 Full Verification 489 passed, zero failed. Exact database and business-state hashes match before/after. Evidence retained under `.private/v71-csp-test-fix/evidence/accepted-smoke/evidence`. Help coverage and release-documentation audits PASS; Flexible tooltip contract PASS. Independent CSP review found no blocker.

Legacy blocked-Test rollback proves exact FTPS predecessor bytes and absence of the new scoped configuration; it deliberately skips the impossible old HTTPS permission/body check for the already-blocked predecessor. Final new-page HTTPS verification remains mandatory. Owner Test publication and delayed-tooltip visual acceptance are pending; no remote writes or normal Release promotion occurred.

## Owner runtime acceptance — 2026-12-06

Owner confirms: Test website published successfully and appears to work normally. This accepts the reported Test publication and Flexible tooltip correction on the Test site. Detailed Help readability was not separately confirmed. Normal Release promotion and Production website publication have not occurred in this acceptance-record step.


### Accepted delivery — 2026-12-06

Owner accepted v71.0.9 Test publication and website behavior, then explicitly authorized normal Release and Production website delivery. All54 accepted candidate files were promoted without rebuilding, with predecessor backup and exact SHA-256 parity. Normal runnable Release is v71.0.9. Existing Debug/Release and disposable Full Verification489/489 PASS remain applicable to these exact bytes.

The accepted Test page was frozen and matched current read-only canonical source:275 active materials,212 numeric Izod,208 Charpy and14 measured Flexible materials including MAT0281. Production conversion changes only the current output-kind comment and standalone reports link. Native FtpsWebsitePublisherService.PublishPlan published the bounded root-page plan with verified backup, automatic1 script/0 style hash addition, configuration-first activation and exact FTPS/public HTTPS/CSP verification. Existing report files, Test page/policy, PDF, installers and update feeds were outside this bounded content plan. Source fingerprint b0d3a02b954e8855a9c98c61654ef9009315a3518f8f916e9e7654ecb269c7e0; published HTML SHA2565AAC9D0F90D439F790F2D3D2765CFA2A858FBF7195B1F04C149D05060A678F25.

Real live browser: no console errors; Izod212 and Charpy208 shown; torsion/tensile/other charts render. Flexible14 materials/six conditions; five14-bar charts plus15 Shore bars (distinct supported groups), MAT0281 has its distinct TPU Air label. Native bar titles absent; clicking a bar displays the intended custom measurement statistics. Owner's earlier Test visual acceptance covers delayed-hover behavior. No additional tester/Help surface change during delivery; existing managed-CSP/tooltip gates own the contract. Detailed Help readability and earlier major-milestone Help closure are not claimed by this delivery.

Private delivery evidence: `.private/v71-accepted-delivery/evidence/plan.json`, `promotion.json`, `publication.json` and private native backup result; exact accepted/published pages retained. Delivery helper is a bounded replay/audit entry point, not a shipping app or alternate supported publisher; retain only for this delivery's rollback/evidence review. No owner database mutation/copy. No installer/update-feed publication. No commit/push in this delivery.
