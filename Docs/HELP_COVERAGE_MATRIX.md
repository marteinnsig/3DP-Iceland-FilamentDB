## Website analytics · 2026-12-28

| Surface | Help destination | Coverage |
|---|---|---|
| Website Export → Generate Production | `website.production-generate` | One Google Tag Manager installation on the main Production page. Opening a local Production copy can contact Google. Preview and Test omit the tag. |
| Website Export → Publish Website Production | `website.ftps-production` | The publisher checks the security policy. The owner manages consent in Tag Manager and verifies visits in Analytics. |

## Filament Selector · 2026-12-28

| Surface | Help destination | Coverage |
|---|---|---|
| Website → Filament Selector | `website.preview` | All manufacturers and All materials by default. One measurement sorts by value. Two to five use Equal weights by default. Custom weights offers percentage sliders and fields with individual locks. Unlocked weights share the remainder. All selected results are required. Covers measurement changes, scoring scales, measured zeros and Reset all. |

## Shared Overall rating · 2026-12-28

| Surface | Help destination | Coverage |
|---|---|---|
| Material Detail → Charts and Analytics | `material-detail.charts`, `material-detail.analytics` | Weights, eligibility, group averages and separate radar axes. |
| Rankings Dashboard and Category Rankings | `analysis.rankings`, `analysis.category-rankings` | Measured weight, CSV export, independent 7% impact methods, missing scores and measured zero. |
| Measurements | `measurements.flexural`, `measurements.torsion`, `measurements.shrinkage` | Latest series modulus in MPa, peak torque in N·m and signed shrinkage from 80 mm. |
| Public report builds and Website Preview | `reports.public-builds`, `website.preview` | Same Overall for the same evidence. Report peers, ranks and alternatives use the public-report selection. Website DATA covers all active materials. Previously generated artifacts retain their values. |

## Website radar and historical impact · 2026-12-28

| Surface | Help destination | Coverage |
|---|---|---|
| Filament Database → Selected filament performance profile | `website.preview` | Ten axes for both the filament and group. Izod and Charpy remain separate. |
| Filament Database → Legacy Impact — historical comparison | `website.preview` | Final chart, Flat and Upright readings, filters and units. |
| Reports → Public report builds | `reports.public-builds` | Material reports retain the historical reference. |

## Materials filters · 2026-12-21

| Surface | Help destination | Coverage |
|---|---|---|
| Navigate → Materials & Setup → Materials → Filters → Test status | `materials.overview`, `materials.controls-fields` | Search Help for **Find missing measurements**. Overall and per-measurement choices, overlapping counts, persistence, Clear and Clear All Filters. Owner accepted the filters on 2026-12-21. Separate Help feedback was not recorded. |

## Workspace scrolling preview · 2026-12-18

| Surface | Help destination | Coverage |
|---|---|---|
| Help > Documentation | `start-here` | Search for Scrolling across workspace tabs. Live dragging on both axes, paging, Shift-click and Escape. Owner approved scrolling for local Release. Individual Help checks were not reported. |
| Navigate > Materials & Setup > Materials | `materials.controls-fields` | Commit on movement and background viewport retention. Owner confirmed smoother scrolling. |
| Materials & Setup > Base Materials and Configuration > Settings Manager | `base-materials.controls-fields`, `settings.controls-fields` | Scrolling commits a cell. General and Deployment save rules remain distinct. |
| Measurements & Testing > measurement tables | `measurements.controls-fields`, `measurements.tensile`, `measurements.impact`, `measurements.stiffness`, `measurements.thermal-deflection`, `measurements.flexural`, `measurements.shrinkage`, `measurements.torsion`, `measurements.pendulum-impact` | Live scrolling, cell validation, frozen columns where applicable and date rejection in Heat Deflection. |
| Flexible Material Testing | `flexible-testing.overview` | Session, specimen and reading tables, outer page and Comparable Results. Saved Stress Relaxation remains hidden. |
| Manufacturers, Experimental Testing, Purchase Orders, Inventory, Usage | `manufacturers.controls-fields`, `experimental.controls-fields`, `purchase-orders.controls-fields`, `inventory.controls-fields`, `usage.controls-fields` | Dragging inside a virtualized table preserves its native editing and selection workflow. |

## Torsion nominal shear stress — v71.0.35

