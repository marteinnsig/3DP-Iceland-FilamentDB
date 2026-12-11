# Flexural automatic status — preview71.0.16

Current owner checklist for roadmap2i, superseding earlier manual Outcome and disabled
Break instructions for new1.1. Canonical accepted Release remains71.0.9. Software gates
and owner runtime acceptance are pending; no owner database or live publication is authorized.

Use the preview launcher supplied with this candidate. Select the window marked
FLEXURAL-AUTO-PREVIEW and VERIFICATION / DISPOSABLE; the ordinary owner app may stay open.
All edits below belong only in this disposable preview. Use a designated fixture row;
do not change a real owner's data. Existing historical1.0 stays protected; Use Extended
Entry explicitly creates a source-preserving1.1 copy with publication approval cleared.

| Where | Action | Expected result | Do not click |
|---|---|---|---|
| Preview > Flexural Measurements > Measurement Entry | Select the designated fixture material; click New Test Series and create a blank1.1 series, leaving optional extended limit blank | New blank series, nominal saved positions retained, no invented safety limit | Production, FTPS, Update, Restore, Delete |
| Measurement Entry toolbar > Sample 1 | Click the first force cell once and type10; press Tab | Immediate typing; first field commits; far-right S1 Status is In progress | Use Extended Entry for this already-current series |
| Sample 1 second force cell | Type32 and commit with Tab | Estimated modulus appears immediately; Valid samples is1; CV says Needs 2 samples; no reference force or manual outcome required | Peak checkbox unless genuine peak evidence exists |
| Toolbar > Sample 2 | Enter first force10, second force30; commit each | Valid samples becomes2 and modulus SD/CV becomes numeric; both statuses remain In progress without reference forces | Guarded application actions |
| Sample 1 reference force column | Enter113 and commit | S1 Status becomes Tested; existing modulus/CV remain | No Outcome selector exists |
| Sample 1 Break D | Enter8 and commit before entering Break F | Field accepts fracture-first input; S1 Status becomes Fractured; missing Break F stays missing | Do not invent a pre-fracture force |
| Sample 1 Break D | Clear it and commit | Status returns to Tested from remaining three forces | Do not change historical source readings |
| Sample 1 Break F | Enter0 and commit, then clear it and commit | Measured zero establishes Fractured; clearing restores Tested; missing Break D stays missing | Do not use residual post-fracture force in real testing |
| Sample 1 Max F / Peak checkbox | Enter138 in Max F and commit; leave Peak unchecked | Maximum measured stress appears; modulus/CV remain available; fracture never automatically checks Peak | Do not confirm Peak because loading merely paused or stopped while force rose |
| Entry grid | Use Tab/Shift+Tab and arrow movement through all eight inputs per sample | Read-only calculation and far-right Status columns are skipped; Break D/F stay editable in1.1 | Production and live controls |
| Flexural Results > Individual specimens / Complete statistics | Inspect the fixture and metric-specific counts | Full analysis matches entry; missing values are unavailable, not zero; counts remain independent | Export in the verification-only profile |
| Preview | Close normally; reopen the same saved manifest/profile using the launcher's printed restart instructions | Saved readings/statuses/view settings return; no startup conversion of legacy data | Do not create a new profile for restart testing |
| Actual preview Help window | Search Flexural and read the measurement topic | Eight-field workflow, automatic statuses, explicit peak evidence and historical copy boundary match the UI | Help search does not authorize guarded actions |

Automatic status is descriptive. Explicit exclusions/rejection and supported stop
observations remain authoritative. Historical1.0 NotTested semantics are preserved;
inspect that series in Details or explicitly use Use Extended Entry. Read-only analysis
does not rewrite stored outcomes. New status persistence is schema51; older schema
fixtures remain owned by migration/recovery verification.

## Evidence and closure

Lead records exact Debug/Release, Full Verification, guarded CRUD/restart/recovery,
candidate/evidence/launcher paths here after completion. Owner single-click/keyboard,
fracture-first/status transitions, historical-copy and Help readability remain separate
acceptance requirements. No normal Release promotion, commit/push or publication follows
from a software pass alone.


Software evidence (2026-12-07): Debug and Release PASS, zero warnings/errors; targeted calculation/provenance/persistence/migration/XLSX/export/methodology and automatic transitions PASS. Full Data Verification 498/498 PASS. Guarded CRUD including actual shared numeric editor, immediate CV, first Break D without outcome, automatic Tested/Fractured/clear, restart and exact business-state recovery PASS. Business-state baseline/final:92C43AE8F2D7FBF38FF6228A6DC9900DB3B622DD2D5485A523D58F5D25147AD4. Help coverage and release-documentation audits PASS. Launcher startup/restart/footer/missing-candidate checks PASS. Evidence:.private/flexural-auto/evidence; retained candidate:.private/flexural-auto/candidate. First run retained as first-crud-failure: two outdated manual-outcome test expectations corrected and rerun; no calculation safety removed. Read-only source backup retained exact normalized data and unchanged source hash. Actual copied readings:3 valid modulus samples, mean983.04MPa, sampleSD40.96MPa, CV4.1666667%, three derived Tested statuses despite two stored NotTested values. Canonical seed unchanged; legacy fixture remains intentional migration coverage. No tester seed refresh warranted. Automated tester reused guarded CRUD boundaries and shared-editor helper; no broader authorization. Owner keyboard, status/fracture-first and Help acceptance remain pending. The obsolete manual Outcome callback retirement remains owned under roadmap2i after replacement acceptance; historical enum/storage stays supported. No commit/push, normal Release promotion or publication.
