> Historical71.0.11 evidence. Superseded by [Shared Flexural positions71.0.12](FLEXURAL_SHARED_POSITIONS_ACCEPTANCE.md).
> Use that document for current owner testing. The twelve-field/Force-first checklist below
> describes retained earlier binaries and must not be used for the current Settings preview.

# Flexural UI/workflow preview 71.0.11

Owner specification: 2026-12-07, retained in Methodology/FLEXURAL_UI_WORKFLOW_SPECIFICATION.md.
This candidate supersedes the current input handoff in FLEXURAL_EXTENDED_ACCEPTANCE.md.
Earlier evidence/binaries remain retained. Canonical accepted Release is v71.0.9.
No owner database, normal Release directory, Production or live website is changed.

## Build summary

One material row has five consecutive twelve-input specimen groups. The first three
identifiers (Material ID, Manufacturer, Product Line) stay frozen while the remaining
identity fields and measurements scroll. Default view has81 columns,60 editable.
Three independently persisted visibility options default to sample calculations off,
advanced statistics off and summary results on. The compact summary has seven columns;
advanced statistics retain all metrics without duplicate summaries. Reset View resets
only this workflow's new layout/preferences. Force-first navigation is optional.

Valid F1/F2/RefF commits accept their available paired displacement, distinguishing a
nominal default from a manual override. A nominal acceptance is not an independent
displacement measurement. Unperformed readings stay unperformed. Maximum and fracture
force never fabricate displacement or confirm a peak. Historical PositionsConfirmed
and untouched historical evidence remain supported. Schema49 protects the new metadata
from older writers; method1.0/1.1 identifiers, equations and raw precision are unchanged.
Snapshots detect stale acceptance after raw/geometry changes.

Measurement Entry uses the accepted shared FAST editor, including commit/focus helpers.
Visibility changes replace in-memory columns without reloading saved rows. Raw sorting
uses full-precision values. Untouched editors do not overwrite rounded display values.
Details tracks modified controls and skips setters for untouched fields. Geometry edits
revalidate affected acceptance; changed measurement details require publication review.

Flexural Results provides read-only saved-series statistics, specimen calculations,
equipment, warnings, filtering/sorting and comparison charts. Local CSV/HTML export
requires the existing report authorization before any dialog/write. Disposable CRUD
tests deliberately exercise rejection; raw metadata recovery remains owned by existing
normalized SQLite/XLSX backup contracts. No public export allowlist is expanded.

## Automated acceptance assessment

The existing exact-MaterialID disposable CRUD scenario owns new nominal acceptance,
invalid-input rollback, provenance/restart, no-op precision, independent view persistence,
Reset View, selected-cell/scroll preservation and read-only Results/export guard checks.
The runner discovers the new stable AutomationIds and retains entry/results screenshots.
Shared renderer checks cover frozen geometry, raw sorting, keyboard applicability and
visibility changes without reload. Calculation/persistence tests cover current and legacy
data, snapshot validation, independent metric counts and XLSX recovery. This does not
establish physical keyboard usability or visual chart/Help readability.

## What to test now — owner runtime acceptance pending

Use Tools/Start-FlexuralAcceptance.cmd in the repository, or the supplied preview ZIP's
launcher. It opens an isolated disposable database and reports a visible error if launch
fails. The window must show FLEXURAL-UI-PREVIEW and VERIFICATION / DISPOSABLE.
The previous owner app may remain open; select this specific preview window.

