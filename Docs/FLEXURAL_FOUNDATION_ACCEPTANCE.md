Current input is superseded by Docs/FLEXURAL_EXTENDED_ACCEPTANCE.md (v1.1); this file retains earlier preview evidence.

# v71.0.10 Flexural foundation and FAST input preview

This is an unaccepted local preview. Canonical runtime remains v71.0.9.
The owner specification is retained in Methodology/FLEXURAL_IMPLEMENTATION_SPECIFICATION.md.
Next-major numbering stays reserved while the recorded v71 Help closure remains open.

## Build summary

Schema 47 adds normalized FlexuralTestMethods, FlexuralEquipment, FlexuralTestSeries,
FlexuralTestSpecimens and FlexuralMeasurementPoints. MaterialID stays canonical.
Migration uses existing required pre-migration backup; older Excel recovery packages
omit the new tables safely, reseeding only the unknown-equipment/default method.
Historical series/methods remain separate; existing rev/deg stiffness is unchanged.
No preliminary development data is imported into material production measurements.

The shared Tensile/Layer Adhesion FAST canvas owns single-click activation, commit,
keyboard movement and editor focus. This consumer uses directCanonicalEditing=true,
reloadAfterApply=false and flexibleNavigation=true. Successful save updates affected
cells in place; no ItemsSource rebind/deferred grid refresh follows the edit. Invalid
input retains the editor. Filter sync preserves it; tab/close stops on failed commit.
No DataGrid BeginningEdit/PreparingCellForEdit/CellEditEnding handlers apply to this
canvas; the shared editor owns those responsibilities. Optional details use standard
single-focus controls and explicit Save Details/Cancel.

Five groups expose actual D1/F1/D2/F2/EndD/EndF/MaxF, outcome and explicit positions
confirmation. Defaults are not measurement evidence. Details expose orientation,
printing metadata, versioned equipment and specimen geometry/peak/exclusion metadata.
Historical series are selected separately, never averaged together. Geometry changes
clear position confirmation and preserve actual EndD; dynamic target is shown above.

Estimated modulus, endpoint/strength/break metrics and per-metric n/mean/SD/CV are
centralized. Missing is NULL, no maximum is inferred from end force, no result caps
are borrowed. Unknown gauge accuracy and resolution remain unknown. The method is
provisional: repeatability validation pending, no ISO compliance certification.

## Bounded remaining input work

Existing FAST does not currently freeze identity columns, support rectangular Excel
paste, true multi-column group headers or jump-to-specimen/incomplete shortcuts.
These are explicit input-parity work before final input acceptance; they are not
silently declared implemented. Owner may review this preview's shared editor now.
Results/reports, development analysis, Material Details/radar, static web export,
charts, Methodology Portal and whitepaper remain recorded later increments.
Owner selected fixed radar reference 5,000 MPa = 100 on 2026-12-06; never cohort-relative.
Missing radar will stay unavailable and raw MPa will stay unclipped; Overall unchanged.
No owner database, Production/FTPS or website publication is authorized by this test.

## What to test now — disposable data only

1. **Where:** File Explorer > D:\CodexProjects\3DPIceland-App\Tools. **Action:** double-click Start-FlexuralAcceptance.cmd. The console remains visible and reports startup failure or the confirmed disposable window. Alternatively, in PowerShell run
   `& 'D:\CodexProjects\3DPIceland-App\Tools\Start-FlexuralAcceptance.ps1'`.
   **Expected result:** v71.0.10 FLEXURAL-PREVIEW opens with VERIFICATION / DISPOSABLE
   identity. Keep the printed manifest path for restart. **Do not click:** Restore,
   Recalculate, Update, Production, FTPS or Delete.
2. **Where:** actual application, Navigate > Measurements & Testing > Flexural
   Measurements. **Action:** select a material row, click S1 F1 (N) once and type
   `6.5`. Tab across editable cells; set S1 D1 to `0.51`, S1 D2 to `1.51`, S1 F2 to
   `29.5`, S1 End D to `5.99`, S1 End F to `113`, Outcome to CompletedAtTarget and
   Positions confirmed to checked after confirming these synthetic readings.
   **Expected result:** immediate typing, no focus jump, saved status, estimated
   modulus 2355.2 MPa and final stress 67.8 MPa. Strength remains missing.
3. **Where:** same sample editors. **Action:** use Tab, Shift+Tab and arrow keys.
   **Expected result:** predictable navigation skipping read-only/calculated cells;
   typing works immediately in the destination. **Do not click:** New Test Series
   during this keyboard check.
4. **Where:** S1 F1 editor. **Action:** enter `-1`, press Tab, then Escape.
   **Expected result:** rejected input stays available for correction, saved reading
   remains unchanged, Escape cancels. Repeat with `NaN`; compare `6,5` and `6.5`.
5. **Where:** same tab, Series / Specimen Details > Sample 1.
   **Action:** enter measured thickness `3.9`, then Save Details.
   **Expected result:** geometry target changes, saved actual EndD is retained,
   positions confirmation is cleared until rechecked. **Do not click:** New Test
   Series; equipment details may remain unknown rather than guessed.
