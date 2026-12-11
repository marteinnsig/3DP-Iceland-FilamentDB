> Current combined handoff: [Materials Torsion/Flexural coverage71.0.13](MATERIALS_TORSION_FLEXURAL_COVERAGE_ACCEPTANCE.md). The shared-position behavior and71.0.12 evidence below remain valid.

# Shared Flexural positions — preview71.0.12,2026-12-07

Owner correction: D1/D2/End D are common fixed worksheet positions, not repeated
per-specimen entry columns. This supersedes the current input handoff in
FLEXURAL_UI_WORKFLOW_ACCEPTANCE.md; earlier evidence and binaries remain retained.
Canonical runtime-accepted Release remains71.0.9. No owner database/live publication.

## Build summary

The worksheet now has nine inputs per specimen: F1,F2,Ref F,Max D,Max F,Peak,
Break D,Break F,Outcome. D1/D2/End-reference D are absent even when calculated or
advanced columns are shown. There are66 default columns/45 editable,170 with all
calculations/statistics and59 with all summaries hidden. Frozen3 identifiers,
independent visibility, raw precision, navigation and full Results remain supported.
The now-redundant Force-first control is removed. Layout preference v3 avoids applying
old repeated-position arrangements. Old preview binaries and historical data survive.

Settings Manager > General Settings contains Section Flexural, parameters D1,D2,End D,
all mm. Defaults are0.5,1.5 and the full-precision theoretical reference position
(displayed5.97). The existing FAST Settings editor owns click/typing/commit/navigation.
Save Settings explicitly persists these values. Pending settings do not affect a new
series. Saved settings initialize immutable new-series method snapshots, shared across
all five specimens/materials. Existing series retain their prior method and raw readings.
Reset built-in defaults includes these rows; reload uses saved SQLite settings.

Validation accepts decimal comma/dot and finite0≤D1<D2<End D in mm, rejecting missing,
duplicate/unknown Flexural parameters. Custom End D is a separate configured nominal
position and never redefines the3.5% result criterion. Schema50 protects the new method
snapshot property from older writers. Method versions1.0/1.1 and equations remain intact.
Actual exceptional positions remain in Series / Specimen Details > Sample1–5 for
historical/actual measurement compatibility. Max D/Break D remain specimen-specific.
No missing force, displacement, outcome or peak confirmation is fabricated.

## Why the supplied screenshot has missing results

Read-only diagnosis identified the exact old disposable preview71.0.10/method1.0.
MAT0001 sample1: F1=5,F2=15,End F=18,CompletedAtTarget,positions confirmed => E1024MPa.
Sample2: F1=4.8,F2=14,End F=17,positions confirmed, but Outcome=NotTested. It contributes
no result until the owner selects the actual outcome. Thus modulus n=1; SD/CV require
at least two valid modulus values. Neither sample establishes a genuine peak, so no
peak strength is fabricated. A synthetic clone with the second outcome completed gives
E2=942.08MPa, mean983.04MPa and sampleSD81.92/√2; this is a test, not an edit to owner data.

Measurement Entry now prioritizes a warning for saved forces with NotTested outcome.
Flexural Results > Complete statistics explains pending outcomes, independent counts,
singleton SD/CV and missing peak strength. The far-right entry summary is deliberately
compact; Show advanced statistics expands it. Complete statistics/Individual specimens
remain the full analysis destinations. Missing is unavailable, never an invented zero.

## Automation assessment and software gates

New deterministic settings/result examples are a Full Verification gate. Existing guarded
exact-MaterialID CRUD now exercises the actual shared Settings commit callback, invalid
rollback, explicit-save boundary, custom new-series defaults, immutable prior series and
exact settings restoration. Existing restart/view/results/export guards remain owned by
the same disposable scenario. No report-write/Production/FTPS/owner-data authority added.
Help catalog, registry/ledger/matrix and runner match current labels/controls. Owner
keyboard/navigation/Help readability remains mandatory; automated software checks alone
cannot accept those contracts. Final gate evidence is appended after runs.

## What to test now

Use Tools/Start-FlexuralAcceptance.cmd; select the window marked FLEXURAL-SETTINGS-PREVIEW,
VERIFICATION / DISPOSABLE. A history-copy handoff retains the old method1.0 samples;
the source remains unchanged. New-series defaults apply only after New Test Series.