Existing settings.controls-fields/settings.overview own Specimen diameter in General Settings Section Torsion (mm,default6), validated finite positive and applied only on Save Settings to all current derived results. This global assumption is distinct from historical per-specimen snapshots. Existing shared Settings Value editor/AutomationIds remain. measurements.torsion owns five new read-only fields: Flat/Upright nominal MPa mean+sampleSD and assumed diameter,38 total columns/15computed/10raw torque editors. It also owns Material Detail and the additional website MPa chart/click geometry; raw N·m/CV/radar unchanged. Existing FAST focus/navigation/save path reused and owner keyboard/Help/visual acceptance is pending. Technical Whitepaper section5A and the refreshed methodology-torsion article describe matching formula, units, worked example, saved/export ownership and elastic-model limits. Existing guardedCRUD and Verification contracts extended; no new control or remote authorization.
## Flexural Behavior Explorer averages · 2026-12-28

`website.preview` covers the filtered Filaments dropdown, paired averages,
sample counts, individual evidence and both plots. Web controls are covered by
the export and JavaScript tests. The owner approved the graph. In-app Help
readability was not separately reviewed.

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

## v71.0.16 — current automatic status contract

`measurements.flexural` owns40 editable fields (eight per sample), no manual Outcome,
and five far-right read-only S# Status columns after summary/advanced results.
Default74/all170/no-summary59 remain unchanged. New v1.1 Break D/F always accept
fracture-first entry. Positive valid Break D or nonnegative valid Break F yields
Fractured; otherwise all three valid forces yield Tested, partial In progress, none
Not tested. Clearing fracture evidence restores the applicable automatic status.
Writes occur only on measurement commits; reads do not mutate outcomes. Schema51
supports this contract. Valid F1/F2 gives immediate modulus; two valid pairs enable
CV independently of manual outcome. Explicit genuine Peak never gates E/CV/MaxStress
and fracture never auto-confirms Peak. Legacy v1.0/exclusions/copy route remain.
Earlier manual Outcome and conditional gray Break instructions are superseded for
new v1.1. Owner runtime keyboard and transition acceptance remain pending.

## v71.0.15 — current strength scope contract

`measurements.flexural` default Strength uses shared `OriginalScopeStrength`, qualified
v1.1 only. Legacy calculations are preserved; Historical v1.0 strength (unqualified
scope) is a separate full Results/Details field and never supplies conventional Strength.
v1.1 retains within-reference qualification and separate extended peak beyond reference.
No layout change: fifteen summary fields, default74/45editable, all170/no-summary59.

## v71.0.14 — current Flexural entry/statistics contract

`measurements.flexural` owns Use Extended Entry (`FlexuralUseExtendedEntry`), explicit
new v1.1 copy from selected v1.0 with original/source evidence retained and approval
cleared. Unambiguous End readings map only to reference or break according to outcome;
NotTested remains unchanged; no peak/Max D is fabricated and startup does not convert.
Retained legacy locks and conditional Break editing have contextual hover explanations.
Saved method positions label force columns; actual overrides stay in specimen Details.
Fifteen compact summary fields give default74/45editable; all170/no-summary59. Means
have no inline n suffix; Valid samples owns modulus count and metric hover owns each
independent count. Singleton SD/CV says Needs 2 samples; zero-mean CV stays undefined.
Summary order is Modulus, Strength, EndpointStress, MaximumStress, ExtendedPeakStress,
MaximumDeflection, MaximumStrain, BreakStress, BreakStrain, ModulusCv, ModulusCount,
FractureCount, FractureRate, ConfirmedPeakRate, Quality. SD is advanced/Results only.
Strength is original-scope; extended peak stays separate; maximum measured stress may
include StoppedBeforePeak without genuine-peak evidence. Max deflection never substitutes End D.
NotTested additional specimens do not raise n. Full analysis remains read-only Results.
Registry/control ownership updated; owner visual, hover, keyboard and copy acceptance
remain pending. Existing eight-module Materials contract is unchanged.

## v71.0.13 — current material coverage contract

Materials read-only In Torsion/In Flexural, Module filter choices, Material Detail flags
and descriptive CSV/report coverage are owned by `materials.controls-fields`.
The FAST registry has 58 columns. Fully tested requires eight modules: Tensile, Legacy
Impact, Stiffness, Heat, Izod, Charpy, Torsion, Flexural. Flexible remains orthogonal.
Numeric zero counts; Torsion needs one valid reading in either orientation; Flexural
needs one valid numeric non-development-series result, regardless of selected history
or provisional publication approval. NotTested and notes alone are not presence.
Neither five-sample completion nor public approval follows from module presence.
Overall rating weights remain unchanged. Existing CRUD/Verification owns deterministic
status/count/report consistency; owner visual/readability acceptance remains pending.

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

