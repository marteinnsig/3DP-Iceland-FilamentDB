# Extended Flexural v1.1 — local input candidate

Owner specification received 2026-12-06. This supersedes the current input preview
from FLEXURAL_FOUNDATION_ACCEPTANCE.md; prior evidence/binaries remain retained.
Canonical normal Release remains v71.0.9. No owner-data migration or live publication.

## Build summary and ownership

One material row contains five horizontal specimen groups. Each v1.1 group has D1/F1,
D2/F2, Ref D/F, Max D/F, Peak confirmed, Break D/F, Outcome and Positions confirmed.
Four read-only cells show this specimen's reference strain, maximum measured stress,
strain at maximum force and extended peak stress. The selected-series summary shows
mean and valid n per metric. Details > Statistics includes n/mean/min/max/median/
sample SD/CV, fracture, confirmed-peak and reference-completion rates.

The accepted Tensile/Layer Adhesion shared FAST editor owns click/focus, commit,
keyboard and clipboard paths. An optional canEditCell callback defaults to existing
behavior for every old consumer. Flexural uses it for gray/read-only Break fields
until Fractured, including click, typing, Tab/arrows, paste and checkbox handling.
The commit callback independently rejects forged disabled-field edits. This is a
canvas path, with no DataGrid BeginningEdit/PreparingCellForEdit/CellEditEnding or
ItemsSource rebind. Save updates canonical candidates only after SQLite success;
shared changed-cell refresh retains the editor and scroll. Consumer refresh remains
deferred until leaving the tab. Owner keyboard/focus acceptance is still required.

The footer continues counting distinct active measured materials once, independent
of filters/history, now including valid extended results. Cached summaries avoid
recalculating unrelated series on each edit. Raw historical stiffness is unchanged.

## Method, migration and compatible history

Method code stays 3DPI-FLEX-001. New series use provisional v1.1. Original v1.0
method/configuration, enum numeric values, raw End D/F and existing Max F are retained.
Schema48 adds normalized ReferenceDisplacementMm/ReferenceForceN,
MaximumForceDisplacementMm, PeakConfirmed, BreakDisplacementMm/BreakForceN and
LegacyMigrationReview. Existing Max F is reused, not duplicated.

On schema47 migration, only CompletedAtTarget endpoints map to reference, and
Fractured endpoints to fracture; reference remains absent for early fracture.
Other ambiguous terminal readings retain their originals and get a review warning.
No historical Max D or new PeakConfirmed is invented. Mapping runs on first column
addition or governed <48 Excel restore, not every startup or normal edit. Used1.0
configuration JSON remains byte-equivalent; the new optional method-limit property
is omitted when null. Pre-migration backup uses the existing required-backup path.
Whole SQLite backups and current/legacy governed XLSX recovery preserve the graph.

Historical v1.0 grid projections derive their reference/fracture meaning from current
End D/F + outcome. New extended fields are read-only for that method; old fields
remain explicitly available in its sample Details for supported inspection/correction.
This compatibility code has supported historical-data/recovery callers and is retained
for that reason; it is not an unowned replacement fallback. Start a new v1.1 series
for the extended procedure rather than changing a historical method in place.

New Test Series optionally records an operator-confirmed extended displacement limit.
Blank stays unknown; no arbitrary safe limit is assumed. A distinct immutable method
snapshot owns a configured limit; create another series for a different limit.

## Equations, validation and interpretation

For each metric the centralized calculation service uses actual readings and geometry:
E=L³/(4bh³)*(F2−F1)/(D2−D1), stress=3FL/(2bh²), nominal strain=6hD/L²*100.
The reference, maximum and fracture are independent. A later fracture preserves a
captured reference. Missing Max D preserves valid maximum force/stress; missing
Break F preserves fracture deflection/strain. Early fracture suppresses only the
inapplicable modulus/reference. Position ordering, gauge capacity and maximum-force
consistency invalidate affected metrics rather than unrelated observations.

