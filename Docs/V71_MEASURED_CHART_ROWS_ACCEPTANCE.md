# v71.0.4 — Measured rows in every website bar chart

State: owner accepted the exact prepared page on 2026-12-05 and authorized normal Release/live publication. Delivered v71.0.4; see final evidence below.

Owner request: omit a material from a measurement chart if that material has no result for the test, regardless of material type.

The main-page presentation transform removes missing/non-finite results before Tensile/Legacy Impact grouping and single-value grouping. Both shared bar renderers additionally reject rows with no plotted numeric result. Existing Izod/Charpy, Torsion, thermal, Flexible and comparison charts retain their method-specific measured-row filters. A valid zero and either available orientation remain visible. The full DATA roster is unchanged; filters and other charts still retain the material. Measured totals exclude missing rows; group membership counts exclude unmeasured members.

Automation: extend the existing horizontal-chart Verification gate with idempotency and unsupported-template checks. Tools/Test-MeasuredChartRows.cjs checks unchanged public DATA, missing/nonfinite/zero, one orientation, filters, group membership/counts and actual SVG label omission. Existing Pendulum/Torsion tests remain required. No new WPF input or AutomationId; no schema/seed/owner-data change. No new tester authorization or mutating scenario is needed.

Help: Website Preview instructions explain per-test missing-result filtering and measured zero. No control or navigation changes, so coverage inventory is unchanged.

Review file: D:\CodexProjects\3DPIceland-App\.private\v71-measured-charts\preview\index.html

Owner visual handoff: Where: open the review HTML in a browser, then the measurement charts. Action: compare Tensile, Legacy Impact, Izod, Charpy, stiffness and Torsion; select a manufacturer/group view and filters. Expected: only measured materials/groups appear, unmeasured TPU and other materials do not create blank named rows; measured TPU remains. Do not click: Publish Website Production or Generate Production; this review is local and read-only.

Publication remains separate: exact new inline-script CSP hash must be prepared and verified with existing policies preserved, predecessor backup, conditional rollback, exact DATA parity and real HTTPS desktop/mobile checks. Do not reuse the old publication helper's fixed-assembly hash or old plan.

Validation completed: prepared-page deterministic tests PASS; existing Pendulum and Torsion click/detail tests PASS; transform VerifyContract PASS; Help coverage PASS; git diff --check PASS. Debug and Release builds pass with NU1900 (NuGet vulnerability service unavailable). This is a presentation-only change; no database recalculation or mutation is required. Full owner-database Verification has not been run for this candidate. The new deterministic contract is wired into the existing Full Verification gate.

Preview-stage limitation: the browser tool rejected file:// navigation by URL policy. Owner subsequently visually accepted the local page. No browser workaround was used. After authorized publication, actual live HTTPS browser checks were performed through the supported browser tool.

## Final accepted delivery — 2026-12-05

Normal Release v71.0.4 promoted from the exact verified candidate; all 54 files (including supported symbols) match hashes and predecessor bytes were backed up. No owner process was stopped. Evidence: `.private/v71-measured-publish/evidence/promotion.json` and `release-files.json`.

Debug/Release PASS (NU1900 vulnerability-feed warning); disposable smoke and Full Data Verification 489/489 PASS. Profile `20261205225249-d51df9ea` has identical before/after database logical and business hashes. Evidence retained in `.private/v71-measured-publish/evidence/runtime`. Owner database and canonical seed unchanged. The initial sandbox smoke attempt was cancelled before acceptance; only the successful real-desktop disposable run is acceptance evidence.

Published exact owner-approved HTML SHA-256 `551CC5889571A1EFD5AA29883D708F87192CC0ECC61F616564390C0FF51BA587` to https://3dpiceland.is/. Server configuration adds exactly one script hash and no style hash, with all unrelated XML/security configuration preserved. Policy accepts both previous and new pages before HTML activation. Remote predecessor backup, frozen plan, staging, immediate predecessor guards and conditional rollback are retained. FTPS exact parity and canonical HTTPS parity (only known Cloudflare email rewriting normalized) PASS; methodology PDF exact bytes unchanged. Evidence: `.private/v71-measured-publish/evidence/publication.json`, `plan.json`; private rollback path is retained without exposing connection details.

Live browser via supported CUA APIs: Tensile 243 material labels / 486 bars, Legacy Impact 243 labels / 485 bars, Izod 192, Charpy 191, stiffness 240, thermal 226, Torsion one material / 2 bars. No blank Bedrock TPU labels. Filtering to TPU retains the measured Siraya TPU in Tensile/Impact/Izod/Charpy/thermal and shows no stiffness/Torsion labels. Clicking Izod displays MAT0200 evidence (10 samples, SD/CV). Manufacturer grouping shows Siraya Tech average and no unmeasured stiffness group. Filters and chart mode restored to defaults. Captured browser error log is empty. No responsive layout changed, so this increment does not require a new pixel-layout test.

Installer/update routes were not modified. Older v71 Help readability closure remains separate from this accepted chart-filtering correction. No commit/push or disposable-profile cleanup workflow was performed.