# Help Coverage Matrix

Version: v64.0.5 flexible direct-edit and displacement-default coverage

Purpose: authoritative inventory for the v50.2 per-tab reference milestone.
This matrix records every supported UI surface, its owner, required reference
coverage, stable Help destination and delivery increment. A row is not complete
merely because a coarse overview mentions the tab.

## Structural baseline

- 24 top-level tabs.
- 16 nested tabs.
- 40 total tab surfaces.
- 143 declared WPF buttons.
- 30 menu items.
- 100 existing WPF AutomationIds.
- 136 click handlers across the MainWindow implementation.
- Additional runtime-built Recovery, Verification, Diagnostics and document
  windows.

Every reference section must state:

1. Purpose and prerequisites.
2. Commands and their side effects.
3. Editable versus read-only fields.
4. Auto-save, immediate-save or explicit-save behavior.
5. Filters, selection and comparison scope.
6. Validation/status meanings.
7. Destructive confirmation and history rules.
8. Cross-tab inputs and downstream handoffs.

## Exact tab registry

Top-level tabs (22):

| Tab | Planned overview Help ID |
|---|---|
| Materials | `materials.overview` |
| Manufacturers | `manufacturers.overview` |
| Purchase Orders | `purchase-orders.overview` |
| Printers | `printers.overview` |
| Print Job Quotes | `print-job-quotes.overview` |
| Inventory | `inventory.overview` |
| Usage | `usage.overview` |
| Experimental Testing | `experimental.series` |
| Material Detail | `material-detail.general` |
| Tensile Measurements | `measurements.tensile` |
| Impact Measurements | `measurements.impact` |
| Stiffness Measurements | `measurements.stiffness` |
| Website Export | `website.overview` |
| Base Materials | `base-materials.overview` |
| Settings Manager | `settings.overview` |
| AI Assistant | `ai.overview` |
| Reports / PDF Export | `reports.overview` |
| Rankings Dashboard | `analysis.rankings` |
| Category Rankings | `analysis.category-rankings` |
| Awards & Winners | `analysis.awards` |
| Dashboard Insights | `analysis.dashboard-insights` |
| YouTube Research | `youtube.overview` |

Nested tabs (16):

| Parent | Nested tab | Planned Help ID |
|---|---|---|
| Experimental Testing | Tensile | `experimental.measurements.tensile` |
| Experimental Testing | Impact | `experimental.measurements.impact` |
| Experimental Testing | Stiffness | `experimental.measurements.stiffness` |
| Experimental Testing | Results | `experimental.results` |
| Experimental Results | Dashboard | `experimental.results.dashboard` |
| Experimental Results | Table | `experimental.results.table` |
| Experimental Results | Charts | `experimental.results.charts` |
| Material Detail | General | `material-detail.general` |
| Material Detail | Printing Profile | `material-detail.printing-profile` |
| Material Detail | Mechanical | `material-detail.mechanical` |
| Material Detail | Charts | `material-detail.charts` |
| Material Detail | Analytics | `material-detail.analytics` |
| Material Detail | Compare | `material-detail.compare` |
| Material Detail | Video Planner | `material-detail.video-planner` |
| Material Detail | Recommendations | `material-detail.recommendations` |
| Material Detail | Notes | `material-detail.notes` |

## v50.2.1 — Materials, purchasing, inventory, cost and configuration