| Where | Action | Expected result | Do not click |
|---|---|---|---|
| Preview: Flexural Measurements > Measurement Entry | Select a material row and scroll right | One material row, five groups; first three identifiers remain visible | Production, FTPS, Update, Restore, Delete |
| Measurement Entry: Sample 1 button | Click once inside F1 and type a force; Tab, Shift+Tab, arrows and Enter | Immediate typing, predictable movement, calculated/disabled fields skipped, editor retains focus | New Test Series unless deliberately testing a new disposable series |
| Sample 1 inputs | Enter F2 and RefF; inspect RefD | Nominal default is accepted without a checkbox; RefD displays5.97 while exact theoretical target is retained | Do not treat nominal defaults as measured positions |
| Sample 1 RefD | Enter actual6.00, then change RefF | Actual6.00 stays and drives calculation; Flexural Results > Individual specimens > Position provenance says manual override | Do not confirm Peak unless genuinely established |
| Sample 1 Outcome | Select Fractured, enter available Break D/F; then select another outcome | Break fields enable only for Fractured; early fracture needs no fabricated reference data | Do not use pause relaxation as peak evidence |
| Measurement Entry toolbar | Toggle each Show option separately; use Sample 1–5, Summary, Next incomplete specimen | Independent settings, no duplicate summaries; selected material retained; hidden Summary gives guidance | Production and live controls |
| Toolbar: Force-first navigation | Enable; Tab through unchanged nominal readings, then manually click a D field | Keyboard skips unchanged nominal positions; manual override remains accessible | Guarded application actions |
| Measurement Entry | Change column width, close preview normally; reopen using exact saved manifest path printed by launcher | Measurements, provenance and independent view settings persist | Do not launch a new profile when testing restart |
| Toolbar: Reset View | Click once | Recommended layout/default visibility restored; measurements unchanged | Reset elsewhere in the app |
| Flexural Measurements > Flexural Results | Filter/sort, select measured material, review specimens/statistics/equipment/warnings/chart | Same selected-series calculations and independent n; missing values are unavailable, not zero | Export is blocked in this verification-only profile |
| Actual app: Help window | Search “Flexural”, open measurement topic and follow entry/results guidance | Readable navigation, labels, units, provenance, peak warning and save boundaries match preview | Help search does not authorize guarded runtime actions |

## Known limits and release boundary

Owner single-click/keyboard/navigation/restart/Help readability and visual chart acceptance
remain required by AGENTS.md. More-than200-row performance needs owner observation.
Physical method validation is pending. Original radar/Material Details/publication scope,
rectangular multi-cell Excel paste and remaining roadmap requirements are separately
tracked; this increment does not declare them complete. No normal Release promotion,
commit/push or FTPS publication is performed before applicable owner acceptance.

## Verification evidence

Debug and Release: PASS, zero warnings/errors. Calculation/provenance/persistence,
schema47 migration, current XLSX recovery, unchanged public export and methodology: PASS.
Help coverage/inventory, release documentation and whitespace gates: PASS.
Full Data Verification:494/494 PASS in the final guarded CRUD run.
CRUD: PASS, including persisted view options across restart, reset, raw no-op,
empty-filter clearing, report authorization guard and exact business-state recovery.
Before/after business hash: BE1202D4B231FFA8E3CF6EE80A65324E4DD98701F282FFA5FFC2B00BA685A754.
Canonical seed unchanged: CEF1F9D5142578BBFE91D37A79BF11A6255CE550B8CA388D8582BF2D7D332D09.

Final run profile:20261207003227-2557dfd3. Retained secret-free evidence and screenshots:
`.private/flexural-ui/evidence/accepted-crud/`; candidate54-file inventory and build,
Help/docs, calculation/persistence and launcher logs in its parent evidence directory.
Windows PowerShell5 launcher: fresh startup, same-manifest restart, actual Flexural:0
footer and visible missing-candidate diagnostic all PASS. Only its own processes closed.

First run20261207002828-b7404d24 stopped because the tester searched for a chart control
before opening its inner tab. Retained failure log/profile; corrected owned-tab discovery
and added a chart accessibility peer. Review also corrected stale details after an empty
filter and historical1.0 incomplete navigation, followed by both builds and final full run.
No passing owner usability acceptance is inferred from software checks or screenshots.

Retained candidate:`.private/flexural-ui/candidate`. Preview ZIP preserves README/App/
Docs/Reports/Tools layout; no raw databases, credentials or SHA sidecars are delivered.