| Where | Action | Expected result | Do not click |
|---|---|---|---|
| Flexural Measurements > Measurement Entry | Scroll through Sample1–5; toggle all three Show options | No repeated D1/D2/End D columns; Max D/Break D remain | Production, FTPS, Update, Restore, Delete |
| Settings Manager > General Settings | Locate Section Flexural, rows D1,D2,End D; click Value once and type; Tab/Shift+Tab/arrows | Accepted shared FAST behavior, no focus loss; invalid order/value rejected | Restore Built-in Defaults unless deliberately testing that action |
| Settings Manager toolbar | Click Save Settings after valid edits | Explicit confirmation; saved defaults ready for new series | Deployment/FTPS controls |
| Flexural Measurements > Measurement Entry | Select a disposable material; click New Test Series and complete that dialog | All five specimens use saved common positions; older series/history unchanged | Do not replace an existing series by changing its historical method |
| New series Sample1/Sample2 | Enter F1/F2/Ref F, select the actual Outcome, use Tab/Shift+Tab/arrows and Sample buttons | Immediate typing, only force/actual outcome needed for nominal reference data; applicable calculations appear | Peak unless genuinely established; do not invent fracture data |
| Old MAT0001 history, if present | Read Sample2 Outcome, then inspect Flexural Results > Complete statistics | Existing NotTested explains n=1 and unavailable SD/CV | Do not change Outcome unless it accurately describes the performed test |
| Flexural Results > Individual specimens / Complete statistics | Inspect individual calculations, each metric's n, method/equipment/warnings | Complete results or an honest unavailable reason; no missing values fabricated | CSV/HTML export is blocked in verification-only profile |
| Actual app: Help window | Search Flexural and read Settings/input/results guidance | Exact paths, units, save ownership and reasons match runtime | Help does not authorize guarded runtime operations |

## Release boundary and retained compatibility

Owner settings/input/results/readability acceptance remains pending. No normal Release
promotion, commit/push or publication occurs. Physical validation and original radar/
Material Details/publication scopes remain separately tracked. Current shared optional
navigation predicate is retained temporarily with its preview regression contract;
remove that retired Force-first adapter in bounded cleanup immediately after2e owner
runtime acceptance. Do not close2e/advance unrelated work while that cleanup is unowned.

Evidence location:`.private/flexural-settings/evidence`. Candidate and ZIP are local
preview deliveries; no raw SQLite/credentials/SHA sidecars belong in the ZIP.

## Final software evidence

Debug/Release and runner builds: PASS, zero warnings/errors. Calculation/provenance/
persistence/settings/examples, legacy migration, current XLSX recovery, unchanged public
export/methodology: PASS. Help registry/inventory, release documentation and whitespace:
PASS. Full Data Verification495/495 PASS. Final guardedCRUD profile20261207010236-4122fe73:
PASS with exact before/after business-state hash
7B1454B290F4C52091424983247D9522F17F06414F9F87FA7294AAEBEC600D0F.
Retained evidence:`.private/flexural-settings/evidence/accepted-crud/`.

First disposable run20261207005902-a99d10ab correctly passed495/495, then its new Settings
test compared volatile UpdatedAtUtc exactly and stopped. Read-only comparison confirmed
all74rows matched in every other field. Corrected only timestamp exclusion, then rebuilt
both configurations and reran the entire guarded scenario. Failed profile/log retained.

Historical handoff source is the exact manifest-proven old disposable test profile,
not owner AppData. SQLite BackupDatabase with source Mode=ReadOnly yielded an integrity-ok
copy with zero relationship failures and identical five specimen/method records. Source
SHA before/after962917D8B94DC4DACB40FFA2BCED5D3862A8FBBF0AA1F81292D5B56CBE2B41B2.
Backup evidence:`.private/flexural-settings/handoff/history-backup-evidence.json`.
The new independently copied verification profile upgrades only its own database;
method1.0 and actual Outcomes remain unchanged. Private Open-My-Test.cmd reuses that
profile; ordinary Tools launcher creates a fresh canonical-seed profile instead.

Owner Settings/input/Results/Help runtime acceptance remains pending. No commit/push,
normal Release promotion or live publication occurred.