| Surface | Stable Help ID | Owner / source of truth | Required reference coverage | Automation / current gap |
|---|---|---|---|---|
| Materials | `materials.overview`, `materials.controls-fields` | SQLite Materials and the shared measurement flags | Identity, seven multi-select filters including Test status, persisted scope, per-filter and global Clear, validation, read-only flags, publication choices and auto-save | Each In column has a Tested and a Not tested option. Overall completion follows the existing rules for ordinary and Flexible materials. Owner accepted the filters on 2026-12-21. |
| Manufacturers | `manufacturers.overview` | SQLite Manufacturers + Material relationship | Fields, search, archived scope, Add, Duplicate, exact-name binding, Archive/Restore, Delete, rename propagation and auto-save | Tab, grid, filters and most actions lack IDs |
| Purchase Orders | `purchase-orders.overview` | SQLite PO/lines + purchasing services | Header/line fields, lifecycle, ECB, landed costs, receiving, Material/Inventory creation, attachments and deletion | Tab/ECB only; both grids and almost every action lack IDs |
| Inventory | `inventory.overview` | SQLite Inventory + `InventoryEngineService` | Spool fields, filters, summaries, Add, Duplicate, Delete, Refresh, validation, auto-save and Usage handoff | Entire tab currently lacks IDs |
| Usage | `usage.overview` | Accepted Usage ledger + atomic Inventory transaction | Event inputs, Record, Correct, Cancel, fixed units, spool decrement, totals, ledger and append-only history | Good core IDs; several inputs, Cancel and totals missing |
| Printers | `printers.overview` | SQLite Printers + `PrinterRateService` | Rate fields, Add, Duplicate, Archive/Restore, Delete, Save, auto-save and quote handoff | Strong ID coverage |
| Print Job Quotes | `print-job-quotes.overview` | SQLite saved quote snapshots | Customer/currency, Material evidence, Printer/time/labor inputs, calculation, Save, history, PDF and explicit Delete | Key paths covered; most numeric inputs/evidence/status missing |
| Base Materials | `base-materials.overview` | SQLite Base Material Catalog | Profile fields, public base-material guidance source, Add, Duplicate, Delete, Reset Columns, binding, rename propagation and relationship blocks | Tab/key actions covered; grid, Reset and status missing |
| Settings Manager | `settings.overview` | SQLite settings and document branding | Settings fields, prospective effects, document PNG limits/save/fallback, commands and safety boundaries | Branding layout remains owner-manual |

Required leaf destinations:

- `materials.records-and-fields`
- `materials.filters`
- `materials.lifecycle`
- `materials.validation-and-save`
- `materials.publication-boundaries`
- `manufacturers.fields-and-autosave`
- `manufacturers.binding-and-renames`
- `manufacturers.archive-delete`
- `purchase-orders.order-header`
- `purchase-orders.ordered-items`
- `purchase-orders.exchange-rates`
- `purchase-orders.landed-costs`
- `purchase-orders.receiving`
- `purchase-orders.material-inventory-handoff`
- `purchase-orders.attachments-and-delete`
- `inventory.spool-records`
- `inventory.filters-and-summary`
- `inventory.edit-save-validation`
- `inventory.material-usage-handoff`
- `usage.record-event`
- `usage.inventory-linked-consumption`
- `usage.ledger-and-totals`
- `usage.corrections`
- `printers.fields-and-rates`
- `printers.save-archive-delete`
- `printers.quote-handoff`
- `print-job-quotes.customer-and-currency`
- `print-job-quotes.material-cost`
- `print-job-quotes.printer-time-labor`
- `print-job-quotes.calculate-and-save`
- `print-job-quotes.history-pdf-delete`
- `print-job-quotes.immutability`
- `base-materials.profile-fields`
- `base-materials.catalog-editing`
- `base-materials.exact-name-binding`
- `base-materials.relationship-delete-rules`
- `settings.general-measurement-calculation`
- `settings.currency-and-purchasing`
- `settings.deployment`
- `settings.save-reload-defaults`
- `settings.prospective-change-boundary`

## v50.2.2 — Measurements, Experimental Testing and engineering analysis

