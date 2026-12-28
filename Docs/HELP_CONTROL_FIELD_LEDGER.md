## Website analytics · 2026-12-28

`website.production-generate` covers the Google Tag Manager script and
the difference between local Production and untagged Preview. The existing
`website.ftps-production` topic covers the policy check and the separate
Analytics Realtime check. The owner manages consent in Tag Manager.
No new WPF control, setting or automation ID is involved.

## Filament Selector · 2026-12-28

`website.preview` owns the exported page, both filters, Measurement 1 through
Measurement 5, Equal weights, Custom weights, How the combined score works,
the ranked table and Reset all. One choice ranks by value. Two to five use
the mean of their scores by default. Custom weights adds a slider and numeric
percentage per selection. Its padlock fixes both controls for that measurement.
Later unlocked weights adjust first to keep the total at 100%. At least
two unlocked measurements and a positive remainder are needed to adjust
the split. If removing a measurement would leave only locked percentages
below 100%, unlock a remaining one first. Filters keep locks. Replacing a
measurement clears its lock. Equal weights clears locks and restores the
default while keeping the filters and measurements. Returning to one choice,
Reset all and reload also clear locks. The weighted score uses unrounded
points. Every selected result is required even at 0% weight. Measured
zero counts.
Filters preserve the scoring scales. Reset restores All manufacturers and
All materials with no measurement selected. These browser controls use the
public snapshot and do not save to SQLite. No WPF controls or automation IDs change.

## Overall rating · 2026-12-28

`material-detail.charts` and `analysis.rankings` describe the fixed weights
and weighted mean of available scores, including separate Izod and Charpy
terms. `material-detail.analytics` explains group averages. The read-only
**Measured weight** columns in Rankings Dashboard and Category Rankings
and their CSV exports report the original weight of available terms.
`measurements.flexural`, `measurements.torsion` and `measurements.shrinkage`
own the new reference inputs. `reports.public-builds` and `website.preview`
explain the generated outputs. Public material reports restrict comparison
groups to eligible materials. Website DATA retains all active materials.
All rating fields remain read-only.
Keyboard actions and measurement persistence are unchanged.

## Filament Database → Selected filament performance profile · 2026-12-28

`website.preview` owns both ten-axis radars and the final Legacy Impact —
historical comparison chart. The separate material report reference belongs
to `reports.public-builds`. The change adds no Windows controls or saved state.

## Materials → Filters → Test status · 2026-12-21

`materials.controls-fields` owns **Find missing measurements**.
`NativeMaterialTestedFilter` now uses the same checkable menu as the other
six filters. It exposes Open, Menu, SelectionSummary and Clear. The first
two choices follow overall Tested Status. Each of the ten read-only In
columns supplies two choices, including legacy Impact and Flexible.
The numbers count distinct Materials within Search, Category and the other
filters. An empty selection imposes no restriction. Checked values match
with OR and persist in local workflow preferences. Clear All Filters resets
all seven filters, Search and Category. No measurement fields changed.
The Help audit now discovers all seven custom controls in the XAML inventory.
The owner accepted the filters on 2026-12-21. Separate Help navigation and
readability feedback was not recorded.

## Workspace scrolling preview · 2026-12-18

`start-here` owns the shared drag, track click and cancel instructions. Search
for `Scrolling across workspace tabs`. Existing per-tab destinations own commit,
rejection and save timing. The Help coverage matrix maps the 18 shared views
and 13 standard grids. The six Flexible host grids remain hidden behind their
existing FAST views. No new control, field, tab, layout key or AutomationId.
The owner confirmed improved Materials scrolling. The owner approved local Release on 2026-12-18.

The 59-column Fast Materials surface retains its existing `materials.controls-fields`
destination, `FastMaterialsViewHost` and saved column keys. Both scrollbars follow a
drag. Movement commits an open editor under the existing validation and save rules.
Passive validation keeps the viewport when row membership is unchanged. The Help
search phrase is `Scrolling the Materials list`. Owner navigation and readability
review are pending.

## Torsion nominal shear stress — v71.0.35

Existing settings.controls-fields/settings.overview own Specimen diameter in General Settings Section Torsion (mm,default6), validated finite positive and applied only on Save Settings to all current derived results. This global assumption is distinct from historical per-specimen snapshots. Existing shared Settings Value editor/AutomationIds remain. measurements.torsion owns five new read-only fields: Flat/Upright nominal MPa mean+sampleSD and assumed diameter,38 total columns/15computed/10raw torque editors. It also owns Material Detail and the additional website MPa chart/click geometry; raw N·m/CV/radar unchanged. Existing FAST focus/navigation/save path reused and owner keyboard/Help/visual acceptance is pending. Technical Whitepaper section5A and the refreshed methodology-torsion article describe matching formula, units, worked example, saved/export ownership and elastic-model limits. Existing guardedCRUD and Verification contracts extended; no new control or remote authorization.
## Flexural Behavior Explorer averages · 2026-12-28

`website.preview` owns Filaments, its search, Done, removal and Clear selection,
Plot, View region, Average values by filament and Recorded observations.
This replaces specimen selection in the graph. The main filters constrain the
list. One series per filament shows paired means and per-stage sample counts.
The selection is page-local. No WPF input, save action or AutomationId changed.

## v71.0.28 — Flexural website presentation ownership

The existing website.preview Help destination owns five primary comparisons, the extended
metric selector, shared Behavior Explorer (maximum five products, All Samples one product),
optional modulus radar/price/scatter integration, approval boundaries and local-review
Production rejection. Methodology Portal/whitepaper retain central formulas and limits.
No new WPF entry control, AutomationId, save timing or persistence owner is introduced.
Browser control labels and responsive/accessibility readability require owner preview
acceptance. Existing native input contracts remain unchanged. The earlier tooltip pending
paragraphs are historical: owner accepted26 and normal27 was delivered.

## v71.0.25 — accepted-input retirement/header-only tooltips

FINAL25: source cleanup complete/caller-static audit PASS, seven files deleted; obsolete
handlers/adapters/preferences APIs/body-tooltip callbacks removed, supported historical
SQLite/XLSX/calculation/Settings/public-export callers retained. Generic layout history
preserved; unknown old FlexuralView JSON ignored without measurement mutation. Header
tooltips define columns only; no per-material popups. Inline CV/Valid samples/survival
remain. Debug/Release0/0, harness/shared input/Help/docs PASS, header2cols/3rows and actual
native click/Tab/scroll PASS; Full504/504 and final CRUD/exact recovery PASS.2o.4 complete;
prior blocked/in-progress paragraphs below are historical. Parent major remains open,
tooltip visual review pending; no new permission/publication implied.

Owner accepted24 click+Tab2026-12-07 and explicitly requested source cleanup;2o.4 is
now unblocked/in progress under2r. Prior pending-runtime/block paragraphs below are
historical, not current blockers. Caller audit/removal/retained-compatibility ownership
and builds/security/Help/CRUD/Full Verification gates remain required before closure.
`measurements.flexural` now states hover column headers only; body cells show no
tooltips. Same85/45bare table/grid/error-status IDs, data/math/schema54 and shared
Settings. Registry owner25; no extra UI or permission request. Source fully removed
is not claimed before lead audit/gates. Canonical71.0.9/normal Release unchanged.