Max F alone or PeakObserved outcome never confirms a peak in v1.1. Explicit observed
Peak confirmed is required. StoppedBeforePeak cannot also establish a confirmed peak.
A known confirmed peak beyond3.5% is Extended Flexural Peak Stress, not automatic
ISO178 Flexural Strength. Unknown peak timing leaves classification unavailable.
Large-deflection results are nominal engineering beam-theory values; no unverified
large-deflection/compliance correction, exact true-stress claim or physical validation.
Manual handwheel pause relaxation must not be treated as a genuine peak.

Outcome-rate denominator for v1.1 is explicit valid terminal outcomes, excluding
untested/not-measurable/aborted/invalid/excluded specimens, independent of numeric
capture. An observed fracture or confirmed peak can count while numerical stress
remains NULL. Reference completion still requires actual confirmed reference strain
within tolerance and valid chronological order. Legacy1.0 statistics remain unchanged.

## Website and documentation boundary

The actual canonical website DATA builder has a separate additive flexural object,
with independent metric statistics, method, nominal-value limitation and nullable
fields. Only one selected, approved, non-development series is eligible. Detailed
per-specimen derived metrics require the material's public-detail permission. Private
notes, operators, serial numbers and paths are excluded by an explicit allowlist.
No synthetic development rows are imported or published. This export contract does
not activate publication approval and makes no FTPS call.

The embedded Methodology Portal and native whitepaper now describe manual/extended
flexural, equations, synthetic example, rates, versioning and limitations. Their
force/displacement illustration is explicitly schematic, not measured production data.
The stable whitepaper filename remains. PDF was generated through the actual native
engine, rendered and visually inspected for changed pages.

Original radar/Material Details/chart rollout and larger analytical/research reports
remain separately recorded roadmap scope. Fixed future radar reference remains
5,000 MPa=100; this increment does not change Overall or existing radar axes.
Frozen identity columns, true grouped headings, rectangular Excel paste and jump
shortcuts were not present in the initial FAST preview and remain bounded2b work.
This increment preserves shared behavior rather than claiming those missing features.

## What to test now — disposable data only

1. **Where:** File Explorer > D:\CodexProjects\3DPIceland-App\Tools.
   **Action:** double-click Start-FlexuralAcceptance.cmd (or use the already opened
   extended candidate). **Expected result:** VERIFICATION / DISPOSABLE and title
   Extended Flexural v1.1; the launcher confirms a main window or keeps errors visible.
   **Do not click:** Restore, Recalculate, Update, Production, FTPS or Delete.
2. **Where:** actual application, Navigate > Measurements & Testing > Flexural
   Measurements. **Action:** select a material row with no saved series. If it shows
   historical1.0, click New Test Series, leave the unconfirmed limit blank and click
   Create New v1.1 Series. **Expected result:** Method1.1; five horizontal groups;
   existing history preserved; no guessed equipment limit.
3. **Where:** Sample1 cells on the same material row. **Action:** click S1 F1 once
   and enter10; enter D1=0.50, D2=1.50, F2=32, Ref D=5.973333, Ref F=113,
   Max D=9.20 and Max F=138. Select Outcome=Fractured BEFORE Break D/F, then enter
   Break D=11.50 and Break F=125; check Peak confirmed and Positions confirmed.
   **Expected result:** immediate typing and autosave; per-sample Max stress82.8MPa,
   Max strain5.39063%, Extended peak82.8MPa; reference strain3.5%. The summary shows
   modulus2252.8MPa, reference67.8MPa, break75MPa and break strain6.73828%, each n=1.
   Footer counts this material once. **Do not click:** Use Recorded Force as Max here;
   the synthetic reference/break forces intentionally differ from maximum.
4. **Where:** actual Sample1 editors. **Action:** Tab, Shift+Tab and arrow keys across
   editable/read-only cells; type immediately after moving. Horizontally scroll to
   Sample2 and back. **Expected result:** stable editor/scroll position and no post-save
   focus jump. Calculated cells skipped. This is operating the app, not searching Help.