| Surface | Stable Help ID | Owner / source of truth | Required reference coverage | Automation / current gap |
|---|---|---|---|---|
| Tensile Measurements | `measurements.tensile` | SQLite raw samples + `ResultsService` | Visible Material scope, Upright/Flat inputs and ranges, computed fields, date, notes, validation, auto-save and Reset Columns | Tab/host covered; Reset and field surface not covered |
| Impact Measurements | `measurements.impact` | SQLite raw samples + `ResultsService` | Visible Material scope, percentage inputs/ranges, computed fields, governed Settings, validation, auto-save and Reset | Tab/host covered; Reset and field surface not covered |
| Stiffness Measurements | `measurements.stiffness` | SQLite raw inputs + `ResultsService` | Revolutions/degrees ranges, computed deflection/modulus, Settings, validation, auto-save and Reset | Tab/host covered; Reset and field surface not covered |
| Experimental Series | `experimental.series` | SQLite Series graph | Add, Duplicate, Delete, Find, Active only, Clear, Material/experiment/unit/baseline/Website/Active/Notes and readiness | Core IDs good; Clear and nested tabs missing |
| Experimental Runs | `experimental.runs` | SQLite Runs graph | Add, Duplicate, Delete, lifecycle, measured date, baseline uniqueness, Active/history and persistence | Core action/grid IDs present |
| Experimental editors | `experimental.measurements` | Run measurement rows + `ResultsService` | Tensile/Impact/Stiffness raw and computed fields, dates, notes, validation and auto-save | All legacy nested tabs have IDs; grids remain outside v50.2.4 navigation |
| Flexible Material Testing | `flexible-testing.overview` | SQLite session/specimen graph + `FlexibleMaterialTestingService`; Settings Manager owns new-specimen geometry defaults | Prospective diameter/height/Shore-thickness defaults, immutable specimen snapshots, readings and comparable statistics | v64.0.6 covers first-click editor focus plus Tab/Shift+Tab/arrow navigation; physical input remains owner acceptance |
| Experimental Results Dashboard | `experimental.results.dashboard` | Selected Series comparison | Scope label, baseline/best/recommended cards, readiness and active/history effect | Nested tab ID covered |
| Experimental Results Table | `experimental.results.table` | Selected Series comparison | Rank, metrics, delta-to-baseline, CV and baseline highlighting | Nested tab ID covered |
| Experimental Results Charts | `experimental.results.charts` | Selected Series comparison | Metric charts, baseline-normalized chart and baseline prerequisite | Nested tab ID covered |
| Material Detail General | `material-detail.general` | Selected Material + `MaterialDetailService` | Identity and dynamically grouped read-only fields | Parent/nested tab IDs covered |
| Material Detail Printing Profile | `material-detail.printing-profile` | Base Material Catalog | Controlled baseline, public BaseMaterialId consumption, per-field Not recorded and non-manufacturer boundary | Nested tab ID covered |
| Material Detail Mechanical | `material-detail.mechanical` | Canonical calculated results | Test/publication status, tensile/impact/stiffness, reliability and expanded data | Nested tab ID covered |
| Material Detail Charts | `material-detail.charts` | Canonical normalized metrics | Five-axis profile, score meaning and scientific-rating limitation | Nested tab ID covered |
| Material Detail Analytics | `material-detail.analytics` | Visible canonical results | Chart mode, multi-select results, radar selection and Clear | Nested tab ID covered; action controls remain outside navigation sweep |
| Material Detail Compare | `material-detail.compare` | Selected comparison Materials | A-D selectors, Use Selected, winners and deltas | Nested tab ID covered; action controls remain outside navigation sweep |
| Material Detail Video Planner | `material-detail.video-planner` | Local creator-planning records | Filters, Refresh, ideas lifecycle, dashboard, Clear, prompt copy and read-only candidates | Nested tab ID covered; action controls retain separate contracts |
| Material Detail Recommendations | `material-detail.recommendations` | Recommendation services | Filters, Refresh, details/evidence, alternatives, cautions, prompt and Video Planner handoff | Nested tab ID covered; actions retain separate contracts |
| Material Detail Notes | `material-detail.notes` | Currently unavailable placeholder | State exact current availability; never claim the whole app is read-only | Parent/nested tab IDs and corrected guidance covered |
| Rankings Dashboard | `analysis.rankings` | Current visible Materials projection | Metrics, filters, Top 10/25/50/100/All, Reset, Refresh, CSV and missing-score omission | Top-tab ID covered; action controls remain outside navigation sweep |
| Category Rankings | `analysis.category-rankings` | Current visible grouped projection | View mode, filters, rows/group 5/10/50/100/All, Reset, Refresh and CSV | Top-tab ID covered; action controls remain outside navigation sweep |
| Awards & Winners | `analysis.awards` | Current visible award projection | Award set, filters, Reset, Refresh, CSV, winner/runner-up and reasoning | Top-tab ID covered; action controls remain outside navigation sweep |
| Dashboard Insights | `analysis.dashboard-insights` | Current database projection | Counts, highest metrics, narrative insights and refresh ownership | Top-tab ID covered |

Important scope contract:

- Rankings default row count is Top 25.
- Category Rankings default rows per group is 10.
- Materials search/filter scope affects measurement visibility and all global
  analysis surfaces.
- Experimental Results remain selected-Series scoped.

v50.2.2 accepted status: all 22 destinations above exist as searchable Help
sections. Deterministic ID, mapping, scope and stale-guidance gates plus owner
runtime/visual acceptance pass.

## v50.2.3 — Reports, Website, Assistant and creator/output tools

| Surface | Stable Help ID | Owner / source of truth | Required reference coverage | Automation / current gap |
|---|---|---|---|---|
| Reports / PDF Export | `reports.overview` | Reporting pipeline/services | 12 templates, scope, preview/export, packages, BaseMaterialId guidance, per-field fallback and local-only evidence | Only tab, folder/status/log and public package have IDs |
| Website Export | `website.overview` | SQLite template + website/report/publish services | Folder, templates, Preview, Production generation, FTPS Test/Production, restore, credential and evidence boundaries | Only top tab has ID |
| AI Assistant | `ai.overview` | Local deterministic scoped analysis | Visible MaterialID scope, briefs, sessions, collections, coverage status, dashboards and read-only output | Partial automation coverage |
| YouTube Research | `youtube.overview` | Local generated creator research | Generate, seven clipboard actions, thumbnails, comparisons, gaps, calendar, playlists and candidates | Entire tab/actions lack IDs |