## v71.0.24 — combined mouse/keyboard parity correction

`measurements.flexural` retains the same bare grid/error-status85-column/45editable
contract. Owner reports23 Tab works but physical mouse click leaves blue selection.
Existing current Help already requires one-click typing and immediate Tab/Shift+Tab/
arrow editor activation; no additional text/control change warranted. Registry owner24.
Acceptance must combine actual physical click→typing and keyboard→typing in the same
session against Tensile, preserving validation/precision/persistence. Software/owner
gates pending; no PASS/latency result inferred. No data/math/schema change and no
extra UI.2o.4 source deletion remains blocked pending runtime acceptance, no retry.

## v71.0.23 — current Flexural immediate next-editor contract

`measurements.flexural` retains only the bare shared grid and error-only status. Tab/
Shift+Tab/arrows must commit explicitly and activate the next editable cell for immediate
typing without an extra click/blue-selection pause; invalid-input correction remains
explicit. Shared accepted Tensile post-edit/save/recalculation/refresh/focus trace owns
the correction; no new UI or data/math/schema contract. Existing grid/status IDs and
column ownership retained, owner23. Deterministic live immediate-typing and persistence
checks PASS for routed Tab/arrows/compositions and actual SQLite Tab next-editor focus
before dispatcher;27 then3 retains273 and exact JSON restore PASS. Both builds0/0,
harness/Full504/504 PASS; full CRUD final recovery awaits lead confirmation. Canonical
FAST ownership exempts duplicate implicit-style SelectAll; other fields/Tensile defaults
unchanged. Failed actual profile431c6b66 retained; no arbitrary latency guarantee. Owner
keyboard/latency/readability acceptance pending;2o.4 cleanup remains post-runtime/open.

## v71.0.22 — current table-only Flexural surface

`measurements.flexural` owns only `FlexuralMeasurementsGrid` and error-only
`FlexuralSaveStatus` (hidden when empty/successful), plus existing top-level navigation
and shared Settings/numerical input contracts. No supported toolbar, buttons, options,
Details window, Results, export, inner tabs, navigation or visibility controls remain.
Same one material row/five sample groups and same-row calculations; no data/calculation/
selection/schema change. Existing Settings owns D1/D2/Reference D/End D prospective
defaults. Current Help article is concise direct entry/automatic status/manual genuine
Peak/independent valid-n/commit guidance; older subpage instructions below are historical.
Registry removes retired runtime IDs rather than advertising hidden handlers. Tester
must discover/operate the table only within existing disposable authorization. Retained
retired code is bounded2o.4 ownership until replacement owner runtime acceptance and
caller/compatibility cleanup. Both-build/Help/security/Full Verification and owner
keyboard/readability acceptance pending; canonical71.0.9/normal Release unchanged.

## v71.0.21 — current direct five-measurement workflow

`measurements.flexural` owns one existing material row with exactly Sample1–5, direct
entry and Measurement Details (retained `FlexuralSeriesDetails` ID), inner Measurements
tab. Supported registry removes New Test Series/Use Extended Entry/Use Shared End
Position/Use Extended Analysis/history dropdown and their retired dialog IDs. No owner
create/copy/select prerequisite remains. Existing latest non-development fallback and
active-after-save pin stay unchanged across Entry/Results; no merging/resurrection,
schema/data migration or calculation change. Settings remain prospective immutable
snapshot defaults. Old records remain preserved but those historical controls are not
supported UI. Retained hidden compatibility is owned only until2n.4 post-runtime caller
audit retires unused handlers/state/adapters or documents supported recovery callers.
No new input fields/IDs or column-count change; registry85/owner21/schema54. Tester
must stop discovering/clicking retired IDs and verify direct five-sample entry/Details/
Results/restart without widening disposable authorization. Owner keyboard/readability
acceptance and bounded retirement cleanup remain pending; canonical71.0.9 unchanged.

## v71.0.20 — post-peak completion (current preview)

`measurements.flexural` owns read-only Force at limit, Retention at limit, Survival rate
summaries, advanced retention/reduction/post-peak displacement/post-reference increase/
indeterminate counts and optional specimen Details Termination reason. Existing Final
stress/strain are reused without duplicates; no mandatory raw input is added. New
immutable methods use provisional20mm target, EndpointToleranceMm0.10 and analysis
version1; historical snapshots remain. Final means last loading point StopD/F, allowed
before later fracture. Known fracture at/before target+tolerance fails; later fracture
needs valid prior Final at target for success; unknown Break D or premature support/
equipment/operator termination is indeterminate. Numerator/denominator/indeterminate
are explicit; missing is never zero. Opt-in approved non-development raw export owns
point roles/geometry/quality without private notes/operators/PII or JS calculation engine.
Schema54/preview20; default85 columns (nine inputs/45editable), pending final UI count.
Existing Help destination owns controls; runtime/physical/visual/readability acceptance
pending. Website's five future stages are recorded/deferred, no new website UI now.
Use Extended Analysis (`FlexuralUseExtendedAnalysis`) explicitly creates a current1.1
copy adopting new20mm/0.10mm/version1/shared End D analysis; source/history, actual18/19mm
and unknown equipment remain. FixtureVersion and ExtendedAnalysisVersion1 belong to
the immutable method snapshot. Termination controls use existing generated sample IDs
`FlexuralDetailSample1TerminationReason` through Sample5, owned by this Help topic.

## v71.0.19 — current confirmed-maximum Strength policy

Owner decision2l supersedes earlier3.5%-restricted Strength paragraphs below.
`measurements.flexural` now describes current1.1 Strength from a genuine confirmed
maximum with consistent Max F and accepted Max D, regardless of3.5%. Unchecked Peak
leaves Strength unavailable without gating observed maximum/E/CV/reference. Stress@3.5
is independent; Extended Peak is informational qualified-peaks subset above3.5%.
Aggregate means can differ by valid cohort; metric hover owns independent counts.
Historical1.0 diagnostic remains separate. No layout/control/schema change:82default,
45editable/nineinputs/all193/schema53. Registry owner71.0.19; no ISO certification,
unlimited20mm standard or hardware-control claim. Help/methodology wording and
peak-toggle/mixed-cohort/runtime acceptance remain pending. Existing controls own it.

## v71.0.18 — shared nominal terminal position (current contract)

`measurements.flexural` and `settings.overview` own schema53 reference/terminal separation:
former End D is retained as Reference D; new terminal End D20mm is prospective only.
Nine inputs/sample,45editable,default82/all193; repeated terminal D absent, actual
override stays in specimen Details. Explicit Save Settings affects new immutable
series only; Use Shared End Position (`FlexuralUseSharedEndPosition`) explicitly creates
a new1.1 copy, preserving source/history/manual18/19 and clearing approval. Only NULL
terminal positions initialize to20mm, unperformed until a valid force commit.
No startup mutation and no overwrite of actual18/19mm. Valid terminal force accepts
available nominal position; untouched20mm never creates attempts/completion/results.
Eighteen summary fields place End deflection/stress/strain after Break strain before CV.
Blank Strength at a confirmed8mm/4.6875% peak is correct original-scope exclusion;
tooltip points to valid extended peak (example13.5MPa) separately from observed maximum
(example13.56MPa including unconfirmed S5 Max23N). No fake strength or automatic Peak.
No hardware motion/autostop/safety-limit inference. Registry82/owner71.0.18; owner
force-only entry/manual override/adoption/tooltip/Help acceptance remains pending.