5. **Where:** Sample2, Outcome=NotTested/CompletedAtReference. **Action:** click its
   Break D/F or navigate across them. **Expected result:** gray/read-only, not editable;
   Tab skips them. Select Fractured. **Expected result:** Break D/F become editable.
   Confirm the row does not gain vertical specimen subrows.
6. **Where:** Sample1 Peak confirmed. **Action:** uncheck it while preserving Max D/F.
   **Expected result:** Max stress82.8 remains, Extended peak becomes unavailable.
   Recheck it to restore the synthetic example. Max F alone never invents confirmation.
7. **Where:** Series / Specimen Details > Statistics, then Sample1, then Method.
   **Action:** inspect metric counts/statistics, individual results/warnings and method
   limit. **Expected result:** separate reference/max/break values, SD/CV missing for a
   singleton, limit unknown, nominal/large-deflection warnings. **Do not click:** Save
   Details during read-only inspection; Cancel returns without changing metadata.
8. **Where:** title-bar close; PowerShell. **Action:** close this candidate, then run
   Tools\Start-FlexuralAcceptance.ps1 -ManifestPath 'THE EXACT PRINTED MANIFEST PATH'.
   **Expected result:** all independent readings/flags, footer count and results survive
   restart in the same disposable profile. Do not use a fresh double-click profile to
   check persistence. This does not authorize owner-data migration.
9. **Where:** Help window (F1 from Flexural Measurements), topic Flexural Measurements
   reference. **Action:** read new field meanings, confirmation, outcomes, save timing,
   history and large-deflection limits. **Expected result:** Help matches the controls.
   In Methodology Portal and methodology PDF, read Extended Flexural Testing and its
   schematic; these are content/visual checks, not real experimental validation.

Report keyboard/focus, disabled Break cells, per-sample results, restart and Help
readability acceptance. No normal Release promotion, commit/push or publication
before required owner acceptance under AGENTS.md.

## Automated acceptance assessment

The existing guarded CRUD scenario owns this safe exact-MaterialID workflow. It now
writes1.1 Ref/Max/Break via actual FAST commit callback, checks independent synthetic
values/read-only display, unconfirmed peak, zero/missing/early fracture, forged Break
edit rejection with exact state parity, footer, restart and fixture-only cleanup.
Production/FTPS/owner-data/owned-process/unexpected-dialog guards remain intact.

Independent verification exercises1.0 compatibility,1.1 equations/metric applicability,
chronological errors, capacity/tolerance/unknown limits, missing observations/rates,
explicit exclusions, schema47 migration, repeated startup, original config bytes,
normalized persistence and actual current/legacy XLSX export/import/restore. Additional
native checks own public allowlist and HTML/PDF methodology parity. Shared predicate
registration/navigation tests support but do not replace owner keyboard acceptance.
Visual HTML/PDF and readability acceptance remains manual; no unreliable cosmetic
pixel-assertion scenario was added.

## Completed software gates — 2026-12-06

Debug and Release PASS, zero warnings/errors. Independent1.0/1.1 equations, schema47→48 migration/config preservation, normalized SQLite persistence and current+legacy XLSX recovery PASS. Public allowlist/terminology and HTML/PDF methodology native checks PASS. Full Data Verification494/494 PASS, zero failures/N/A; guarded CRUD PASS with actual readonly per-specimen results, rejection guards and restart/footer checks. Profile20261206231827-cb70b5f9; exact baseline/final business-state hash FF246AE7065F6BB430DCA16751657CFAAE2BFD00F7E572F546393329D8F5339A. Canonical seed unchanged SHA-256 CEF1F9D5142578BBFE91D37A79BF11A6255CE550B8CA388D8582BF2D7D332D09. Actual Windows PowerShell5 launcher start/restart and livefooter smoke PASS. 54 retained candidate files verified against inventory. Native46-page PDF rendered and visually reviewed; no new clipping/overlap or orphan page. Help/docs gates PASS. Evidence .private/flexural-extended/evidence; old running1.0 test directory/owner data untouched. Owner keyboard/visual/Help acceptance still pending; no normal Release, commit/push or live website publication.