Required leaf destinations:

- `reports.current-report`
- `reports.engineering-package`
- `reports.public-builds`
- `reports.scope-and-output`
- `reports.preview-evidence`
- `website.folder`
- `website.templates`
- `website.preview`
- `website.production-generate`
- `website.ftps-test`
- `website.ftps-production`
- `website.restore`
- `website.logs-evidence`
- `ai.visible-scope`
- `ai.planning-briefs`
- `ai.sessions`
- `ai.collections`
- `ai.coverage-status`
- `ai.output`
- `youtube.generate`
- `youtube.copy-actions`
- `youtube.thumbnail`
- `youtube.comparisons`
- `youtube.gaps`
- `youtube.calendar`
- `youtube.playlists`
- `youtube.candidates`

## Menus and runtime support surfaces

| Surface | Stable Help ID | Required coverage | Delivery |
|---|---|---|---|
| File menu / Storage | `menu.file-recovery`, `menu.storage` | Recovery Center, Choose Storage Folder, Exit and storage mutation boundary | v50.3 |
| Materials menu | `menu.materials` | Lifecycle commands plus Clear Search/Filters; same owners as Materials tab | v50.2.1; v54 global Clear wording |
| Navigate menu | `menu-runtime.controls-fields` | Six read-only groups map 22 commands to stable top-level tab destinations | v59.0.2 |
| Tools validation | `menu.tools-validation` | Validate Materials and mutating Rebuild Computed Fields; prototype retired | v59.0.3 |
| Tools updates/releases | `menu.updates`, `menu.release-publishing` | Update readiness/check/apply and application release/update publishing, distinct from Website FTPS | v50.3 |
| Help menu | `menu.help` | Documentation/F1, whitepaper, Changelog, Verification, Diagnostics and About | v50.2.4 candidate implemented |
| Recovery Center | `recovery.overview` | Catalog, verify, guarded restore, SQLite/Excel backup/restore and storage | v50.3 |
| Verification Center | `verification.overview` | Refresh, mutating Recalculate, export, PASS/FAIL and READY FOR PUBLISH | v50.3 |
| System Diagnostics | `diagnostics.overview` | Refresh, integrity, mutating recalculation, export and evidence sections | v50.3 |
| Whitepaper | `help.whitepaper` | Governed PDF export | v50.2.3 |
| Changelog | `help.changelog` | Packaged release history viewer | v50.2.3 |
| About | `help.about` | Version, storage model, license and notices | v50.2.3 |

### v50.3 planned safety and recovery destinations

- `menu.file-recovery`
- `menu.storage`
- `menu.updates`
- `menu.release-publishing`
- `recovery.overview`
- `recovery.catalog-and-verification`
- `recovery.sqlite-backup-and-restore`
- `recovery.excel-disaster-recovery`
- `verification.overview`
- `diagnostics.overview`
- `updates.guarded-apply-and-recovery`
- `publishing.application-release-and-update`
- `publishing.website-safety`
- `troubleshooting.verification-fail`
- `troubleshooting.backup-restore-blocked`
- `troubleshooting.interrupted-update`
- `troubleshooting.publish-failure`
- `troubleshooting.support-evidence`

v50.3 automation may open, inspect and close Recovery, Verification and
Diagnostics in a disposable profile. It must not invoke restore, recalculation,
update apply/recovery, Production, FTPS or owner-database/storage mutation.

v50.3.0 accepted status: all 18 planned destinations exist. Disposable
profile `20260727120029-14c0556f` passes read-only Recovery/Diagnostics/
Verification inspection, Full Verification 374/374 and exact state equality.
Owner runtime/safety acceptance passes on 2026-07-27.

v50.2.3 accepted status: all 34 overview, leaf and packaged Help destinations
contain substantive multi-paragraph control, scope, write, failure, evidence
and handoff guidance. The initial short leaf draft was rejected during owner
review. Profile `20260727111924-0056eda1` passes the refreshed deterministic
gates and owner runtime/content acceptance passes on 2026-07-27.

## v50.2.4 contextual entry points and coverage accepted