## v71.0.17 — independent terminal observation (current contract)

`measurements.flexural` owns End D mm/End F N as independent StopD/StopF fields,
distinct from legacy1.0 EndD/EndF and Settings reference End D. Ten inputs/sample,
50 editable, default87 columns, eighteen summary metrics and five far-right statuses.
Positive terminal D plus nonnegative valid terminal F gives Completed; fracture
evidence remains higher priority; reference-only completion stays Tested. Terminal
deflection/stress/strain use central nominal beam theory with large-deflection limits.
No20mm autofill, inferred safety limit or hardware movement. Maximum measured stress
uses the highest valid recorded instantaneous force, including terminal/fracture.
Declared Max F20/21/19.5 below fracture25/24/22 remains raw/unchanged with warning;
the highest recorded forces still supply measured maximum stress. Peak/strength and
maximum deflection/strain classification stay unavailable until consistent; no inferred
peak or position follows from a higher Stop F. Raw Max F is never auto-overwritten.
Genuine original-scope Strength, separate extended peak and manual Peak remain;
Peak never gates E/CV/maximum measured stress. Schema52/preview71.0.17; earlier
eight-input contracts below are superseded. Stable grid property keys own new fields;
owner terminal/keyboard/status/maximum-warning/Help acceptance remains pending.

## v71.0.16 — automatic current-series status (supersedes earlier entry rules)

`measurements.flexural` owns eight input fields per sample (40 total), with manual
Outcome removed. Five read-only S# Status columns are appended at the far right after
the fifteen summary/advanced fields; Tab skips them. Counts remain default74/all170/
no-summary59. New v1.1 Break D/F are always editable, including fracture-first entry.
Valid positive Break D or nonnegative Break F gives Fractured; otherwise three valid
F1/F2/Ref F readings give Tested, partial readings In progress, none Not tested.
Clearing fracture readings reverts status. Measurement commits persist the derived
outcome; reads never mutate data. Schema51 owns this new current-series contract.
Modulus is available immediately from a valid F1/F2 pair; CV needs two valid pairs,
independent of manual outcome. Peak remains explicit genuine-peak evidence, never
automatically confirmed by fracture and never a gate for modulus/CV/maximum stress.
Historical v1.0 protection, exclusions and explicit extended-copy route are retained.
Earlier manual Outcome/gray Break instructions below are superseded for new v1.1.
No new control IDs; existing grid registry retains74 columns and now40 editable.
Owner keyboard, status transitions, fracture-first entry and Help readability remain
pending runtime acceptance.

## v71.0.15 — strength scope qualification

`measurements.flexural` owns the qualified default Strength summary through shared
`OriginalScopeStrength`: qualified v1.1 original-scope results only. Preserved v1.0
strength can lack Max D evidence and is separately labelled Historical v1.0 strength
(unqualified scope) in full Results/Details. It never supplies the new conventional
Strength. Existing calculations/history remain unchanged; v1.1 within-reference
qualification and separate beyond-reference extended peak remain authoritative.
The fifteen-field layout remains default74/45editable, all170/no-summary59.

## v71.0.14 — force labels, statistics and explicit extended copy

`measurements.flexural` owns the new `FlexuralUseExtendedEntry` toolbar button,
labelled Use Extended Entry. It creates an explicit new v1.1 copy of selected legacy
v1.0, preserves source/history and source provenance, and clears publication approval.
Only unambiguous CompletedAtTarget End readings map to reference, or Fractured End
readings to break. NotTested remains NotTested; no peak/Max D is fabricated. Startup
does not convert data. Legacy field locks remain supported and explained by hover.

Force headers show the saved method nominal positions (standard S# N 0,5mm / N 1,5mm /
N 5,97), with actual overrides inspected in Series / Specimen Details. Compact summary
now has fifteen owner-requested fields: default74 columns,
45 editable, all170, no-summary59. Exact summary order is Modulus, Strength,
EndpointStress, MaximumStress, ExtendedPeakStress, MaximumDeflection, MaximumStrain,
BreakStress, BreakStrain, ModulusCv, ModulusCount, FractureCount, FractureRate,
ConfirmedPeakRate, Quality. Units follow each physical metric. SD stays advanced/Results.
Maximum measured stress can include StoppedBeforePeak and is not genuine-peak evidence;
Strength retains original-scope criteria and extended peak stays separate. Maximum
deflection uses recorded Max D, never End/reference substitution. Mean cells omit inline n; Valid samples counts
modulus results and each metric hover gives its own count. Singleton SD/CV reads
Needs 2 samples; two valid results enable statistics, while mean-zero CV is undefined.
NotTested Samples 2/3 do not make n exceed one. Full analysis remains in Results.
Existing Help destination/registry owns the changed labels and control. Owner runtime
keyboard, copy-review, hover and readability acceptance remain pending.

## v71.0.13 — eight-module material coverage

`materials.controls-fields` owns the 58-column Materials FAST grid, including derived
`In Torsion` and `In Flexural`; existing stable property keys remain read-only. Default
membership order is In Heat, In Flexible, In Izod, In Charpy, In Torsion, In Flexural.
The Module filter exposes Torsion and Flexural. Material Detail coverage flags and
descriptive CSV/report coverage use the shared eight-module presence contract.
Fully tested requires Tensile, Legacy Impact, Stiffness, Heat, Izod, Charpy, Torsion and
Flexural; one to seven is Partially tested, zero is Not tested. Flexible is independent.
Torsion accepts any valid numeric torque, including zero, in either orientation.
Flexural accepts a valid numeric result from any non-development series, independent
of selected history, provisional method and publication approval; NotTested/notes-only
attempts do not qualify. Presence requires neither all five samples nor publication
approval. Overall rating weights do not change. Existing material Help destination and
registry own these derived fields; no editable input surface is added. Runtime visual
acceptance remains pending; deterministic presence/count/export contracts belong to
the existing disposable CRUD/Verification workflow.

## v71.0.9 - Legacy Test publication and Flexible tooltip correction candidate

Owner Test of v71.0.7 failed because the existing isolated Test page was already blocked
by parent CSP and had no scoped policy. Exact remote state was read without mutation and
replayed offline. Only that legacy Test may be replaced using new local hashes; blocked
old code is never authorized. Production/managed predecessor checks remain strict and
failure restores original state. Flexible bar SVG titles removed to prevent the delayed
native popup over the custom tooltip; accessibility/click/keyboard details preserved.
Twelve CSP transaction groups, actual-state replay and Flexible tooltip regression PASS.
See Docs/V71_TEST_PUBLISH_TOOLTIP_FIX_ACCEPTANCE.md for final gates and owner handoff.
Normal Release/live remain v71.0.5; promotion waits for remediated runtime acceptance.

## v71.0.7 - Automatic managed website CSP publication candidate

