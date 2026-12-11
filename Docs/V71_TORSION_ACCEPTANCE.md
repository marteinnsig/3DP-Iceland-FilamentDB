# v71.0.0 Torsion Measurements — candidate acceptance

Owner confirmed 2026-12-05: five Flat printed specimens and five Upright printed
specimens, each entered as peak torque in N·m. One MaterialID row owns all ten slots.
Canonical runnable Release remains v70.0.5 pending owner acceptance.

## Input implementation

Uses the Tensile MaterialsRenderingPrototypeView editor and commit/focus helpers.
The existing flexibleNavigation option skips read-only identity, statistics and
spacers; reloadAfterApply=false refreshes changed cells in place. Single-click
activation defers focus at Input priority; Tab commits and defers movement at
ContextIdle. Detached validation and SQLite persistence precede canonical mutation.
Invalid input retains the active editor. Filter synchronization preserves an active
editor; tab switching and closing stop if commit fails. This canvas editor has no
DataGrid BeginningEdit/PreparingCellForEdit/CellEditEnding bindings or ItemsSource
rebind. Calculated cells update through the shared formatter after successful commit.

Mean, sample SD (n−1) and CV are independent for each orientation. Confidence retains
Tensile's count capped at ten; five readings yield five. No material-strength score
or confidence interval is implied. No MPa conversion, score/report/publication scope. Existing\nMaterials six-module tested-status and method filters retain their accepted contract; torsion\ncoverage is shown by the two Samples / 5 columns on its own page.

Schema 46 adds NativeTorsionMeasurements to SQLite and governed Excel recovery.
Whole-database backups retain raw values. Older recovery packages may omit this
table. Materials with saved torsion records are protected from deletion/identity change.
The existing accepted seed remains migration coverage; it is not modified.

Tester assessment: existing guarded CRUD covers saved values after restart, comma
decimals, independent statistics, zero/singleton/blanks, rejected values without
canonical/SQLite mutation, and exact fixture-only cleanup. Full Verification includes
calculation/input and isolated persistence checks. UI/Help usability remains manual.
Runner closes its owned ComboBox using ExpandCollapsePattern after selection before
the unchanged unexpected-dialog guard; it never whitelists unidentified popup windows.

## Owner test — disposable data only

1. **Where:** PowerShell. **Action:** run
   `& 'D:\CodexProjects\3DPIceland-App\Tools\Start-TorsionAcceptance.ps1'`.
   Save the printed manifest path. **Expected result:** v71 candidate opens with
   VERIFICATION / DISPOSABLE identity; owner database and Production/FTPS blocked.
   **Do not click:** Restore, Recalculate, Update, Production, FTPS or Delete.
2. **Where:** actual application, Navigate > Measurements & Testing > Torsion Measurements.
   **Action:** choose one material row, click Upright 1 (N·m) once and type `1`, then
   Tab and enter `2`, `3`, `4`, `5` in Upright 2–5. **Expected result:** immediate typing,
   stable focus, mean 3, sample SD 1.581, CV 52.705%, count 5, confidence 5.
3. **Where:** same row, Flat 1–5 (N·m). **Action:** enter `10`, `20`, `30`, `40`, `50`.
   **Expected result:** mean 30, SD 15.811, CV 52.705%; Upright results unchanged.
4. **Where:** same sample editors. **Action:** use Shift+Tab, Tab and arrow keys.
   **Expected result:** predictable movement, immediate typing in the destination,
   no focus jump after save; read-only cells are skipped. **Do not click:** Delete.
5. **Where:** Upright 1 editor. **Action:** enter `-1`, press Tab, then Escape.
   **Expected result:** invalid value stays available for correction until Escape;
   the previously saved value remains intact. Repeat with text if desired.
6. **Where:** same row. **Action:** clear all Flat values except Flat 1, enter `2,5`.
   **Expected result:** count 1 and mean 2.5; SD/CV blank. Two zero readings give
   mean/SD zero and blank CV. Blank slots never count as zero.
7. **Where:** application title-bar close, then PowerShell. **Action:** close candidate
   and rerun the launcher with `-ManifestPath 'THE EXACT PRINTED PATH'`.
   **Expected result:** committed readings, notes and measured date survive restart.
   This step reuses disposable data only; it does not authorize owner-data changes.
8. **Where:** actual Torsion Measurements tab. **Action:** choose Reset Columns and
   confirm Yes. **Expected result:** layout resets, measurements stay unchanged.
9. **Where:** Help window, opened with F1 while on Torsion Measurements.
   **Action:** read “Torsion Measurements reference”. **Expected result:** correct
   units, five-plus-five contract, save timing, validation and statistics explanation.
   This step is reading inside Help, not operating measurement controls.

Report usability and Help acceptance before normal Release promotion or commit/push.

## Completed automated gates — 2026-12-05

- Final Debug and Release builds PASS, zero errors; NU1900 vulnerability-feed warnings
  retained because NuGet was unreachable. No package changes.
- Final candidate guarded CRUD PASS, profile 20261205172012-9c38c2bb.
- Full Data Verification PASS 485/485, zero failures and zero not-applicable.
- Exact baseline/final business-state SHA-256:
  DB5CD5D3DE89CF747F62B74141F90731002CDEE5E74862C3A56375DE850570E2.
- Accepted seed unchanged SHA-256:
  CEF1F9D5142578BBFE91D37A79BF11A6255CE550B8CA388D8582BF2D7D332D09.
- Help coverage, documentation audit, launcher syntax and isolated persistence/recovery
  harness PASS. Final evidence retained in .private/v71-torsion/evidence-final.
- All 54 exact candidate files retained in .private/v71-torsion/candidate, with copy parity
  recorded in .private/v71-torsion/candidate-files.json. No normal Release promotion.
- Read-only subagent review found the deletion preflight gap and recovery validation gap;
  both were corrected before the final candidate builds and accepted tester run.

Owner runtime/Help acceptance remains pending. No commit/push or publication performed.

## Local Release promotion — 2026-12-05

Owner confirmed successful Tab, Shift+Tab, arrows and measurement persistence after restart, following earlier input/appearance acceptance. Owner explicitly requested normal Release promotion. The 54 exact accepted files were verified against candidate-files.json and copied without rebuilding to App/FilamentDbApp/bin/Release/net9.0-windows. Prior Release was backed up under .private/v71-torsion/pre-promotion-release-20261205173254; promotion-result.json records its exact path and final file parity.

No owner database was opened or migrated during promotion; measurements entered in the disposable profile were not transferred. No application launch, Production/FTPS publication or package activation was requested by this promotion. Help readability and full major-release/package closure remain separate; this records only the acceptance actually received.