- All 22 top-level and 16 nested tabs have unique stable AutomationIds.
- F1 and Help for Current View share one nested-aware central Help resolver.
- Documentation remains the whole-system Start-to-finish entry point.
- Experimental Tensile/Impact/Stiffness editors and Results overview now have
  their planned stable nested destinations.
- Tools validation and Help-menu references are searchable.
- The disabled Website Export Preview dead-end is retired; Open Website Export
  selects the supported tab without generating or publishing.
- Disposable profile `20260727113500-3bc427ca` visits 22/22 and 16/16 surfaces,
  passes representative contextual links and Full Verification 373/373 with
  exact logical/business-state equality. Owner runtime/UI acceptance passes on
  2026-07-27; parent v50.2 is complete.

## Confirmed stale or misleading UI/documentation

| Location | Finding | Planned owner |
|---|---|---|
| Material Detail > Notes | Says the app is still read-only | v50.2.2 |
| Rankings/Category/Awards placeholders | Say Import data in a SQLite-native workflow | v50.2.2 |
| Awards explanatory text | Refers to future website exports; current publication ownership must be stated accurately | v50.2.2 |
| Reports side panel | Historical “first production report” implementation language | v50.2.3 |
| Reports preview placeholder | Says Import data | v50.2.3 |
| Settings header | Describes only USD exchange-rate settings despite multi-currency purchasing references | v50.2.1 |
| Printer delete dialog | Says quote snapshots will be introduced in the future although they already exist | v50.2.1 |
| Website menu | Disabled Website Export Preview retired; supported Open Website Export navigation added | v50.2.4 accepted |
| Regression checklist | Remains v33.5 with obsolete REPORT-500 assumptions | v50.3 |

## Save-mode contract

| Mode | Surfaces |
|---|---|
| Auto-save after edit | Materials, Manufacturers, Purchase grids/lines, Inventory, Printers, native measurements, Experimental graph |
| Immediate command persistence | Most Add, Duplicate, Archive/Restore and governed binding actions |
| Explicit save/record | Settings Save, Save Quote, Record Usage, report/export/build actions |
| Append-only accepted history | Usage ledger and corrections |
| Saved calculation snapshot with explicit deletion | Print Job Quotes |
| Retained purchase/inventory provenance | Received purchase and Inventory history |
| Read-only interpretation | Material Detail result surfaces, Rankings, Category Rankings, Awards and Dashboard Insights |
| Evidence only | Materials Manual Backup, Verification/Diagnostics exports and generated logs/manifests |

## v50.2.0 completion assessment

Inventory is structurally complete when:

- All 38 tab surfaces above remain represented.
- Every top-level tab has a stable overview Help ID.
- Every high-risk nested workflow has a stable leaf ID.
- Every menu/runtime surface has an assigned v50.2 or v50.3 delivery owner.
- Confirmed stale guidance has a recorded repair increment.
- v50.2.1-v50.2.4 implementation uses this matrix as its coverage contract.

## Mandatory v50.4 exhaustive control and editable-field audit

v50.2 proves stable Help destinations and navigation for the 38 recorded tab
surfaces. It does not claim that every individual control or editable grid
field has its own complete explanation. v50.4 must rebuild the structural
baseline and close that deeper gap after v50.3.

The v50.4 ledger must include every supported:

- top-level and nested tab, menu, runtime-built window and dialog;
- button and menu action;
- checkbox, radio option, selector and filter;
- text, numeric, date, password and multiline user field;
- editable grid and every user-editable column/cell type;
- owner-drawn/custom input surface and its supported edit interactions;
- visible status, validation, readiness and disabled/hidden state needed to
  understand an action.

Each ledger row must record:

1. Stable control key and AutomationId where technically appropriate.
2. Visible label/location and canonical UI/service/data owner.
3. Exact Help section or subsection that explains the control.
4. Purpose, prerequisites, allowed values, units and default meaning.
5. Validation, auto/immediate/explicit save timing and failure behavior.
6. Side effects, destructive confirmation and historical-data rules.
7. Cross-tab inputs, downstream handoff and publication/external boundaries.
8. Deterministic coverage evidence or an explicit manual-acceptance reason.

A tab overview, handler count or AutomationId alone is not proof that its
buttons and editable fields are documented. Completion requires zero supported
controls or editable fields with missing Help coverage, deterministic drift
detection for future additions and owner runtime/readability acceptance.


### Flexural foundation/input preview (v71.0.10)

measurements.flexural owns FAST input, history, explicit details save/cancel, confirmed End-to-Max, geometry, exclusion and equipment fields. Runtime registry and inventory updated; owner keyboard/Help acceptance pending. Material Details, fixed 5,000 MPa radar, public export and methodology/whitepaper remain recorded later scope.