Supported native PublishPlan automatically updates exact inline script/style hashes.
Production backs up/guards root policy; Test derives an app-owned isolated Preview policy.
Security activates before content; public HTTPS body/policy verification precedes success.
Owned page/policy recovery preserves concurrent administrator changes and reports incomplete
recovery. Arbitrary server config uploads are rejected. Result logs and Help explain the
new contract. No editable field/schema/seed or new remote-authorized tester scenario.
See Docs/V71_AUTOMATIC_CSP_PUBLICATION_ACCEPTANCE.md for validation and owner handoff.
Normal Release/live remain v71.0.5 pending runtime acceptance and v71.0.8 delivery/cleanup.

v71.0.5 owner review accepted 2026-12-05; normal Release/current main-Flexible website delivery complete. Footer Torsion and valid direct Izod/Charpy counts, export freshness and publication timing remain owned by start-here. Existing coverage inventory unchanged.

## v71.0.5 - Measurement coverage and footer correction candidate

Current owner-data read-only reconciliation: 275 active materials versus 267 in the
published snapshot; Izod 212 versus192 and Charpy208 versus191. MAT0281 has valid
Flexible results; current Flexible coverage is14 materials versus13 published.
Native footer now adds Torsion and uses active valid direct Izod/Charpy projections.
Reused portal exports refresh Flexible HTML plus separate script/style; a final export
coverage gate rejects stale main DATA or Flexible fragments. Owner review and full
current-source regeneration precede the planned v71.0.6 promotion/publication.
No owner DB mutation, schema/seed or live publication in this candidate increment.
See Docs/V71_DATA_COVERAGE_ACCEPTANCE.md for checks and click-by-click owner handoff.

## v71.0.4 - Per-test bar-chart coverage

Website Preview Help describes missing-result filtering, measured zero and group membership. Existing controls/destinations and AutomationIds are unchanged. Owner accepted prepared website; deterministic coverage is in the existing horizontal-chart gate.

## Torsion Analysis — v71.0.1 candidate

measurements.torsion owns Material Detail TorsionDetailSummaryText, raw/statistical
evidence, ninth app/website radar axis and provisional fixed2Nm reference. Website
chart click details respect existing public raw-detail opt-in and omit private notes.
methodology-torsion and native PDF section5A explain the same comparative method.
Existing CRUD/Verification/browser contracts extended; owner visual/Help acceptance pending.

## Torsion Measurements — v71.0.0 candidate

Owner: measurements.torsion. Navigate > Measurements & Testing > Torsion Measurements;
TorsionMeasurementsTab, TorsionViewHost, TorsionMeasurementsGrid. 33 stable columns: 9 identity,
10 peak-torque editors, 2 spacers, notes/date, and 10 calculated fields. Shared Fast editor;
valid commit auto-saves SQLite. Help covers units, validation, sample SD/CV missing-value rules,
count-based confidence, independent orientations, protected material identity and recovery.
Existing CRUD + deterministic Verification extended; owner keyboard/Help acceptance pending.

# Help Control and Field Ledger

Footer correction accepted 2026-10-11: start-here owns NativeCountStatusText. Tensile/Impact/Stiffness count material rows with numeric raw readings; blanks excluded, zero included. Other units unchanged. Full Verification 483/483 PASS.

Accepted Materials autosave 2026-10-11: start-here owns AutoSaveStatusText and its full-message tooltip.
Explain committed versus active editor data, 450 ms editing saves, five-minute pending retries,
sticky Materials failure reasons, per-operation Last saved timestamp and close-time warning.
No editor/navigation changes. Existing authorized CRUD checks persistence, blocked validation and recovery.

Accepted footer coverage: start-here owns NativeCountStatusText (read-only loaded counts).
Izod/Charpy count materials with readings, Heat counts measurement rows, Flexible counts sessions.
No editor or persistence change; startup/save refresh paths own updates. Owner runtime/visual acceptance 2026-10-02.

v70.0.1 material-detail.charts/analytics and measurements.impact own the Legacy Impact visual radar reference.
It averages available corrected Flat/Upright means over the matching rig maximum; 100% means rig ceiling, not material score.
Historical partial break/drag limits are explicit. Missing/calibration-invalid references remain unavailable.
The visual reference cannot affect Overall, modern score coverage, Consistency, recommendations or ranking.
Existing read-only chart owners remain; no new editor/window/schema or owner-data mutation. Owner runtime/visual acceptance 2026-10-02.

v70.0.0 material-detail.charts/analytics owns method-aware scoring and read-only Score coverage.
Analytics has 430 DataGrid columns in the full XAML inventory (one added column). Legacy Impact remains historical;
its score is unavailable. Missing axes render gaps without zero markers or fill. Group coverage states eligible/total members.
Five equal Overall families require both approved method scores; pending fixed references never fall back to cohort maxima.
Raw Izod/Charpy means remain visible while references await owner approval. No new editable field, Settings row or window.
Existing smoke rankings/selectors and Full Verification own policy, missing/reference, grouping and propagation checks.
Owner readability/navigation acceptance is pending; the accepted v69 runtime and recalculation are recorded separately.

v69.0.0 menu.tools-validation owns Tools → Legacy Impact Recalculation... (LegacyImpactRecalculation).
A standard confirmation previews settings; Yes creates backup, recalculates derived results and retains JSON audit.
No cancels; backup/validation failure stops. Raw percentages, notes and dates remain unchanged.
measurements.impact documents explicit J/mm² conversion and independence from direct Izod/Charpy.
No new editable input or runtime window is introduced. Owner readability/repair acceptance remains pending.
The owner explicitly requests a candidate ZIP for this handoff.

v68.0.3 extends existing read-only analysis owners without adding editing or external-send actions.
Rankings adds Izod and Charpy metric choices and score columns (429 DataGrid columns total).
analysis.rankings, analysis.category-rankings and analysis.awards own separate method rankings and awards.
material-detail.charts/analytics and analysis.rankings explain the equal-weight available seven-component Overall:
Tensile, Impact, Izod, Charpy, Stiffness, Consistency and Layer Adhesion. Thermal and Flexible remain independent.
Consistency now includes valid direct-method CV percentages and sample counts, preserving missing and measured-zero semantics.
analysis.dashboard-insights, ai.planning-briefs, ai.collections and youtube.overview/generate own method evidence and
candidate relevance. Same-method leaders, kJ/m² means and normalized scores respect each caller's current material scope.
Existing navigation destinations and read-only boundaries remain stable. Full Verification covers score propagation,
independent method leaders, missing/zero values and suggestions; owner readability/navigation acceptance remains required.

