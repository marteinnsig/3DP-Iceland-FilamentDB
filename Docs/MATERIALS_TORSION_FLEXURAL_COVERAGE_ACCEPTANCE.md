> Current combined handoff: [Flexural summary/entry71.0.14](FLEXURAL_SUMMARY_ENTRY_ACCEPTANCE.md). Materials coverage below remains supported; use the new document for current Flexural input/summary tests.

# Materials Torsion/Flexural coverage — preview71.0.13,2026-12-07

Owner request: show whether Torsion and Flexural have been tested in Materials and
require both for Fully tested. This incorporates the shared-position/input changes in
FLEXURAL_SHARED_POSITIONS_ACCEPTANCE.md. Canonical accepted Release remains71.0.9.

## Behavior and ownership

Materials now has58 columns, including read-only In Torsion and In Flexural immediately
after In Charpy. Values derive from saved factual results; they are not manual checkboxes.
The Tested filter includes Torsion and Flexural. Material Detail > Test Information,
Materials export fields and native/verified coverage consumers use the same membership.
Materials summary includes the active Fully tested count, excluding archived materials.

Fully tested now requires all eight existing/new methods: Tensile, Legacy Impact,
Stiffness, Heat, Izod, Charpy, Torsion and Flexural. Zero present methods gives Not tested;
one through seven gives Partially tested. In Flexible remains independent. This describes
module presence, not completion of every planned specimen slot or publication approval.
Overall score weights and the governed public raw-data allowlists are unchanged.

Torsion presence requires at least one valid numeric torque in either orientation;
measured zero counts, blank/notes-only do not. Flexural uses the same central predicate
as the footer: a valid numeric result from any nondevelopment series linked to MaterialID,
independent of the selected history and publication selection. Pending NotTested,
unperformed/excluded or notes-only data do not invent a result. Multiple valid histories
count once. No series/orientations are pooled into a new engineering measurement.

Eight-method completeness is shared by MaterialResults, verified summaries, reports
and their descriptive denominators. Existing reporting field allowlists and local/live
publication guards remain intact. No report or website was published.

Layout migration v4 inserts the two columns while preserving widths/other arrangements;
an old layout cannot silently hide them. No database schema change is required for these
derived flags. Flexural's prior schema50 snapshot protection remains in place.

## Automated acceptance

New pure verification covers6→7(valid zero)→8, removal of either new method, torsion-only/
flexural-only, notes-only and all-history/development exclusions. Existing native gates
check58columns, read-only state, layout insertion/idempotence and detail/filter ownership.
The existing exact-MaterialID CRUD scenario checks saved and restarted Materials flags,
filters, detail values and tested status against typed summaries; deletion clears coverage.
Full business-state recovery must pass. Help catalog/registry/ledger/matrix are synchronized.
No unsafe input, owner database, Production, FTPS, report-write or thermal authorization
was added. Physical usability/readability remains an owner acceptance boundary.

## What to test now

Use the private Open-My-Test.cmd handoff to reuse the historical disposable copy.
Ordinary Tools/Start-FlexuralAcceptance.cmd creates a new seed-based disposable profile.
Select the window whose header says MATERIAL-COVERAGE-PREVIEW and VERIFICATION / DISPOSABLE.

| Where | Action | Expected result | Do not click |
|---|---|---|---|
| Materials tab, coverage columns after In Charpy | Inspect In Torsion/In Flexural; scroll horizontally if necessary | Read-only Yes/No from saved results, not editable checkboxes | Delete, Archive, Restore or live controls |
| Materials, Test status filter (All test statuses) | Select Torsion, then Flexural, then All test statuses | Matching measured materials only; source measurements unchanged | Production, FTPS, Update |
| Materials, Tested Status and top summary | Compare an old six-method material with eight-method completeness | Six is Partially tested; Fully tested requires8/8; summary counts active materials | Do not fabricate missing tests to obtain Fully tested |
| Material Detail > Test Information | Select the same material and inspect its flags/status | Matches Materials and saved results | Public approval controls unless explicitly intended |
| Torsion Measurements / Flexural Measurements > Measurement Entry | Enter an actual disposable reading using one click, Tab/Shift+Tab/arrows; return to Materials | Appropriate membership updates after save; active measurement editor keeps focus | Peak unless actually established; guarded application actions |
| Close/reopen using the same private Open-My-Test.cmd | Inspect the same flags/status and saved readings | Exact persisted membership after restart | Do not use the generic fresh-profile launcher for persistence testing |
| Actual app: Help window | Search Materials or Flexural | Read-only coverage, eight-method rule and settings/input paths match runtime | Help inspection does not authorize guarded operations |

