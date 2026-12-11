# Flexural fifteen-result summary and readable entry — preview71.0.15

Owner corrections2026-12-07: readable force-position names, honest unavailable CV/counts,
usable extended entry for historical rows, and the exact15-column default summary.
This incorporates prior Materials/shared-position behavior; canonical accepted Release
remains71.0.9. No owner database or live publication is involved.

## Default summary contract

The five nine-field specimen input groups remain in the same order. Force headers are
S# N0,5mm, S# N1,5mm and S# N5,97 (with normal spaces after N), generated from saved shared
nominal positions. Actual overrides remain in Details and the contextual cell tooltip.
Numeric force headers are slightly wider to retain their units; property bindings and
raw precision are unchanged. Repeated D columns remain absent. Layout contextv4 avoids
reapplying old arrangements to the revised default summary.

Show summary results now exposes these read-only columns in exactly this order:

| Display label | Unit | Existing centralized source |
|---|---|---|
| Estimated Flexural Modulus | MPa | Modulus mean |
| Flexural Strength | MPa | OriginalScopeStrength mean (qualified1.1) |
| Stress @3.5% | MPa | EndpointStress mean |
| Maximum Stress | MPa | MaximumStress mean |
| Extended Peak Stress | MPa | ExtendedPeakStress mean |
| Max Deflection | mm | MaximumDeflection mean |
| Max Strain | % | MaximumStrain mean |
| Break Stress | MPa | BreakStress mean |
| Break Strain | % | BreakStrain mean |
| Modulus CV | % | Modulus CV |
| Valid Modulus Samples | count | Modulus valid n |
| Fractures | count | FractureCount |
| Fracture Rate | % | FractureRatePercent |
| Confirmed Peak Rate | % | ConfirmedPeakRatePercent |
| Quality | status | QualityStatus |

All values reuse FlexuralCalculationService/FlexuralStatisticsService.
The strict Flexural Strength column uses OriginalScopeStrength from reviewed1.1 results.
Historical1.0 Strength calculations remain unchanged and are exposed separately as
Historical v1.0 strength (unqualified scope), not relabelled conventional strength. No equations,
method versions or thresholds change. Strength includes only applicable confirmed
original-scope peaks; beyond-reference extended peaks are separate. Maximum Stress can
include a test stopped while force was rising and does not assert a genuine peak.
Unknown Max D is never replaced by reference/final/break D. Break Stress means the force
immediately before fracture, not residual force. Missing results are unavailable, not zero.

Means no longer append cryptic “; n=1”. Valid Modulus Samples explicitly shows the
modulus sample count; each metric's tooltip shows its independent valid specimen count,
SD/CV and applicability. Singleton SD/CV says Needs 2 samples; zero-mean CV is Undefined.
SD remains in advanced statistics and Complete statistics, as specified by the latest
15-column request. Default74columns/45editable; all options170; all summaries hidden59.
Summary/advanced modes contain no duplicate property columns. Calculations remain
available in Individual specimens and Complete statistics.

## Why the supplied screenshot had gray cells and no CV

The selected series was historical1.0. Reference, maximum-position and peak entry were
locked to protect that method's original End semantics. Break fields also require the
actual Fractured outcome. Saved sample2 and sample3 remained NotTested despite forces,
so only sample1 contributes to modulus. This is not a cache failure. A purely synthetic
reviewed-outcome example gives three modulus results1024/942.08/983.04MPa, mean983.04,
sampleSD40.96 and CV4.17%; actual outcomes were not changed to obtain these numbers.

Use Extended Entry creates a NEW editable1.1 copy, retains the historical source, settings,
geometry/equipment/date/raw values and source trace, and clears publication selection/
approval. Only established CompletedAtTarget End readings map to reference (with outcome
CompletedAtReference); fractured End readings map to break. NotTested stays NotTested.
Unmapped legacy End force17 is retained without classifying it as reference or fracture.
New unmapped references have an explicitly unperformed nominal position ready for a new
force commit. Max D is not inferred, and peak confirmation is never invented. Existing
accepted D1/D2 provenance is rebased deliberately for the equivalent copied configuration.
No startup conversion occurs; ordinary historical input support remains retained.

The private handoff contains an explicit prepared copy for owner review, plus the original
1.0 series. Break D/F remain gray until Fractured; Ref F/Max D are editable in the1.1 copy.
Hover gray cells for the exact reason. Do not select Fractured/complete merely to get data.

## Automated acceptance assessment

Pure verification covers copy/source immutability, approval reset, metadata/equipment/
geometry, unambiguous mapping, nominal unperformed reference behavior, no inferred peak,
provenance validation, original/extended scope, decimal-comma headers and missing spreads.
Shared renderer contextual-tooltip tests preserve header/default behavior and row targeting.
The existing guarded exact-MaterialID CRUD scenario now uses the REAL shared Outcome
ComboBox and commit path: n1/Needs2samples→n2/CV47.14%, asserted before any synchronization
or reload. It checks the same view/list/row/cells/source/selection/scroll, fresh cache,
saved outcome and next numeric editor/no-op precision; fixture data is restored exactly.
This proves software routing, not physical keyboard usability. Owner acceptance remains.

## What to test now

Use the private Open-My-Test.cmd to reopen the same copied dataset. Select the window
marked FLEXURAL-SUMMARY-PREVIEW and VERIFICATION / DISPOSABLE. The generic Tools launcher
creates a fresh seed-based profile instead. Source databases remain unchanged.