v68.0.2 Material Detail result integration: PendulumDetailSummaryText is a read-only selected-material summary above
every inner tab. DashboardIzodMeanText/StatisticsText and DashboardCharpyMeanText/StatisticsText show canonical
method statistics. ChartIzodScoreText/SourceText and ChartCharpyScoreText/SourceText own separate comparative axes;
Analytics exposes IzodDisplay and CharpyDisplay. Help material-detail.mechanical, material-detail.charts,
material-detail.analytics and measurements.pendulum-impact own units, missing values, cohort normalization and refresh.
Materials Help owns In Izod/In Charpy after In Flexible. Current v71.0.13 expands Tested Status to eight modules including Torsion and Flexural; Flexible remains independent.
General Test Information groups all coverage flags; the Other presentation is hidden without deleting source fields.
Compare Help specifies only direct method means in kJ/m². Existing IDs and read-only boundaries remain unchanged.
The existing disposable tester and Full Verification need status, method independence, restart and display-owner checks.
Owner display acceptance remains required. v68.0.1 layout/speed/input were accepted on 2026-09-21.
Future owner handoffs use the local runnable application rather than a ZIP.

v68.0.1 runtime.pendulum-impact: IzodImpactViewHost / CharpyImpactViewHost contain the shared Fast views
IzodImpactMeasurementsGrid / CharpyImpactMeasurementsGrid. Every currently visible material receives one row automatically.
Help measurements.pendulum-impact owns Sample1-10 (direct instrument kJ/m²), TestNotes, MeasuredDateText and read-only
Mean, StdDev, Cv, Samples, Confidence and Validation. Blank is unmeasured; NB is nonnumeric; explicit zero remains a sample.
CV % is 100 times sample SD divided by mean; Confidence is numeric sample count capped at 10.
SQLite save follows successful cell commit; the shared editor preserves click/type, Tab/Shift+Tab and arrow behavior.
Current Help retires run selectors, run creation, profile editors, specimen creation and diagram-window destinations.
Saved historical energy graphs remain supported for persistence and reporting, separate from direct readings.
Settings Help owns specimen geometry defaults: 80 x 4 x 10 mm, 2 mm notch and 4 x 8 mm remaining fracture section.
Geometry supplies context only; direct kJ/m² readings are not converted. Full Verification covers direct data and navigation;
owner runtime acceptance covers typing, focus, filtering, save/restart and Help readability/navigation.

v67.0.10 Fast Flexible entry: FastFlexibleSessionsGrid, FastFlexibleSpecimensGrid, FastCompressionPointsGrid,
FastStressRelaxationGrid, FastRecoveryMeasurementsGrid and FastShoreHardnessGrid use the shared Materials renderer.
Help flexible-testing.overview owns inherited columns, units, validation, pending/save status and keyboard behavior.
Existing XAML DataGrids are hidden column/selection bridges, retained until runtime acceptance then retired in v67.0.11.
Full Verification covers host ownership, detached TVL input and keyboard/sort rules. No schema or statistics change.

Version: v66.0.6 Flexible intelligence candidate coverage

Compare / FlexibleComparisonEvidence aligns A-D results by metric/unit/measurement condition in one table.
Video Planner / SelectedFlexibleVideoEvidence and Recommendations / SelectedFlexibleRecommendationEvidence are read-only expanders
for the currently displayed Material Detail identity; their panels carry saved evidence and matching visible-scope peer candidates.
Help material-detail.compare, material-detail.general and material-detail.controls-fields own these destinations. No editable input
or persistence command is added. Existing reset, selection and successful-save refresh update them without changing Overall.

Material Detail / General / Flexible Material Testing is a compact coverage summary (AutomationId MaterialDetailsFlexibleEvidence).
Mechanical / Engineering Dashboard / Flexible Material Testing owns the result tables (MaterialDetailsFlexibleDashboard).
DashboardFlexiblePanel renders one table and collapsed Test setup per method; FlexibleDashboardSetup1..N expose setup expanders.
Help material-detail.mechanical owns these read-only controls. Statistics are aligned once per table; conditions are shared.
Saved refresh and reset update the Mechanical section without touching Flexible measurement editors or legacy Overall.
Help material-detail.general and flexible-testing.overview own scope, units, missing values and save/refresh guidance.
Saved active MaterialID sessions feed detached typed summaries; no editor, new input handler or persistence action is introduced.
Comparable Results adds Recovery and shares the same calculations; it remains selected-session scoped, including history inspection.
Full Verification owns projection/format contracts; owner accepts readability and General/Comparable navigation.

Compression / Force retention % is read-only, owned by FlexibleMaterialTestingService and Help's flexible-testing reference.
It uses saved factual force/hold values in the same specimen, cycle, target and displacement group; the first point stays blank.
Dependent values update after commit through property notification without replacing ItemsSource. Raw readings remain authoritative.
Add Relaxation Point is retired. Saved Stress Relaxation appears only for a specimen with older rows; otherwise the tab is hidden;
its model, storage, export/recovery and existing delete ownership remain supported, not a temporary replacement adapter.
Comparable Results owns read-only retention summaries by method, target, displacement, cycle and actual time interval.
Full Verification covers independent n and statistics; owner acceptance covers focus, readability, visibility and Help navigation.

Recovery / TVL contact offset mm is an alternate editable representation of initial minus recovered height, under flexible-testing.overview.
Zero is initial contact before loading; positive offsets mean downward travel. Decimal comma/dot input retains partial/invalid text.
Invalid TVL blocks saving; blank clears height and zero means full height recovery. Direct height entry is a supported alternative.
Property notifications synchronize the two inputs without rebind. Existing saved heights are authoritative, and historical offsets
are derived equivalents. No schema, input handler registration, scenario authorization or seed changes are needed.

Settings Manager / Flexible Material Testing / Default recovery compressed hold is an editable nonnegative seconds value,
initially 30. Existing Settings editing and Save/Reload/default restoration own persistence; Add Recovery snapshots it into new rows.
Old readings and the separate rest-time default remain unchanged. Help settings.reference and flexible-testing.overview own guidance.

Purpose: authoritative control-level inventory for the mandatory v50.4
exhaustive Help audit. `Docs/HELP_COVERAGE_MATRIX.md` remains the accepted
surface-level v50.2/v50.3 baseline; it is not control-level completion proof.

## Audit rules

Every supported user-facing candidate must receive one stable ledger key and
one classification:

- `action`: button, menu action or other invoked command;
- `input`: text, numeric, date, password or multiline value;
- `choice`: checkbox, radio option, selector or filter;
- `editable-column`: user-editable grid/custom-grid cell type;
- `status`: validation, readiness, progress or evidence needed to use an action;
- `read-only`: output or interpretation that must be understood but cannot be edited;
- `layout`: resize/reset/display-only behavior;
- `unsupported`: dead or retired UI with an explicit removal owner.

Coverage is complete only when the row records:

1. stable key and exact visible path;
2. XAML/runtime/custom owner and canonical service/data owner;
3. exact Help destination or subsection;
4. purpose, prerequisites, allowed values, units and default meaning;
5. validation, save timing and failure behavior;
6. side effects, confirmation and historical-data rules;
7. cross-tab inputs, downstream handoff and external boundaries;
8. deterministic evidence or an explicit manual-only reason.

AutomationId presence, a click-handler count or a tab overview is not coverage.

## Discovery baseline

Source snapshot: canonical runtime-accepted v55.0.6 on 2026-07-28.