Flexural footer followup: existing NativeCountStatusText/start-here and measurements.flexural destinations now describe distinct active measured materials, independent of filters/history. No new input controls; visual footer acceptance remains manual.

Extended Flexural1.1 Help updates same measurements.flexural destination, new field/limit/statistics controls and migration/nominal-value boundaries. Conditional shared editor defaults unchanged elsewhere. Registry118columns and runtime IDs updated; visual/keyboard acceptance remains owner.

### Flexural entry/results workflow optimization — v71.0.12 current candidate

`measurements.flexural` now documents default 66-column / 45-potentially-editable
Measurement Entry, frozen first-three identifiers, force-linked nominal versus
overridden position acceptance, explicit Peak, conditional fracture fields,
independent persisted visibility switches, Reset View and specimen/summary jumps.
The old manual Positions confirmed interaction is superseded; historical storage
and provenance remain supported. Exact raw editor values and unchanged-editor
no-op behavior are covered alongside rounded display formatting.
Fixed D1/D2/End D (reference Ref D) are absent from all entry visibility sets;
actual overrides remain in specimen details and Max D/Break D remain in entry.
All visible options give 170 columns; no-summary/no-advanced entry gives 59.
The redundant Force-first control/ID is retired. `settings.overview` covers
Settings Manager > General Settings > Section Flexural D1/D2/End D rows in mm
and explicit Save Settings: defaults initialize only new series snapshots,
preserving existing raw readings, overrides, provenance and approval. Existing
FAST Settings IDs own these rows; no extra UI surface requires registration.

The same destination owns the read-only Flexural Results workflow, scoped
filters/sorting, individual specimens, complete statistics, method/equipment and
warnings, comparison chart, and guarded local CSV/HTML exports. Registry entries
track actual tab, navigation, switch, Results and export AutomationIds. Existing
report authorization and disposable-profile boundaries remain authoritative;
these controls do not grant website publication or measurement mutation.
Complete statistics explain independent n, unavailable SD/CV at n=1 and separate
strength criteria requiring confirmed peak/fracture evidence within its scope.
Automated contracts must cover deterministic state/provenance/navigation/export
behavior in the same increment. Owner single-click typing, Tab/Shift+Tab/arrows,
frozen scrolling, Help readability/navigation and visual report/chart acceptance
remain pending; automated PASS alone does not establish usability acceptance.

### v71.0.31 Flexural generation/publication continuity
Existing Website Preview, Generate Production, FTPS Test and FTPS Production Help pages describe latest saved readings, frozen generation-scoped approval, numeric-point scope, no generic-detail mutation and drift rejection. No new UI control/AutomationId or Help destination. Full Verification includes a read-only synthetic native Preview/public-snapshot render; no Production generation/FTPS action is automated. Owner handoff separates local generation from live publication.

## v71.0.33 — seven required tests (2026-12-07)
Supersedes the earlier eight-module completion rule: Materials Fully tested requires Tensile, Stiffness, Heat, Izod, Charpy, Torsion and Flexural. One to six required tests are Partially tested; zero is Not tested. Legacy Impact and Flexible do not contribute. Historical evidence, independent module flags, filters and score policy remain supported. Existing Full Verification covers every required-test subset and all optional flag combinations; no editor or automation authorization boundary changes.

## v71.0.34 — Flexible completion (2026-12-07)
In Flexible = Yes selects the Flexible completion rule: valid saved Shore A or D plus compression force results give Fully tested; either alone is Partially tested; neither is Not tested. Other materials retain the seven-test rule. Existing validity projections own eligibility; inactive sessions, invalid readings and unreached compression targets do not qualify. Materials and website/report completion share the rule. Reused generated portals refresh manufacturer completion counts. No editor or publication authorization change; existing Full Verification and disposable smoke own deterministic acceptance.

Base materials website reference (2026-12-09): existing website.preview destination covers the generated Base materials tab, read-only selector, catalog ownership, source distinction and measurement-range interpretation. No WPF registration change; owner presentation/navigation accepted. Native live delivery and CSP-safe Range rendering verified; existing deterministic JS contracts cover geometry, missing/zero and equal values.

| Shrinkage Measurements / FAST / details / radar / membership / footer | measurements.shrinkage | manual-only: owner keyboard and readability acceptance pending |

| Material Detail > General / Mechanical / Charts / Compare latest measurements | measurements.shrinkage | Output follow-up: deterministic tests; owner visual review pending |