| Where | Action | Expected result | Do not click |
|---|---|---|---|
| Flexural Measurements > Measurement Entry, MAT0001 | Select the latest v1.1 copy in Series history | Original1.0 also retained; Ref F/Max D editable, Break D/F conditional | New Test Series or Use Recorded Force as Max for this inspection |
| Sample1–5 force columns | Inspect N0,5mm/N1,5mm/N5,97; click once and type actual force; Tab/Shift+Tab/arrows | Accepted FAST behavior, immediate typing, read-only/disabled fields skipped | Production, FTPS, Update, Delete |
| An original v1.0 history row, if deliberately testing copy | Click Use Extended Entry | New1.1 copy selected; original stays in history; outcomes/raw evidence retained | Adjacent Use Recorded Force as Max and New Test Series |
| Copied Sample2/Sample3 Outcome | Select the actual outcome only if known; if actually completed at reference use CompletedAtReference | Modulus count/CV update immediately once2+ specimens are valid; no reload needed | Do not invent completion/peak/fracture to populate results |
| Summary button / far-right result columns | Inspect15columns in the specified order; hover means, CV and Maximum Stress | Human-readable count/reason, independent valid n, original/extended/maximum distinctions | Guarded application actions |
| Actual fractured specimen only | Select Fractured, enter available pre-fracture readings | Break fields enable; missing force may remain blank | Do not use residual post-fracture force |
| Flexural Results > Complete statistics / Individual specimens | Inspect full analysis, SD and validation | Same centralized results; missing values and metric-specific counts explained | Export is blocked in this verification-only profile |
| Actual app: Help window | Search Flexural and follow input/copy/results topic | Labels, units, copy ownership and unavailable reasons match runtime | Help does not authorize guarded runtime operations |

## Release boundary

Owner input/readability/navigation acceptance is pending, including the contextual gray
tooltips and wider names. No normal Release promotion, commit/push or publication occurs.
Physical validation, original radar/Material Details engineering-axis work and bounded
retirement cleanup remain separately tracked. No historical method or raw data is retired.
Evidence/candidate retained under `.private/flexural-summary-final/`; preview ZIP excludes all
raw SQLite databases, credentials and SHA sidecars. Final software results appended below.

## Initial71.0.14 software evidence (superseded by final71.0.15 below)

Debug/Release/runner PASS, zero warnings/errors. Isolated calculation/copy/presentation/
coverage/settings/persistence/migration/XLSX recovery/export/methodology PASS. Full Data
Verification497/497 PASS. GuardedCRUD profile20261207015128-9b898240 PASS, including the
real Outcome ComboBox live-CV test before any synchronization/reload and exact fixture
recovery. Business-state hash before/after:
7B1454B290F4C52091424983247D9522F17F06414F9F87FA7294AAEBEC600D0F.
Help/inventory, release documentation and whitespace gates PASS. Windows PowerShell5
launcher startup/restart/footer/missing-candidate diagnostic PASS. Evidence retained in
`.private/flexural-summary/evidence/accepted-crud/` and parent logs/inventory.

Latest saved13disposable database was backed up consistently from Mode=ReadOnly. Source
SHA before/afterE84D0010A933BFB38DD7D474BF5F34D0BC9D99F0F54EDC608E7F583540C82511
unchanged. The exact built14assembly prepared a new1.1copy only in the derivative using
an exact-path LocalDatabase constructor; original1.0serialized/normalized records unchanged.
Integrityok, relationship failures0, two series, S3forces4.9/14.5 preserved; S2/S3NotTested
preserved and oldEnd17not classified. Handoff evidence retained separately, excluded from ZIP.
The current data may still show Needs 2 samples until the actual applicable outcomes are
entered. No owner outcome, peak or missing displacement was invented to produce CV.

Owner physical input/readability acceptance remains pending. No normal Release promotion,
commit/push or live publication occurred; canonical Release71.0.9 remains unchanged.

## Final71.0.15 software evidence

The final scope review found that1.0historicalstrength did not require a known maximum
position. Its old calculation is preserved, but the new strict Strength column and
existing publicstrengthfield now use the central OriginalScopeStrength projection.
Unqualified historicalstrength remains explicitly labelled in Results/Details; no public
field allowlist was broadened. Regression covers unknown/beyond-scope legacy peaks and
reviewed1.1 peaks within/beyond the reference scope, without duplicate calculations.

Final Debug/Release PASS, zero warnings/errors. Isolated calculations/copy/presentation/
legacy preservation/scope/settings/coverage/migration/recovery/export/methodology PASS.
Full Data Verification497/497 PASS; finalCRUD profile20261207020533-8750f0c5 PASS including
liveCV withoutreload and exactbusiness-state parity:
7B1454B290F4C52091424983247D9522F17F06414F9F87FA7294AAEBEC600D0F.
Unchanged guardedrunner from14used (no runner source change). Help, release docs,
whitespace and WindowsPowerShell5launcher startup/restart/footer/missingcandidate PASS.
Final54-filecandidate/evidence retained under .private/flexural-summary-final/.

The finalhandoff is a consistentReadOnly SQLitebackup of the14disposable profile,
retaining original1.0+editable1.1 and allthreeentered specimens/outcomes. No further
conversion or outcome change is performed. Integrityok/FK0/rawparity verified; backup
proof is private and excluded from the ZIP. No owner database, normalRelease, commit,
push or publication was changed. Owner usability/readability acceptance remains pending.