| Source | Discovered candidates | Reconciliation requirement |
|---|---:|---|
| Top-level tabs | 24 | Preserve accepted overview and contextual mappings, including Flexible Material Testing |
| Nested tabs | 16 | Preserve accepted Experimental and Material Detail nested-aware mappings |
| XAML buttons | 169 | Map visible action, handler, owner and Help subsection |
| XAML menu items | 60 | Separate headings/separators from invoked commands |
| XAML text boxes | 35 | Determine editable, read-only, multiline and generated output |
| XAML password boxes | 2 | Record secret ownership and non-persistence boundary |
| XAML combo boxes | 49 | Record source, allowed choice, default and save timing |
| XAML checkboxes | 10 | Record true/false effect, persistence and dependent states |
| XAML data grids | 38 | Reconcile grid-level read-only state and runtime columns |
| XAML grid-column declarations | 425 | Resolve binding, grid owner and actual editability |
| Runtime-built windows/dialogs | open | Inventory constructors, generated controls and confirmations |
| Owner-drawn/custom grids | 6 known | Reconcile column builders and supported edit interactions |

The raw XAML column count is deliberately not labelled editable. Column-level
`IsReadOnly` can inherit or be overridden by grid-level state, binding mode,
templates and runtime behavior. Each candidate must be reconciled with its
grid owner and edit handler.

## Exact XAML candidate inventory

`Docs/HelpControlInventory.tsv` is generated from the registered XAML source
only with an explicit `Tools/Test-HelpControlCoverage.ps1 -UpdateInventory`
action. A normal gate run compares all generated rows with the committed file
and fails on drift.

Current exact inventory:

| Owner | Candidates |
|---|---:|
| v50.4.1 | 219 |
| v50.4.2 | 267 |
| v50.4.3 | 156 |
| v52.1 | 7 |
| v52.2 | 3 |
| v52.3.2 | 1 |
| v53.0.2 | 2 |
| v53.0.4.1 | 6 |
| **Total** | **661** |

v52.1 adds seven Settings candidates for provider/model preference, protected
credential ownership and local-only foundation diagnostics. All route to
`settings.controls-fields`; none enables a live OpenAI request.

v52.2 adds three AI Assistant pilot actions for exact payload preview,
consent-gated generation and active-request cancellation. They route to
`ai.controls-fields`; automation covers preview only and never performs live
network I/O.

v52.3.2 adds one secret-safe operational-evidence clipboard action. It remains
disabled until a live attempt and never retains raw payloads or credentials.

v53.0.2 adds the landed-cost currency selector and default-No Draft override.
Both route to `purchase-orders.controls-fields` and remain disabled for legacy,
calculated or non-Draft orders.

v53.0.4.1 adds six hidden landed-cost lifecycle controls. They are authorized
only by an exact disposable manifest and remain unsupported owner-facing UI.

| Initial source classification | Candidates |
|---|---:|
| Actions | 181 |
| Choices | 59 |
| Input candidates | 33 |
| Grid candidates | 11 |
| Editable-column candidates | 318 |
| Read-only fields | 4 |
| Read-only grids | 20 |
| Read-only columns | 38 |

Candidate classification is intentionally conservative. The 318 column and
11 grid candidates are not accepted as editable until binding, grid-level
state, templates and handlers agree. The eight Application-shell actions are
automation-only controls and require an explicit supported/unsupported
disposition rather than user Help prose.

## Known owner-drawn/custom column registries

| Surface | Declared columns | Current reconciliation owner |
|---|---:|---|
| Fast Materials | 52 | v50.4.1 |
| Fast Tensile | 45 | v50.4.2 |
| Fast Impact | 45 | v50.4.2 |
| Fast Stiffness | 18 | v50.4.2 |
| Fast Settings | 6 | v50.4.1 |
| Fast Base Materials | 23 | v50.4.1 |

These 189 declarations are separate from the XAML grid-column declarations.
Each builder passes through `PrototypeColumnKey`, and existing Verification
requires unique keys and exact expected counts for all six registries. The
audit must use each property/layout key and editor kind, not only the header.

## Runtime-generated registry

Eight runtime surface owners declare 42 exact controls in
`Docs/HelpControlCoverageRegistry.json`. The normal gate requires unique
control keys, a live entry point, a live Help destination and a valid status.

The hidden PDF print host is explicitly `unsupported` as a user Help surface.
It remains supported internal report infrastructure. Verification now records
its v51.3 classification owner, while Diagnostics records its v53.0.4.4
aggregate landed-cost reconciliation owner. Other surfaces retain their
bounded v50 ownership.

## Post-v50 reconciliation

The deterministic gate requires explicit coverage ownership for v51.1-v51.4,
v52.1-v52.3.2 and v53.0.2-v53.0.5. It also requires exact Help markers for:

- Owner, Verification/Disposable and Clean/Readiness runtime profiles;
- Mandatory versus CanonicalDataDependent Verification classification;
- Windows Credential Manager and OpenAI payload/evidence boundaries;
- landed-cost defaults, manual fallback, calculation provenance and
  Diagnostics non-mutation.

Inventory provenance retained in SQLite but not exposed as an editable visible
column is explained as read-only historical evidence in Inventory Help. It is
not misclassified as a user-editable XAML field.

## Delivery ownership

| Increment | Required ledger scope | Exit condition |
|---|---|---|
| v50.4.0 | All discovery sources and stable registry/gate contract | Every candidate has a bounded owner |
| v50.4.1 | Data, purchasing, inventory, cost and configuration | No unexplained supported control/field |
| v50.4.2 | Measurements, Experimental Testing and analysis | No unexplained supported control/field |
| v50.4.3 | Output, publishing, assistant, creator, menus and runtime windows | No unexplained supported control/field |
| v50.4.4 | Cross-scope reconciliation, deterministic drift gates and tester | Zero gaps plus owner acceptance |
| v53.0.5 | v51-v53 Help, owner and runtime-surface reconciliation | Zero unexplained post-v50 gaps |
| v54.0.5 | Six Materials facets, persisted scope, exact AI/collection evidence | Owner runtime accepted |
| v54.0.6 | Hidden scalar filter retirement and final Help inventory | Canonical; 661/661 Help audit |
| v55.0.2 | Named default-No Base Material deletion and cancellation safety | Candidate Help and Verification |
| v55.0.5 | Runner-owned reviewed cleanup and diagnostics ownership | Candidate Help and Verification |
| v55.0.5.1 | Shared safe-delete dialog for Material and Base Material | Owner runtime feedback correction |
| v55.0.6 | Operational safety runtime acceptance and closure | Canonical; Verification PASS |
| v61.0.8.2 | Hidden disposable thermal persistence controls | Tester-only; bounded exact-ID authorization |

## Initial findings and risks

- The accepted Help catalog is broad and substantive but is organized mainly
  by workflow subsections, not by a declared registry of every control/field.
- Several named XAML controls already have AutomationIds, but many do not.
  IDs will be added only where stable lookup provides useful evidence.
- Runtime-built Verification and Diagnostics controls are safety-sensitive.
  Help/tester coverage must not authorize recalculation or export mutations.
- Recovery, updater, Production, FTPS and delete controls require exact
  default-No and historical-data wording; read-only tester inspection only.
- Custom-grid columns require units, editor type, validation and save timing
  from their column definitions and handlers, not guesses from their labels.
- Repeated column shapes may share one precise Help table only when every
  covered key is declared; prose implying coverage is insufficient.

