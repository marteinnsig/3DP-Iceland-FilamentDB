# v71.0.1 Torsion Analysis and Presentation

Owner requested website Flat/Upright torque bars with material click details, app/website
radar, Material Detail and matching website/PDF methodology on 2026-12-05. The accepted
v71.0.0 normal Release is preserved while the new visual surfaces receive acceptance.

The versioned `torsion-peak-torque-fixed2nm-v1` policy sets 2 N·m = 100 points, clamped
0–100. One material's score averages its available Flat/Upright means; it never pools
specimens or follows the cohort maximum. Higher raw torque remains visible. Changing
the reference later is explicit; no automatic recalibration or historical raw edits.
Missing remains unavailable and zero remains a measured zero.

Torsion is a separate ninth radar axis. Existing Overall/Consistency calculations,
weights, six-module completeness and material tested-status rules remain unchanged.
Grouped radar scores average available material scores; grouped bar details identify
constituent materials and never invent pooled specimen SD/CV/counts.

Material Detail shows both raw five-slot orientations, mean, sample SD, CV, count, date
and reference above every inner tab and in General's Torsion group. Valid measurement
commits queue consumer refresh without rebinding the active editor. App score consumers
and saved website summaries share the same projection. Source fingerprints now include
NativeTorsionMeasurements so stale public generation is detected after a torque edit.

Public details use an explicit numeric/date allowlist. Private notes/paths never enter
the new payload. Raw slots require the material's existing Publish Public Test Details
opt-in; summary mean/SD/CV/count/date stay available like other chart summaries.

The website Methodology portal owns the Torsion card; the established native mechanical
methodology PDF owns section 5A. The PDF describes direct comparative peak torque, not
geometry-normalized MPa or certification. Fixture, speed and geometry are unconfirmed;
no standard conformity is invented. HTML/PDF use the same five-plus-five statistics.

Tester assessment: extend the existing authorized disposable CRUD for saved/restart
detail/radar parity and retain a Torsion screenshot. Full Verification extends projection,
website and methodology contracts. Browser checks own click locking, escaping, zero/missing,
privacy opt-in, grouping, radar and Methodology navigation. Owner visual/Help review is
still required. No new destructive scenario, owner database, Production or FTPS authority.

## Owner review — actual app

1. **Where:** PowerShell. **Action:** run
   `& 'D:\CodexProjects\3DPIceland-App\Tools\Start-TorsionAnalysisAcceptance.ps1'`.
   **Expected result:** v71.0.1 opens as VERIFICATION / DISPOSABLE. Save the printed
   manifest for reopening. **Do not click:** Restore, Delete, Recalculate, Update,
   Production or FTPS. This launch does not use the owner's database.
2. **Where:** actual app, Navigate > Measurements & Testing > Torsion Measurements.
   **Action:** on one test material enter Upright 1 = 1 and Flat 1 = 3; press Tab.
   **Expected result:** orientation means 1 and 3 N·m; both n=1, SD/CV blank.
3. **Where:** actual app, Navigate > Materials & Setup > Materials.
   **Action:** select the same material, then Navigate > Materials & Setup > Material Detail.
   **Expected result:** Torsion summary above the inner tabs shows raw values, date,
   means and radar 100/100, because the two orientation means average to 2 N·m.
4. **Where:** Material Detail > General. **Action:** inspect the Torsion group.
   **Expected result:** the same selected MaterialID's raw/statistical evidence is shown.
5. **Where:** Material Detail > Analytics. **Action:** select that material's Radar row;
   use All filament samples, then Average by material type.
   **Expected result:** Torsion is the ninth axis and appears in the table. Grouped
   scores average available material scores; other score families remain unchanged.
6. **Where:** Torsion Measurements, then Material Detail > Analytics.
   **Action:** change both readings to 0, then clear them, committing each change.
   **Expected result:** measured zero is 0/100; clearing all torque readings removes
   the Torsion marker rather than falsely showing zero. Other measurements are retained.
7. **Where:** Help window, opened with F1 on Torsion Measurements.
   **Action:** read the Torsion reference. **Expected result:** correct radar reference,
   click-details privacy, raw units, score boundaries and save timing. This is Help
   reading, not a request to operate guarded application actions.

## Owner review — website preview and PDF

1. **Where:** retained synthetic website preview (linked in the handoff).
   **Action:** locate “Torsion — peak torque”, then click each Flat/Upright bar.
   **Expected result:** N·m labels, independent error bars and a pinned material detail
   popup with matching date, sample statistics and approved raw slots. A material without
   raw-detail approval explains that its raw slots are unpublished.
2. **Where:** same preview's material radar. **Action:** select the synthetic material,
   then group by material type. **Expected result:** Torsion uses the fixed 2 N·m reference;
   missing and measured zero stay distinct. Group details identify constituent materials.
3. **Where:** Torsion chart's “Torsion methodology” link. **Action:** click it.
   **Expected result:** Methodology portal opens and scrolls to the Torsion card.
4. **Where:** the Torsion card or chart's “Methodology PDF” link.
   **Action:** open the companion PDF and inspect section 5A, pages 15–16.
   **Expected result:** readable torque method, five-plus-five statistics, provisional
   fixed-reference limits, and no claim of MPa strength or standard conformity.

No live website mutation or normal Release promotion occurs before this visual review.

## Completed gates — 2026-12-05

Final exact candidate: smoke PASS, profile 20261205180229-70de2223; Full Data Verification
488/488 PASS, zero failures. Debug/Release, Help/docs, JavaScript/C# contracts and
actual desktop/mobile browser tests PASS. CRUD and reports PASS with exact baseline/final
business-state recovery; reports verified 2103 catalog/root artifacts. Final PDF uses the
same final assembly and is byte-identical to the inspected 42-page PDF. The independent
review's sub-1% CV and nine-vertex radar-ring regressions are included in final Verification.
Evidence retained in .private/v71-torsion-analysis/evidence-final, evidence-crud,
evidence-reports and preview. No dependency changes; NuGet vulnerability-feed NU1900
warnings are retained. No owner data access, live publication, normal Release promotion,
commit or push. Owner visual and Help acceptance remains pending.


## Accepted publication and incident correction — 2026-12-05

Owner accepted the presentation and authorized normal Release/live publication. The initial
byte-parity checks missed the response CSP block; prior chart rendering was restored before
repair. The repaired live page now passes actual HTTP/browser checks for Izod, Charpy and all
other tested families plus Torsion. Native v71.0.3 includes a fail-closed prepublication guard,
Debug/Release and Full Verification 489/489 PASS. Exact normal Release files are verified.
Full chronology, retained negative/positive proofs and future publication contract:
Docs/V71_CSP_PUBLICATION_INCIDENT.md. Formal Help-readability closure is tracked separately.