6. **Where:** title-bar close, then PowerShell. **Action:** close candidate; rerun
   launcher with `-ManifestPath 'THE EXACT PRINTED PATH'`. Navigate back to Flexural
   Measurements. **Expected result:** readings/outcome/metadata survive restart.
7. **Where:** actual Flexural Measurements tab, New Test Series. **Action:** confirm
   creation only in this disposable profile. **Expected result:** previous series
   remains available in history; the new series has blank forces/unconfirmed defaults.
8. **Where:** Help window, F1 while on Flexural Measurements. **Action:** read
   Flexural Measurements reference. **Expected result:** units, defaults, confirmation,
   save timing, outcomes and limitations match the actual controls. This step is
   reading in Help, not operating guarded controls.

Report single-click typing, Tab/Shift+Tab/arrows, restart and Help readability.
No commit/push, normal Release promotion or next-stage closure before required
owner runtime acceptance under AGENTS.md.

## Automated acceptance maintenance

Existing guarded CRUD is extended for exact authorized disposable MaterialID only.
It exercises actual FAST apply callback, five samples, independent expected results,
comma/zero/null/singleton/early-fracture cases, rejected-input state parity, restart
and exact tagged-fixture cleanup. Unexpected-dialog/owned-process/Production/FTPS/
owner-database policies remain unchanged. Callback tests do not prove keyboard UX.
Full Verification adds calculator, isolated persistence and input-registration checks.
Help registry and inventory include runtime controls and optional detail fields.
No new UI scenario needed: guarded CRUD already owns isolated material measurements.
No visual HTML/PDF automation is added for undelivered future website/whitepaper work.


Independent review also corrected failed equipment-save retry bindings and raw-readings/in-progress status. Both configurations were rebuilt after these fixes.


## Completed automated gates - 2026-12-06

Final Debug/Release PASS (zero errors); Help coverage, release documentation and independent A-L/SQLite harness PASS. Guarded CRUD PASS, profile 20261206222732-3cef1c98. Full Data Verification 492/492 PASS, no failures or N/A. Exact baseline/final business-state hash 779FDE5E8D266830406530A17E8E59ED0EE59AAC2D09E4F7810BE0FD6D3F1745. Canonical seed unchanged SHA-256 CEF1F9D5142578BBFE91D37A79BF11A6255CE550B8CA388D8582BF2D7D332D09. Evidence retained under .private/flexural-preview/evidence/accepted-crud; 54 exact runnable files under .private/flexural-preview/candidate with parity inventory. Owner keyboard/Help acceptance remains pending.

NuGet NU1900: online vulnerability feed unavailable; no dependencies changed and no clean vulnerability audit is claimed. The initial Full Verification failure (490/492) was caused by stale top-level Help count and missing governed flexural tables in the fingerprint allowlist; both corrected, failed evidence retained. No owner database, normal Release promotion, commit/push, package or live website publication.

Final delivery check: retained candidate 54-file inventory and seed hash revalidated; artifacts directory left empty after all consumers finished. No disposable profiles removed because owner acceptance/commit workflow is not complete.

## Footer and launcher followup — 2026-12-06

Owner requested Flexural in the bottom count bar and reported no visible response to the PowerShell command. No flexural-owner profile was found in the inspected user temp root; the original cause is not established. The double-click CMD invokes only this repository script with process-local execution policy, keeps failures visible, and never changes machine policy. The PowerShell launcher captures stdout/stderr and launcher.log, detects early exit and confirms the disposable main window within 45 seconds; a timeout reports the still-running PID without terminating it. No owner process is stopped.

Flexural count: distinct active materials with at least one valid numeric metric in a non-development saved series, independent of filters/history. Zero counts; blank/invalid/excluded/not-measurable results do not. Cached shared summaries avoid recalculating unrelated series after each edit. Startup/save/fixture cleanup refresh the footer without rebinding the editor. Existing guarded CRUD checks live footer parity after save/restart; independent fixtures cover counting semantics. No new destructive scenario, new data entry field or new Help destination is needed.

Owner test addition: **Where:** actual app bottom status bar. **Action:** note Flexural: 0, then enter the synthetic Sample1 values/outcome/position confirmation from step2. **Expected result:** Flexural: 1 after valid committed result; changing further samples/creating another measured series for the same material does not increment it again. Restart retains the count. **Do not click:** Production, FTPS, Restore, Recalculate, Update or Delete.

Footer/launcher final gates: Debug and Release PASS, 0 warnings/errors; independent count/SQLite examples PASS; actual Windows PowerShell5 launcher startup and same-profile restart plus live Flexural:0 footer PASS; missing-candidate error PASS. Guarded CRUD and Full Verification492/492 PASS, profile20261206224316-80e43c6d. Baseline/final business-state hash 779FDE5E8D266830406530A17E8E59ED0EE59AAC2D09E4F7810BE0FD6D3F1745. Candidate54-file parity retained. Help/docs/syntax PASS. Evidence .private/flexural-preview/evidence/footer-launcher. Owner single-click/Tab/Shift+Tab/arrows and visual footer acceptance still pending.