## Open implementation choices

1. Prefer a source-controlled registry consumed by Verification and Help.
   This gives one machine-checkable coverage owner.
2. A generated report alone is insufficient because generated output can
   silently normalize away unsupported or runtime-only controls.
3. Per-control Help popups are not required. Exact searchable subsections and
   field/control tables can satisfy coverage with less UI clutter.

The registry format and complete candidate rows are the remaining v50.4.0
implementation work. No exhaustive Help content is accepted until that ledger
can detect missing additions.

Report previews, HTML/TXT/PDF exports and opted-in public report templates now carry safe Flexible aggregates for actual scope.
Existing report controls and help destinations own generation; flexible-testing.overview explains statistics, method groups and privacy.
No new editable controls; fallback PDF continuation preserves all results. Existing scenario authorization and publish opt-ins remain.

v66.0.5: Rankings Dashboard, Category Rankings and Awards & Winners add Flexible read-only evidence sections.
FlexibleRanking/Category/AwardCategoryFilter and ExportFlexibleRanking/Category/AwardCsv belong to analysis.rankings,
analysis.category-rankings and analysis.awards. Each uses its own category; physical/visible scope filters remain shared.
Test setup expanders expose saved internal methods only; CSV/report renderers project safe identifiers and numerical conditions.
No editable grid or measurement field is added. Standard noneditable ComboBoxes retain native keyboard navigation.
Reset restores All Flexible categories; refresh/empty-scope clearing and successful saved-measurement refresh own recalculation.

v66.0.6: FlexibleVideo/Recommendation/ResearchChoice, CopyFlexible*Brief and SaveFlexible*Idea use stable AutomationIds.
Help material-detail.video-planner, material-detail.recommendations and youtube.overview own the dataset opportunity selectors,
single-line material/topic choices, method details in the result panel, clipboard action and explicit saved-idea snapshot action. Existing selected-material panels stay.
Dashboard/AI topics cover visible/processed scope, declared topic limits, safe aggregate preview and unchanged consent boundary.
No new editable grid is introduced. Before saving, the existing idea grid commits cell/row edits through the accepted shared flow.
Detail clearing neither clears nor rebinds the global saved queue; existing editable-grid handlers/persistence remain supported.

## v66.0.7 Flexible analytics
material-detail.analytics owns FlexibleAnalyticsEvidence and the generated native-unit charts, scoped by existing Chart Mode.
material-detail.compare owns additional SD/CV/range in the accepted read-only comparison. No new editing or persistence controls.

v66.0.7 Compare correction: material-detail.compare owns one condition table; FlexibleCompareSetup expanders are retired.
Saved method snapshots remain supported by data entry, Mechanical detail, analytics and report consumers.

v66.0.8: material-detail.video-planner and youtube.overview own Flexible candidates in the existing read-only discovery grids.
No controls/IDs or editing path added. Copy actions use current generated facts; saved records are not rewritten.

v67.0.0: website.preview owns Flexible Testing, synchronized web filters, filament selection and Mean/SD/CV tooltips.
No WPF data-entry control is added; website keyboard/tooltip/selection verification is browser-owned.

### v67.0.1 — Horizontal website charts

website.preview owns horizontal labels, end values and SD whiskers; existing chart identities and filtering remain unchanged.
No editable WPF surface or new AutomationId. Browser visual checks and owner acceptance own label readability.

### v67.0.2 — Flexible whitepaper methods

help.whitepaper owns Chapter 8 Recovery and established Shore A/D procedure: 50 x 50 x 8 mm, 24 h, five locations, 10 s.

Flexible testing Help owns the read-only Shore location statistics column and dashboard rows; website.preview owns its popup.
Each specimen retains valid reading count, mean, sample SD and CV; independent-specimen statistics remain separate.
No editable field or input handler changes. Existing Shore rows retain their saved dwell, thickness and identities.

### v67.0.4 — Flexible list layout and ordering

flexible-testing.overview owns the larger bounded Session and specimen lists, page scrolling and numeric Specimen header sorting.
No new input field or AutomationId. Existing shared click/keyboard handlers and deferred save path remain; sort commits edits first.
Owner visual/input acceptance is required; pure numeric ordering is added to Full Verification without pixel assertions.

### v67.0.5 — Flexible session templates
flexible-testing.overview owns the 10 Compression + 1 Shore template, prepared blank rows and FlexibleCorrectPrintLayers.
settings.controls-fields owns eight new default rows and validation; no new input editor or keyboard contract.
The print-layer action confirms its all-session scope, backs up first and preserves measured values; no automatic startup mutation.

### v67.0.6 — Retired Flexible controls
flexible-testing.overview no longer exposes FlexibleCorrectPrintLayers or the Legacy Experimental Run column.
The previous v67.0.5 correction ownership is historical; no Help action remains. Saved legacy metadata stays database-owned.

### v67.0.7 — Session numeric ordering
flexible-testing.overview owns initial numeric Session order and numeric header toggling; no new control or editor.
The specimen numeric comparer and shared edit-commit helpers are reused. Other headers retain ordinary WPF sorting.

### v67.0.8 — Shore template defaults
flexible-testing.overview covers dedicated Shore defaults and the one-time backup-first repair of unused legacy rows.
Existing editors and Settings handlers remain; no new control or AutomationId. Measured/custom rows are preserved.

### v67.0.9 — Flexible selection isolation
flexible-testing.overview owns synchronized Session/specimen selection, keyboard navigation and commit-before-switch behavior.
Existing six grids, input controls and AutomationIds retained. Reading actions reject stale/out-of-session specimen selections.

## v70.0.2
Existing Izod/Charpy, Charts and Rankings Help now explains 80 kJ/m² references, score capping and unchanged raw results. No control/AutomationId or editor changes. Coverage gate and owner readability check required.

## v70.0.3
Analytics radar scales uniformly to double size; horizontal/vertical scrolling supports smaller windows. No new controls or Help destinations. Existing scoring Help remains accurate; stale on-screen introductory scoring text corrected. Visual readability acceptance required.

## v70.0.4
Existing Engineering Whitepaper Help documents Izod/Charpy coverage and website companion PDF regeneration. No control or AutomationId changes.

## v70.0.5
website.preview owns Izod/Charpy hover/click/keyboard evidence, pinned scrolling, same-method MaterialID ownership and grouped-result limits. Static bottom list retired; no new WPF control or editor. Owner accepted the reviewed preview presentation on 2026-11-05; normal Release promoted.

## Flexural foundation/input preview — v71.0.10 (2026-12-06)

Owner: `measurements.flexural`; source `MainWindow.Flexural.cs`; state manual-only,
owner runtime acceptance pending. Navigate > Measurements & Testing > Flexural
Measurements uses accepted Tensile/Layer Adhesion FAST editor. Five specimen groups
own D1/F1/D2/F2/EndD/EndF/MaxF, Outcome and Positions confirmed. Series / Specimen
Details owns print orientation/date/operator/profile/printing conditions/notes,
versioned equipment capacity/resolution/accuracy/calibration/fixture, and specimen
geometry/nominal dimensions/peak position/exclusion reason/quality/operator/notes.
Save Details explicitly commits; Cancel discards. History selects one series only;
New Test Series preserves old series. Use End Force as Max needs specimen choice and
explicit confirmation; it does not establish a genuine peak. Reset Columns confirms
layout reset only. Summary and save status are read-only. No automatic publication,
owner-data test, conversion of stiffness, Overall change or result-cap reuse.
Future Material Details/website/radar owner reference: 5,000 MPa = 100, not yet delivered.