The included historical copy still contains MAT0001's method1.0 readings. Sample2 remains
NotTested as originally saved, so modulus n=1. Select its actual outcome only if correct.
Complete results are in Flexural Results > Complete statistics / Individual specimens.
Shared D1/D2/End D settings remain Settings Manager > General Settings > Flexural,
explicit Save Settings, then New Test Series; older series keep their original values.

## Release boundary

Owner Materials/filter/status/readability and prior Settings/input acceptance remain
pending. No commit/push, normal Release promotion, owner-data mutation or live publication.
Physical Flexural validation, radar/Material Details engineering-axis work and recorded
retirement cleanup remain separate roadmap items. No major milestone is closed here.

Evidence is retained under `.private/material-coverage/evidence`; final results appended
after execution. Candidate/ZIP contain no owner databases or credentials.

## Final software evidence

Debug/Release/runner: PASS, zero warnings/errors. Isolated settings/calculations/
coverage/provenance/persistence/migration/XLSX recovery/public-export/methodology: PASS.
Full Data Verification496/496 PASS. GuardedCRUD profile20261207011438-5c64aa27 PASS,
including Materials flags/filter/detail/status after save/restart/deletion and the prior
Settings/view/results tests. Exact before/after business-state hash:
7B1454B290F4C52091424983247D9522F17F06414F9F87FA7294AAEBEC600D0F.
Canonical seed unchanged:CEF1F9D5142578BBFE91D37A79BF11A6255CE550B8CA388D8582BF2D7D332D09.

Help coverage/inventory, release documentation and whitespace gates PASS. Windows
PowerShell5 launcher fresh/restart/actual footer/missing-candidate diagnostic PASS.
Exact54-file candidate inventory, build logs and accepted run reports/screenshots are
retained in the evidence folder. Owner readability/keyboard acceptance is not inferred.

Historical handoff uses the previously integrity-checked SQLite backup of the exact old
disposable profile; source unchanged. The still-running71.0.11 profile was rechecked and
contained no new Flexural or Torsion data, so no newer measurements were displaced.
The original old profile, its five specimens/two populated samples and method1.0 remain
untouched. The new independent profile is bound to the exact71.0.13 executable hash.
Private Open-My-Test.cmd reopens this same copy; the ZIP's generic launcher starts fresh.

No normal Release promotion, commit/push, owner database change or publication occurred.

## v71.0.33 — seven required tests (2026-12-07)
Supersedes the earlier eight-module completion rule: Materials Fully tested requires Tensile, Stiffness, Heat, Izod, Charpy, Torsion and Flexural. One to six required tests are Partially tested; zero is Not tested. Legacy Impact and Flexible do not contribute. Historical evidence, independent module flags, filters and score policy remain supported. Existing Full Verification covers every required-test subset and all optional flag combinations; no editor or automation authorization boundary changes.

## v71.0.34 — Flexible completion (2026-12-07)
In Flexible = Yes selects the Flexible completion rule: valid saved Shore A or D plus compression force results give Fully tested; either alone is Partially tested; neither is Not tested. Other materials retain the seven-test rule. Existing validity projections own eligibility; inactive sessions, invalid readings and unreached compression targets do not qualify. Materials and website/report completion share the rule. Reused generated portals refresh manufacturer completion counts. No editor or publication authorization change; existing Full Verification and disposable smoke own deterministic acceptance.