Flexural footer followup: NativeCountStatusText counts distinct active MaterialIDs with valid numeric results in non-development series, including measured zero. It ignores filters, selected history, invalid/excluded/missing outcomes; updates after committed save, startup and guarded fixture cleanup. Owner visual acceptance pending.

Extended Flexural1.1: measurements.flexural owns118columns65potentially editable fields, conditional Break editing, four computed cells per specimen, new-series confirmed-limit dialog, readonly Method/Statistics and sample calculations. Existing IDs retained; new IDs registered. Ref/Max/Break and explicit peak independent; original1.0 authoritative End fields retained in supported legacy details. All v1.1 outcome rates/NULL/nominal-limit/saving rules updated; owner focus/readability acceptance pending.

### Flexural UI workflow optimization — v71.0.12 current candidate

`measurements.flexural` owns the `Measurement Entry` / `Flexural Results` tabs.
The current default supersedes the earlier preview: 74 columns, with
45 potentially editable specimen fields, five horizontal groups and the first
three canonical identity columns frozen. Positions confirmation is no longer a
manual entry field. A committed valid F1/F2/Ref F accepts the matching available
position with nominal/overridden provenance; missing Max D/Break D stays missing.
Historical confirmation is retained; Peak remains explicit observed evidence.

Registered controls include three independent visibility switches (sample
calculations off, advanced statistics off, summary results on), `Reset View`,
Sample 1–5, Summary and Next incomplete
specimen. Settings persist locally; visibility/navigation preserve the selected
row and use in-memory grid data without a database reload. Hidden and calculated
cells and inactive Break fields are skipped by keyboard navigation. Manual
displacement overrides remain available in Series / Specimen Details > Sample
1–5. D1, D2 and End D/reference Ref D are removed from every entry visibility set;
Max D and Break D remain per specimen. The redundant Force-first navigation
control and its ID are retired. All options expose 170 columns; disabling summary
and advanced statistics gives 59 entry columns.

`settings.overview` / Settings Manager > General Settings owns Section Flexural
rows D1, D2 and End D (mm), using existing FAST Settings controls/AutomationIds.
Save Settings explicitly persists prospective defaults. Only new series copy
them into snapshots; existing raw/actual displacements and historical provenance
are preserved. No new Settings surface or modal interaction is introduced.
Rounded display text opens the full
precision value for editing; unchanged editors do not save or alter provenance
or publication approval. Calculations and raw precision remain authoritative.

Results IDs cover read-only material/specimen grids, complete statistics,
method/equipment/warnings, text/completion filters and comparison charts. Existing
Materials filters also constrain Results. Missing chart metrics are omitted;
measured zero remains. Export CSV / Export HTML Report write the visible scope
locally, with report authorization checked before dialogs/writes and disposable
automation output confined to its profile. No export changes measurements,
approval or online publication. Private notes/operators are excluded.
Complete statistics retain independent valid n. With n=1 a mean may be present
while SD/CV require two valid samples; strength still requires its own confirmed
peak/fracture and original-scope criteria. No missing sample or result is invented.

Help and runtime IDs are synchronized in this increment. Deterministic workflow
and report contracts belong to the existing disposable acceptance runner;
owner runtime keyboard, frozen-column usability, chart/report appearance and
Help readability/navigation acceptance remain required and pending. No build,
reflection or registry-only check closes those manual acceptance conditions.

## v71.0.31 Flexural native website generation and publication
Existing website.preview / website.production-generate / website.ftps-test / website.ftps-production destinations now own automatic latest-saved non-development Flexural snapshots. Preview includes numeric specimen points under a local-review banner. Existing generation confirmation approves summaries+numeric points for one frozen output; no stored measurement flag, generic public-detail setting or private-note approval is changed. Drift while reports prepare aborts/requires fresh review. No new editable WPF field, button, AutomationId or destructive scenario. Existing guarded Verification renders synthetic snapshots through the actual native HTML pipeline without writes; native FTPS remains blocked in disposable profiles. Owner-approved web presentation30 is retained; same measurement table and input handlers remain accepted.

## v71.0.33 — seven required tests (2026-12-07)
Supersedes the earlier eight-module completion rule: Materials Fully tested requires Tensile, Stiffness, Heat, Izod, Charpy, Torsion and Flexural. One to six required tests are Partially tested; zero is Not tested. Legacy Impact and Flexible do not contribute. Historical evidence, independent module flags, filters and score policy remain supported. Existing Full Verification covers every required-test subset and all optional flag combinations; no editor or automation authorization boundary changes.

## v71.0.34 — Flexible completion (2026-12-07)
In Flexible = Yes selects the Flexible completion rule: valid saved Shore A or D plus compression force results give Fully tested; either alone is Partially tested; neither is Not tested. Other materials retain the seven-test rule. Existing validity projections own eligibility; inactive sessions, invalid readings and unreached compression targets do not qualify. Materials and website/report completion share the rule. Reused generated portals refresh manufacturer completion counts. No editor or publication authorization change; existing Full Verification and disposable smoke own deterministic acceptance.

## Base materials website reference — 2026-12-09
Existing website.preview owns generated #base-materials navigation, saved public catalog settings, source-linked general/storage guidance and independent mean/min–max/count semantics. Base Materials app editing is unchanged; no new WPF field, editor, AutomationId or mutating scenario. Local profile paths are excluded. Read-only website select baseMaterialSelect is covered by website.preview and deterministic DOM/aggregation checks. Owner accepted presentation/navigation and the Range correction; native publication and independent HTTPS/CSP/browser verification passed.

## Shrinkage foundation (2026-12-11)

`measurements.shrinkage` owns the Shrinkage Measurements tab, Navigate command, five FAST length fields, notes/date, reset layout, saved status, calculated statistics, Material Detail summary, read-only In Shrinkage, footer count and Analytics axis. Owner runtime/editor/Help acceptance pending. Ordinary completion requires eight modules; Flexible requires Shore + compression + Shrinkage. No live publishing authority is inferred.

## Shrinkage Material Detail follow-up — 2026-12-11

Owner accepted FAST input. `measurements.shrinkage` now owns structured first General group (`MaterialDetailsShrinkageGeneral`), dedicated Mechanical mean/statistics/raw length card and Charts fixed-reference score/source card. Compare includes missing Torsion orientation and Flexural per-series evidence. Read-only output only; stable AutomationIds and deterministic persisted-consumer checks extended. No editable surface, schema, publication or scenario authority changed. Owner visual review pending.

Shrinkage radar correction2026-12-11:measurements.shrinkage now documents0–2mm shortening, equivalent0–2.5% on80mm; General/Mechanical/Charts/Analytics/Compare/report/website projections share the policy. Existing output IDs retained; no new controls.
