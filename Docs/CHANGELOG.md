## Windows Release and website — Google Tag Manager · 2026-12-28

The owner approved the change. The installed Windows Release and
[3dpiceland.is](https://3dpiceland.is/) now include the website integration.
The public Windows downloads and update feed remain unchanged.

The Production index loads Google Tag Manager container `GTM-MPB9GPRV`
once across the shared portal. The site owner manages consent in Tag
Manager. Use Preview to review the site without loading the tag. Opening
a local Production copy in a connected browser can contact Google.

The publisher prepares the inline hash and the fixed Tag Manager and
Analytics sources. The website release checks cover the exact Production
snippet, untagged Preview and redirects, template reuse, policy updates
and rollback. These checks use local data and an in-memory deployment.
No desktop controls, runner permissions or live tester actions were added.

An offline Chrome test used the published page, its delivered security
policy and a fresh copy of the container. It intercepted one GA4
`page_view` before interaction. No test visit was sent to Analytics.

## Windows Release and website — Filament Selector weight locks · 2026-12-28

The owner approved the preview. The installed Windows Release and the
[live Filament Selector](https://3dpiceland.is/#filament-selector) now
support locking individual percentages. Windows downloads and the update
feed remain unchanged.

In **Filament Selector**, select at least two measurements and choose
**Custom weights**. Select the padlock beside a percentage to keep it
fixed. Select it again to unlock. For example, lock Tensile at 50% and
divide the other 50% between Izod and Charpy. The remaining share and
the number of unlocked measurements appear above the sliders.

The last unlocked measurement takes the remainder. To change the split,
leave at least two measurements unlocked with some weight available.
Filters preserve locks. Replacing a measurement clears its own lock.
**Equal weights** clears the locks without changing your selection.

In the live test, Tensile stayed locked at 50% while Izod changed from
30% to 15% and Charpy from 20% to 35%. Of the 226 eligible filaments,
200 changed position, matching the independent calculation.

The website test covers locked shares, rounding, adding and removing
measurements and all lock combinations for two to five choices. The
application verifies the embedded control and template refresh. These
browser controls do not change WPF automation IDs, tester scenarios,
permissions, the database or the shared Overall rating.

## Windows Release and website — Filament Selector custom weights · 2026-12-28

The owner approved the preview. The installed Windows Release and the
[live Filament Selector](https://3dpiceland.is/#filament-selector) now
support custom percentages. The Windows downloads and update feed remain
unchanged.

Choose two to five measurements in **Filament Selector**. **Equal weights**
remains the default. Choose **Custom weights** to drag a slider or enter
a percentage for each measurement. The ranking updates as you edit.
Set the first weight, then the next. Later selections adjust first to
keep the total at 100%. Every selected result is required, even at 0%.

**Equal weights** restores equal shares without clearing the filters or
measurements. Dropping to one measurement, **Reset all** and reload also
restore equal weighting. These settings affect this browser page only.
The shared Overall rating and reports are unchanged.

The website test checks balancing, complete data, zeros, filter stability
and weighted scores. Verification checks the embedded controls and template
refresh. These controls run inside the browser, so WPF automation IDs,
runner scenarios and authorizations remain unchanged.

All 519 verification checks passed. On the live site, 75% Tensile and
25% Izod changed the position of 219 of the 226 qualifying filaments.
Returning to equal shares restored the original scores and order.

## Windows Release and website — Filament Selector combined score · 2026-12-28

The owner approved the preview. The installed Release and the
[live Filament Selector](https://3dpiceland.is/#filament-selector)
now use the same scoring rules. The Windows downloads and update feed
remain unchanged.

Select one measurement to sort by its value. Select two to five to see
**Combined score** and the points for each measurement. The score averages
the unrounded points on a 0–100 scale. Each choice carries equal weight
regardless of its position. Only filaments with every selected result
qualify. Measured zeros count.

**Tensile strength · Flat** uses the flat reading and an 80 MPa reference.
**Izod impact** uses its engineering score. Together they carry 50% each.
The live site lists 258 tensile results and 226 with both measurements.
For measurements without a fixed scale, the selector uses the full range
for that test and setup before filtering. Identical readings across that
range earn 50 points. The shared Overall rating remains unchanged.

The browser tests cover weighting, selection order, missing values, zero,
directions and filter stability. Full Data Verification checks the embedded
page and template refresh. The read-only controls run in the browser, so the
WPF automation runner, IDs, profiles and authorizations remain unchanged.
All 519 verification checks passed. Live checks confirmed the scores for
two through five measurements, including 107 PLA filaments with both
Tensile and Izod, and verified that reversing the pair preserves the list.

## Windows Release and website — Filament Selector · 2026-12-28

The owner approved the preview. The local Windows Release and the
[live Filament Selector](https://3dpiceland.is/#filament-selector) use
the tested implementation. The Windows downloads and update feed remain
unchanged.

Choose **Filament Selector** beside **Filament Database**. Manufacturer
starts at **All manufacturers** and Base material at **All materials**.
The filters work independently from Filament Database. Results appear
when you choose a first measurement. Up to four further choices break
ties in order, using the displayed precision. Only the first measurement
is required for a filament to appear. A missing later measurement sorts
last among tied filaments. Measured zero is a valid result. Reset all
restores both defaults and clears the ranking.

The existing Full Data Verification scenario checks the new page,
navigation, default selection and reused templates. The Node test
`Tools/Test-FilamentSelectorWebsite.cjs` exercises the ranking logic,
display precision, missing results, filters and test setup boundaries.
The browser controls read exported data. They add no WPF input surface,
automation ID, tester permission or persistence.

## Windows Release and website — Overall rating and historical impact · 2026-12-28

The owner approved the preview. The local Release and live website now
show 261 ratings for 277 active materials. Of these ratings, 174 have full
coverage and 87 have partial coverage. The Windows download packages and
update feed remain unchanged.

The application, newly generated reports and website exports share
`engineering-score-v3-available-weight`. Tensile, Stiffness, Layer adhesion,
Consistency, Flexural modulus and Torsion contribute 14% each. Izod and
Charpy contribute 7% each and Shrinkage contributes 2%. Each available
score contributes independently. Overall divides the weighted sum by the
measured weight shown on the website, in the application and in new reports.
A measured zero retains its weight. No available scores means no rating. Live analysis now
uses the same unrounded measurements as reports and website exports.
Report fingerprints include the policy version. Historical files remain intact.
Public material reports calculate ranks, group averages, peers and alternatives
from the same selection of materials enabled for public reports. This prevents
an excluded peer appearing with an incomplete score. The main website retains
all active materials.

The two interactive performance radars use ten axes. Legacy Impact —
historical comparison now follows the color comparison at the bottom
of Filament Database. Izod and Charpy retain their original position.
Legacy Impact remains excluded from Overall and Consistency. The legend,
ranking tooltips and group comparisons use the shared rating.

Full Data Verification now tests the weights, incomplete and zero scores,
duplicate labels, public ranking eligibility and exact agreement between
Analytics and report inputs.
The website tests also cover historical data, radar axes, score eligibility
and older templates. The existing smoke scenario already runs Verification.
The two read-only Measured weight columns reuse the existing ranking grids.
No new input, AutomationId or tester permission is required. See
[the acceptance record](OVERALL_RATING_ACCEPTANCE.md).

## Windows Release and website — Flexural Behavior Explorer · 2026-12-28

The Filaments dropdown follows the main filters and compares up to five
filaments. Each graph point averages paired readings at one stage for one
filament. Select a point for its values and sample count. Expand the tables
for all averages or the individual measurements. Opening a bar's details
keeps the comparison intact.

The existing website export, JavaScript and Full Data Verification tests
cover the changed calculations, filters, selection and reused templates.
The Windows tester retains its existing permissions and scenarios because
the interaction is in generated HTML. The owner approved the preview. All
54 installed Release files matched the reviewed build. The [live explorer](https://3dpiceland.is/#flexuralBehaviorExplorer)
passed browser checks and all 1,864 paired means were verified. Full Data
Verification passed 518/518. The separate Windows smoke run timed out
opening Verification Center. Desktop measurement rules, the database schema
and Windows distribution packages are unchanged.
[Acceptance and delivery](FLEXURAL_WEBSITE_ACCEPTANCE.md).

## Normal Windows Release — Materials test status filters · 2026-12-21

Open **Materials → Filters → Test status** to select one or more measurements.
Choose **Tensile – Not tested** and **Flexural – Not tested** to see materials
missing either or both. Counts reflect the other filters. Clear resets only
Test status. Selections persist locally. Overall Tested and Not tested remain
available alongside all ten measurement pairs.

The shared selector replaces the single-choice list. Help, control discovery,
the smoke test and mandatory Full Data Verification now cover the new filter.
Measurement entry, completion rules, database schema and publishing are unchanged.
Debug, Release, Help, 518/518 checks, the menu and restart tests and guarded CRUD
passed. The owner accepted the filters and approved local Release on 2026-12-21.
All 54 files match the tested build. See [release evidence](MATERIALS_TEST_STATUS_ACCEPTANCE.md).

## Normal Windows Release — Live scrolling across workspace tabs · 2026-12-18

WORKSPACE-SCROLL-PREVIEW extends the Materials behavior to the shared measurement,
Flexible, Base Materials and Settings tables. The remaining 13 standard grids
using the virtualized style also follow a drag. The shared renderer clears cached
drawings when unloaded. A retained invalid editor stays over its own cell until
corrected or cancelled. A pending filter can finish after editing. Heat Deflection
retains row identity on refresh and rejects invalid dates before changing a row.
The existing runner requires a second mandatory scrolling result and retries a
transient Verification Center read timeout within its current deadline. Help and its
coverage records follow the new scope. Both guarded CRUD and Heat passed
517/517 checks with exact business-state recovery. Large maximized tables can
still take longer to redraw. Owner accepted and promoted locally on 2026-12-18. See the
[performance comparison and owner checklist](WORKSPACE_SCROLL_ACCEPTANCE.md).

## First preview — Materials live scrolling · 2026-12-18

The separate MATERIALS-SCROLL-PREVIEW follows the scrollbar during a drag in Materials.
The view reuses text drawings within a bounded cache. Automatic validation and the
post-edit filter refresh preserve the viewport for unchanged rows. The shared change
scan uses row indices directly and keeps explicit catalog confirmations. The scroll
timer starts before closing an active editor. Existing selection, save timing and
column preferences remain in effect.

The Help topic and coverage records explain the new behavior. The existing tester
requires a mandatory Verification result for scrolling and editor ownership. No new
scenario, profile authorization, AutomationId, schema or seed is needed. Owner
runtime and Help acceptance remain pending. See `Docs/MATERIALS_SCROLL_ACCEPTANCE.md`.
The disposable Torsion CRUD fixture now exercises valid Flat readings through
10 N·m and confirms rejection above the existing limit without a data change.
The corrected candidate passed 516/516 Full Data Verification checks and all
54 guarded CRUD steps with exact business-state recovery.

## Normal Windows Release — Measurement entry limits · 2026-12-21

Tensile samples accept up to 1000 N, Torsion samples up to 10 N·m and Flexural Max D and Break D up to 20 mm, including each endpoint. Existing Flexural force and specimen consistency rules still apply. No stored readings are rewritten.

The existing Full Data Verification input checks cover the boundaries. The same grids, Help destinations and automation identifiers remain in use. No additional runner privileges or scenarios are needed. The owner requested the complete local Release on GitHub, including these limits. Separate manual testing of each boundary was not reported.

## v71.0.35 — Accepted torsion nominal shear stress (2026-12-08)
Delivery complete2026-12-08: owner-accepted exact54-file v71.0.35 is in normal Release; native full current Production/report package published with verified backup,1script/0style CSP hashes and root-last activation.5093files evaluated,3394changed,1699skipped; independent HTTPS/root-CSP/PDF and live browser checks PASS. Current site275active,220Izod,220Charpy,9torsion,6mm nominal diameter. Full evidence: Docs/V71_TORSION_SHEAR_ACCEPTANCE.md. Earlier owner runtime pending wording in the candidate record is superseded by this explicit acceptance/delivery; parent major Help and installer/update publication remain separate.

Adds mean and sample SD nominal shear stress in MPa for separate Flat/Upright torsion results. Settings Manager > General Settings > Torsion > Specimen diameter (mm) defaults6; explicit Save Settings recalculates all current derived results, not historical geometry. Raw N·m, CV/count/confidence and fixed2N·m radar are unchanged. App measurement/detail summaries and website torque/MPa charts/click evidence display geometry; existing public raw-detail privacy is preserved. Reused templates refresh the owned torsion script and methodology article. Methodology, generated Technical Whitepaper and Help explain16×1000×T/(π×d³),1.5N·m/6mm=35.368MPa and nominal elastic-model limits. Source fingerprint includes geometry.

Debug/Release zero-warning builds, numeric/settings/privacy/current-template contracts, guarded CRUD and Full Verification508/508 PASS with exact business-state recovery. Final smoke and retained evidence are owned by Docs/V71_TORSION_SHEAR_ACCEPTANCE.md. Owner Settings/input/visual/Help acceptance remains pending. Existing FAST handlers and existing guarded CRUD/Verification scopes reused; no new editable surface, schema, canonical seed, remote-authorized scenario or relaxed safety policy. Normal Release71.0.34 observed unchanged; no owner database access/copy/mutation, Production/Test upload or installer/update publication. Unrelated Flexural changes preserved; no broad commit/push.
## v71.0.31 — Native Flexural website publication and normal Release (2026-12-07)

Normal Windows Release now contains the owner-accepted preview30 presentation, specimen guide lines, simplified labels, always-on5000MPa modulus radar, and Engineering Comparison below Overall combined strength.

Generate Preview includes latest saved nondevelopment Flexural summaries and numeric specimen points. Existing Production/public Test generation confirmation approves exactly that immutable output snapshot; changes during asynchronous report preparation stop generation and require a fresh review. No persisted publication flags or other tests' public-detail settings change. Draft outputs cannot enter public publish plans. FTPS confirmation, backup, exact-byte and CSP protections remain intact.

Debug/Release zero warnings/errors; pure snapshot/privacy/drift and public artifact checks PASS. Native Preview/public in-memory bridge and final Smoke20261207082800-021379fb PASS with508/508 Full Verification and exact business-state recovery.54files promoted byte-for-byte to App/FilamentDbApp/bin/Release/net9.0-windows, predecessor backed up. No owner database mutation, live/Test upload or installer/update distribution performed. Live publishing itself is for the owner to invoke; no live FTPS success claim is made here. Evidence .private/flexural-publication/evidence/promotion.json and accepted-smoke. Parentv71 remains open. Unrelated workspace work preserved; no broad commit/push bundled it.

## v71.0.28 — Flexural website local-preview candidate (2026-12-07)

Owner authorized the five planned Flexural website stages after accepting the desktop
v71.0.27 delivery. The candidate adds five primary charts, one extended metric selector,
one shared discrete-point Behavior Explorer, existing comparison/optional radar/price
integration and matching methodology. Public approvals and raw-detail opt-in remain;
explicitly labelled local-review data is rejected by Production generation and never
mutates saved publication flags. No live-site/FTPS publication is authorized by this work.

Normal accepted app remains v71.0.27. Website preview visual acceptance is pending.
Pure browser and C# verification cover metric-specific populations, NULL/zero, sample SD,
selection/configuration limits, escaping, points and public/local-review boundaries.
Existing Help destination website.preview documents the new navigation and limits;
no WPF input surface is added. See Docs/FLEXURAL_WEBSITE_ACCEPTANCE.md. Final evidence
and software gates are recorded separately by the implementation owner.

## v71.0.27 — Flexural Measurements normal Release delivery (2026-12-07)

The owner accepted v71.0.26 header tooltips and requested normal Release delivery.
The accepted simple table keeps five specimen groups and material calculations on
one row; click/Tab input and header-only hover are runtime accepted. Retired auxiliary
UI/source cleanup is complete; shared positions remain in Settings Manager.

v71.0.27 changes only release identity to FLEXURAL-TABLE / Flexural Measurements,
removing the preview label. Schema54, measurements, calculations and accepted input
behavior remain unchanged. Final Debug/Release, guarded CRUD/exact business-state
recovery and Full Verification apply before promotion to the continuing normal
App/FilamentDbApp/bin/Release/net9.0-windows directory. Delivery is complete: final candidate gates passed and 54 application files match
the normal Release directory exactly. Evidence: .private/flexural-release/evidence/promotion.json.

Help assessment: existing header-only help, labels, save timing and table navigation
remain accurate; no new control, destination or user decision is introduced. Automated
acceptance keeps native click/Tab, popup lifecycle and independent numerical checks.
Owner acceptance of26 resolves the pending tooltip visual review. Live website remains
v71.0.9; no website, FTPS, installer or updater publication and no parent v71 closure.
See Docs/FLEXURAL_RETIREMENT_ACCEPTANCE.md for acceptance and delivery evidence.
## v71.0.25 — Accepted Flexural retirement and header tooltips (2026-12-07)

Owner accepted24 mouse click/Tab and explicitly requested old auxiliary source cleanup.
Roadmap2r now completes unblocked2o.4 with caller/ownership audit; supported history,
calculations and recovery remain. Tooltips are header-only, never body cells. Same bare
85-column/45editable five-sample table/Settings/data/math/schema54. Source retirement
complete: caller/static audit PASS, seven files deleted, obsolete handlers/adapters/
preference APIs/body-tooltip code gone; real legacy SQLite/XLSX/calculation/Settings/
public-export callers retained. Debug/Release0warnings/errors, harness/shared input/
Help/docs PASS, actual header2columns/3bodyrows PASS, physical click/Tab/scroll PASS,
Full Verification504/504 and final guarded CRUD/exact business-state recovery PASS
(profile20261207062911-4d0666ad). Header definitions are general only; per-row CV/counts/
survival stay inline. Tooltip visual review remains; parent major stays open. Prior review rejection is historical;
owner runtime prerequisite is now satisfied, no redundant permission needed. Canonical
71.0.9/normal Release unchanged; no publication implied. Checklist:
Docs/FLEXURAL_RETIREMENT_ACCEPTANCE.md.

## v71.0.24 — Combined click and Tab input correction preview (2026-12-07)

Roadmap2q addresses the reported23 regression: keyboard Tab works but mouse click
leaves blue selection without immediate typing. Minimal shared correction must preserve
physical one-click typing and Tab/Shift+Tab/arrows together in the same session, against
accepted Tensile. Existing85-column/45editable bare table, data/calculations/schema54
unchanged; no extra UI. Software/owner gates pending, no PASS or latency claim yet.
Current Help already promises one-click/immediate keyboard entry; text unchanged and
registry ownership24.2o.4 source cleanup remains blocked pending runtime acceptance;
no deletion request/retry. Canonical71.0.9/normal Release unchanged. Checklist:
Docs/FLEXURAL_CLICK_TAB_ACCEPTANCE.md. No publication performed.

Final software acceptance PASS: Debug/Release0warnings/0errors; combined mouse-activation/Tab/typing harness PASS; actual guarded CRUD20261207060234-9b6b45cd PASS with3native mouse-down/up pairs, click typing, Tab typing, click while Tab editor open, horizontal-scroll re-entry, SQLite/exact raw recovery; Full Verification504/504 and identical baseline/final business-state hashes. Owner physical acceptance remains pending; no canonical promotion or source retirement inferred.

## v71.0.23 — Flexural immediate Tab input correction preview (2026-12-07)

Roadmap2p traces shared accepted Tensile post-commit/editor behavior to correct the
reported Flexural next-cell typing delay. Table-only UI, data/schema54 and calculations
stay unchanged. Debug/Release0warnings/errors, harness and Full Verification504/504 PASS.
Standalone routed Tab/Right/Left/rejection/five compositions under24 queued Render callbacks
before Idle PASS; actual SQLite Tab S1F2→RefF focused before dispatcher and27+3 typing
retained273, exact JSON restore PASS. Full CRUD restart/final recovery confirmation/hash
pending. Implicit TextBox-style duplicate SelectAll fixed by exempting canonical FAST
ownership tags in MainWindow GotKeyboardFocus, including Tensile; other fields/Tensile
defaults unchanged. Failed first actual profile431c6b66 retained, assertion not relaxed.
No arbitrary latency guarantee; owner keyboard/readability acceptance pending. Existing2o.4
source cleanup remains open after runtime acceptance; automatic-review deletion block
is not bypassed. Canonical71.0.9/normal Release unchanged. Current checklist:
Docs/FLEXURAL_TAB_INPUT_ACCEPTANCE.md. No publication performed.

Final guarded CRUD20261207054134-ed50e136 PASS: immediate editor ownership after real SQLite commit,27+3 retained as273, exact raw recovery and identical baseline/final business-state hash. Debug/Release0warnings/0errors, calculations/STA-routed-input/Help/docs PASS, Full Verification504/504. Preview ZIP retained under .private/flexural-tab-input; owner physical keyboard acceptance remains pending.

## v71.0.22 — Table-only Flexural preview (2026-12-07)

Roadmap2o removes all page toolbar/options/buttons/Details/Results/inner tabs/navigation/
visibility controls and large explanatory text. The existing one material row/five
samples table keeps same-row results and commit persistence. Error-only save status
is hidden when empty/successful. Settings Manager, data/calculations/current selection
remain unchanged; schema54/canonical71.0.9/normal Release unchanged. Supported page IDs
are grid/error status only; tester/Help retire subpage discovery. Debug/Release PASS
(zero warnings/errors), harness/Help/docs PASS, Full Verification504/504; actual bare
visual-tree assertion and retired-ID absence PASS. Final exact guarded CRUD recovery
confirmation/package assembly underway; owner keyboard/visual/Help acceptance pending.
Source cleanup remains open under2o.4 after replacement runtime acceptance: automatic
approval review rejected handler/file deletion under accepted-path rules; no deletion
applied or workaround attempted. UI removal does not claim full source retirement. Checklist:
Docs/FLEXURAL_TABLE_ONLY_ACCEPTANCE.md. No publication performed.

Final exact candidate evidence: guarded CRUD profile20261207051810-1229aaba PASS with identical baseline/final business-state hash; earlier preference-fixture failure retained privately and corrected by using the window-owned preferences service. Owner runtime acceptance and blocked source retirement remain open.

## v71.0.21 — Direct five-measurement workflow preview (2026-12-07)

Roadmap2n removes owner New Test Series, Use Extended Entry, Use Shared End Position,
Use Extended Analysis and history selector UI. Existing one material row/five samples
remains; Measurement Details replaces Series / Specimen Details, inner Measurements
replaces Series. Entry/Results retain unchanged latest non-development fallback and
active-after-save selection; no selector/data/schema/calculation migration or resurrection.
Old records remain preserved for supported compatibility/recovery. Settings remain
prospective defaults. Schema54; canonical71.0.9/normal Release unchanged. Software gates PASS: Debug/Release zero errors/warnings, harness/Help, CRUD/restart/exact recovery, Full Verification504/504. Owner runtime acceptance pending; bounded retirement cleanup follows replacement runtime
acceptance. Checklist: Docs/FLEXURAL_FIVE_SAMPLES_ACCEPTANCE.md. No publication performed.

## v71.0.20 — Flexural post-peak completion preview (2026-12-07)

Roadmap2m.1–2m.3: new immutable method snapshots carry provisional20mm extended target,
EndpointToleranceMm0.10 and ExtendedAnalysisVersion1; old snapshots remain unchanged.
General Final is the last loading point StopD/F and can precede later fracture. New
default force/retention-at-limit/survival summaries and advanced post-peak analysis use
shared calculations, explicit evaluated/indeterminate populations and no fabricated zero.
Optional Details termination reason records support/equipment/fixture/operator stops.
Approved opt-in non-development raw exports retain roles/geometry/quality, no PII or
JavaScript calculation engine. Schema54; no mandatory new raw entry fields. Confirmed
Strength policy19 remains. Separate five-stage website integration planned/deferred;
no website UI now. Debug/Release PASS (zero warnings/errors); math/export/persistence/
methodology harness and Help PASS; guarded CRUD PASS with exact business-state recovery;
Full Verification504/504 PASS. Automated acceptance covers actual Details ComboBox+Save,
Peak toggle, nominal force acceptance/clear, independent CV and migration/recovery.
ZIP delivered and byte-verified; owner keyboard/visual/physical interpretation/Help readability
acceptance pending. Canonical71.0.9/normal Release unchanged.
Current checklist: Docs/FLEXURAL_POST_PEAK_ACCEPTANCE.md. No publication performed.

## v71.0.19 — Owner-approved confirmed-maximum Strength preview (2026-12-07)

Roadmap2l supersedes the71.0.18 current1.1 original3.5%-scope restriction. Strength
requires a valid genuine confirmed maximum, consistent Max F and accepted Max D,
regardless of3.5%. Unchecked Peak leaves Strength unavailable and observed maximum
numeric. Stress@3.5 stays independent; Extended Peak is the informational >3.5% subset.
Different valid specimen populations may yield different means. Legacy1.0 diagnostics
remain unchanged. Schema53/no raw schema change; nine inputs/45editable/default82.
Modified nominal method, not ISO178 certification or unlimited20mm standard. Software/
owner acceptance pending; canonical71.0.9/normal Release unchanged. Current checklist:
Docs/FLEXURAL_CONFIRMED_MAXIMUM_ACCEPTANCE.md. No website publication performed.

## v71.0.18 — Shared terminal position and strength explanation preview (2026-12-07)

Roadmap2k/schema53 preserves former Settings End D as Reference D and adds independent
terminal End D20mm for new immutable method snapshots. Nine inputs/sample (45editable),
82default/all193 columns; actual terminal override stays in specimen Details. A valid
terminal force commit accepts the available nominal position; untouched defaults create
no attempts/completion/results. Existing actual18/19mm and historical snapshots remain;
shared-position adoption requires explicit copy/action, never startup mutation.
Original3.5% strength qualification is unchanged; blank Strength explains a valid
extended peak separately from observed maximum stress. No hardware motion/autostop or
inferred safety limit. Software/owner acceptance pending; canonical71.0.9 unchanged.
Checklist: Docs/FLEXURAL_SHARED_TERMINAL_ACCEPTANCE.md.

## v71.0.17 — Independent terminal measurement preview (2026-12-07)

Roadmap2j adds actual terminal End D mm/End F N (StopD/StopF), independent of legacy
EndD/EndF and prospective reference defaults. Valid terminal pair gives Completed;
fracture remains higher priority. Terminal deflection/stress/strain use central nominal
engineering calculations. No20mm autofill, motion control or inferred equipment limit.
Maximum measured stress uses the highest valid recorded force including terminal/fracture;
inconsistent declared Max F stays unchanged with warning and cannot establish peak/strength
or maximum displacement/strain classification until corrected. Peak stays explicit; strength
scope and independent modulus/CV remain unchanged. Schema52; default87/50editable with
ten inputs/sample and eighteen summary metrics. Software/owner acceptance pending.
Canonical71.0.9 unchanged. Checklist: Docs/FLEXURAL_TERMINAL_MEASUREMENT_ACCEPTANCE.md.

## v71.0.16 — Automatic Flexural status preview (2026-12-07)

Current1.1 entry has eight inputs per specimen and five far-right read-only statuses;
manual Outcome is removed. Fracture fields accept entry first. Valid accepted F1/F2
pairs calculate modulus immediately; two valid pairs enable SD/CV without reference
completion. Status derives from valid fracture evidence, three forces, partial or no
readings, and persists only on measurement commit. Peak remains explicit and never
gates independent E/CV/maximum stress. Historical1.0, exclusions, stop observations and
the source-preserving extended-copy route remain supported. Schema51 owns persistence.
Default74 columns/40 editable, all170/no-summary59; fifteen summary metrics unchanged.
Build/test/Full Verification evidence pending; owner runtime acceptance pending.
Canonical Release71.0.9, normal Release directory, owner data and publication unchanged.
Current checklist: Docs/FLEXURAL_AUTOMATIC_STATUS_ACCEPTANCE.md (roadmap2i).

## v71.0.15 — Qualified Flexural Strength summary preview (2026-12-07)

Final15-column delivery retains all input/layout/entry-copy behavior from71.0.14.
CentralOriginalScopeStrength supplies the strict conventionalStrength field; historical
v1.0strengthcalculations stayunchanged andappear separately withunqualifiedscope label.
Extendedpeaks are notconventionalStrength. Existingrawschema/methods/equations unchanged;
publicflexuralStrength projection uses thesamequalifiedmetric withoutnewallowlistfields.
Regressioncoverslegacyunknown/beyondscope versus reviewedwithin/beyond1.1peaks.
Owneracceptancepending; canonicalRelease71.0.9unchanged. See currentFlexuralsummarydoc.

## v71.0.14 — Flexural fifteen-result summary and extended entry preview (2026-12-07)

Exact15read-only default summary columns/order, existing centralized calculations and
original/extended/maximum distinctions. Same9specimeninputs with readable nominal-force
headers; human-readable validcounts and singletonCVreason replace cryptic inline n.
Explicit1.0→neweditable1.1copy preserves original/raw/outcomes, unambiguousEnd mappings,
unperformednominal reference defaults and publication boundary; grayfields explainwhy.
Guarded liveComboBox CV-refresh test withoutmanualrebind, tooltip ownership checks,
copy/provenance tests and Help updated. Default74columns45editable; all170/off59.
Canonical accepted Release71.0.9 unchanged; owner runtime/readability pending.
See Docs/FLEXURAL_SUMMARY_ENTRY_ACCEPTANCE.md.

## v71.0.13 — Materials Torsion/Flexural coverage preview (2026-12-07)

Read-only In Torsion/In Flexural, matching filters/detail/export fields and active Fully
tested count. Fully tested now requires all eight mechanical/thermal methods; measured
zero counts, absent/development-only data do not. Shared typed summaries/report counts
use8 while Overall weights/public-data permissions remain unchanged. Layoutv4 preserves
widths while inserting the two columns (Materials58columns). Guarded CRUD/restart/cleanup,
central verification and Help updated. Includes71.0.12 shared-position behavior.
Canonical accepted Release71.0.9 unchanged; owner runtime acceptance remains pending.
See Docs/MATERIALS_TORSION_FLEXURAL_COVERAGE_ACCEPTANCE.md.

## v71.0.12 — Shared Flexural positions and result explanations preview (2026-12-07)

D1/D2/End-reference D moved from repeated specimen columns to shared Settings Manager
rows; explicit saved defaults initialize new immutable series only. Max/Break D remain
actual specimen readings. Compact entry66columns45editable; redundant Force-first retired.
Custom End D never redefines the3.5% criterion; schema50 protects the new snapshot field.
Explains NotTested readings, independent n and singleton SD/CV; exact screenshot diagnosed
without changing its old disposable data. Existing guarded CRUD and Help updated.
Canonical accepted Release remains71.0.9; owner settings/input/results acceptance pending.
See Docs/FLEXURAL_SHARED_POSITIONS_ACCEPTANCE.md for exact paths, tests and limitations.

## v71.0.11 — Flexural UI/workflow preview (2026-12-07)

Dedicated local input/results candidate; canonical accepted Release remains v71.0.9.
Five twelve-field groups, automatic per-reading nominal acceptance with preserved
manual/legacy provenance, three frozen identifiers, independent persisted visibility,
compact summary, force-first/sample navigation and separate read-only Results.
Rounded displays preserve raw precision; method IDs/equations/public export unchanged.
Schema49 protects position metadata. Existing guarded CRUD/Verification and Help updated.
Owner keyboard/visual/Help acceptance and normal Release promotion remain pending.
See Docs/FLEXURAL_UI_WORKFLOW_ACCEPTANCE.md for gates, known limits and exact test path.


Final delivery evidence (2026-12-07): normal Release v71.0.27,54 files match the final
candidate (.private/flexural-release/evidence/promotion.json). Guarded CRUD profile
20261207070429-5ea56427 PASS/error null with exact business-state hash recovery;
Full Verification504/504 and native click/Tab PASS. Owner26 accepted unchanged
behavior. Final standalone hover probe stopped at its foreground guard before input;
no final27 hover PASS is claimed. Existing owner26 acceptance and native26 visible
popup7/7 evidence apply to the unchanged shared renderer. No website/FTPS/update
publication or broad commit/push was performed; unrelated workspace changes remain.

## v71.0.9 - Accepted Release and live website delivery

Owner Test of v71.0.7 failed because the existing isolated Test page was already blocked
by parent CSP and had no scoped policy. Exact remote state was read without mutation and
replayed offline. Only that legacy Test may be replaced using new local hashes; blocked
old code is never authorized. Production/managed predecessor checks remain strict and
failure restores original state. Flexible bar SVG titles removed to prevent the delayed
native popup over the custom tooltip; accessibility/click/keyboard details preserved.
Twelve CSP transaction groups, actual-state replay and Flexible tooltip regression PASS.
See Docs/V71_TEST_PUBLISH_TOOLTIP_FIX_ACCEPTANCE.md for final gates and owner handoff.
Owner accepted Test publication and authorized delivery on 2026-12-06. Normal Release is now exact accepted v71.0.9; root website published through native managed CSP with verified backup and HTTPS. Full Verification489/489 PASS. See acceptance document for exact delivery evidence; installer/update feeds remain separate.

## v71.0.7 - Automatic managed website CSP publication candidate

Supported native PublishPlan automatically updates exact inline script/style hashes.
Production backs up/guards root policy; Test derives an app-owned isolated Preview policy.
Security activates before content; public HTTPS body/policy verification precedes success.
Owned page/policy recovery preserves concurrent administrator changes and reports incomplete
recovery. Arbitrary server config uploads are rejected. Result logs and Help explain the
new contract. No editable field/schema/seed or new remote-authorized tester scenario.
See Docs/V71_AUTOMATIC_CSP_PUBLICATION_ACCEPTANCE.md for validation and owner handoff.
Normal Release/live remain v71.0.5 pending runtime acceptance and v71.0.8 delivery/cleanup.

## v71.0.5 - Measurement coverage and footer correction

Accepted and delivered under roadmap increment v71.0.6 on 2026-12-05. Exact 54 accepted
app files promoted to normal Release with verified backup; no rebuild. Live main DATA
and Flexible now reflect 275 active materials,212 Izod,208 Charpy and 14 Flexible materials,
including distinct MAT0281 TPU Air and current Shore evidence. Source fingerprint,
FTPS/HTTPS parity, predecessor backups and delivered CSP coverage PASS; actual browser
counts, names and click details verified without errors. Only 2 exact script hashes added.
Debug/Release and disposable Full Verification 489/489 PASS; exact business-state recovery.
Existing footer/Flexible coverage gates and Help updated; no new input surface/schema/seed.
Linked report files, installers, update feeds and raw SQLite were not uploaded in this
bounded root-data publication. Evidence: Docs/V71_DATA_COVERAGE_ACCEPTANCE.md and
.private/v71-current-publish/evidence. Owner accepted the current native preview after
reload. Previous candidate-stage investigation follows below as history.
## v71.0.4 - Measured materials only in website bar charts

Owner accepted the prepared page and authorized normal Release and live publication on
2026-12-05. Every measurement bar chart omits materials with no numeric result for that
test. Filtering happens before grouping; measured zero and a single measured orientation
remain visible. Complete public DATA is preserved. Help and the existing horizontal-chart
Verification gate cover the rule; deterministic grouping/zero/filter/geometry tests PASS.
See Docs/V71_MEASURED_CHART_ROWS_ACCEPTANCE.md for final delivery and verification evidence.
No editable WPF surface, schema, canonical seed or Windows installer/update-feed change.

## v71.0.3 - Fail-closed CSP publication guard

Owner reported missing live charts after the first website publication. Prior data was
restored and verified. Root cause: IIS CSP still trusted the previous main inline script
hash, so the browser blocked all main charts. The repaired policy adds only one exact
script hash and one style hash, preserving every other configuration/security directive.
Actual live desktop/mobile browsers each pass 28 checks: Tensile 486, Legacy Impact 485,
Izod 192, Charpy 191, Stiffness 240, Torsion 2 bars, no CSP/JavaScript errors.
Native FTPS now blocks an incompatible root page before any remote mutation, without
relaxing or editing server policy. Help and deterministic acceptance updated. Debug/Release
and Full Data Verification 489/489 PASS; exact business-state recovery. Normal Release
v71.0.3 promoted with backup and parity for all 54 files. No owner database/seed changes.
Incident, rollback limitations, negative reproducer and repaired evidence:
Docs/V71_CSP_PUBLICATION_INCIDENT.md. Windows installer/update publication unchanged.

## v71.0.2 - Torsion mobile tooltip publication correction

Owner accepted v71.0.1 presentation and explicitly authorized normal Release promotion
and website publication on 2026-12-05. Real-site mobile verification found the full sticky
navigation covering the pinned torsion detail heading; scoped tooltip stacking at2000
corrects that display in new exports and supported re-imported v71.0.1 generated pages.
No inputs, data, calculations, labels, Help destinations or Overall/Consistency changed.
Existing Help remains accurate and was revalidated; no cosmetic-only Help rewrite needed.
Debug/Release and projection/renderer contracts PASS; real-data desktop/mobile visual and
header hit-tests PASS. Prior accepted v71.0.1 keyboard/restart/488-check and CRUD/reports
evidence remains applicable to unchanged runtime contracts.
Exact 54files promoted with backup and size/SHA256 parity. Website HTML and the exact
accepted42-page PDF published to https://3dpiceland.is/ with verified predecessor backups,
staging, drift guards, conditional rollback and independent FTPS/HTTPS parity. Public267-ID
roster and all six previous arrays preserved; one actual torsion material added, with its
existing raw-detail approval. No synthetic data or owner SQLite file was published.
Evidence: .private/v71-torsion-publish/evidence/publication.json and browser evidence;
.private/v71-torsion-publication-fix/promotion-result.json. Installer/update feeds unchanged.

## v71.0.1 - Torsion Analysis and Presentation

Adds orientation-separated N·m website bars with approved raw-slot click details,
selected-MaterialID detail evidence and a ninth Torsion radar axis in app/website.
Versioned fixed 2 N·m = 100 reference; available orientation means, capped scores,
missing versus zero retained. Existing Overall/Consistency/completeness unchanged.
Methodology portal and companion native PDF section5A describe comparative peak torque,
five-plus-five sample statistics and method limits. Help, public source fingerprints,
projection/privacy/browser contracts and guarded disposable CRUD acceptance extended.
Owner accepted the presentation and authorized Release promotion and live publication on 2026-12-05; completed with the bounded v71.0.2 mobile stacking correction.
Owner checklist: Docs/V71_TORSION_ANALYSIS_ACCEPTANCE.md.

## v71.0.0 - Torsion Measurement Foundation (candidate)

One MaterialID row contains five Upright and five Flat peak-torque readings in N·m.
Each orientation has mean, sample SD (n−1), CV %, sample count and the existing Tensile
confidence/count convention. Blank is missing; zero is measured; SD requires two readings
and CV is unavailable at zero mean. Shared Fast editor validates detached candidates and
saves SQLite before updating canonical rows, preserving the editor on failure.
Schema 46 adds raw torsion rows to SQLite and governed Excel recovery, including schema45
compatibility. Help and existing disposable CRUD/Verification contracts are extended.
No score, public report, website or FTPS changes; report fingerprints remain unchanged
because torsion has no supported report consumer in this increment. No seed refresh is
needed: the existing accepted seed remains migration coverage and disposable startup upgrades it.
Owner keyboard, save/restart and Help acceptance remains required; canonical v70.0.5 is unchanged.
Evidence and exact owner steps: Docs/V71_TORSION_ACCEPTANCE.md.

## v70.0.5 - Izod and Charpy Website Details

Saved same-method measurement evidence now appears in each Izod/Charpy website bar tooltip, replacing the static bottom list. Existing Legacy Impact hover/click/keyboard interaction is reused; group membership and filters retain material identity. Help, deterministic verification and browser acceptance updated. Builds/static/browser checks and direct disposable Full Data Verification 483/483 pass; exact business state preserved. Reports runner navigation failures retained separately; owner accepted the reviewed presentation and requested normal Release promotion on 2026-11-05. All 54 exact candidate files verified in normal Release; prior-file backup retained. See Docs/V70_WEBSITE_DETAILS_ACCEPTANCE.md for retained evidence and exact checklist. No Production/FTPS publication or normal Release promotion.

## Accepted 2026-10-11 - Measurement footer counts

Tensile/Impact/Stiffness count material rows with numeric raw readings instead of all placeholder rows.
Blanks excluded; zero/either orientation included. Other units unchanged. Help and Verification regression updated.
Owner confirms correct counts. Debug/Release, Help/docs and disposable smoke PASS; Full Verification 483/483 PASS.
Database byte and business-state hashes unchanged. Evidence: Docs/MEASUREMENT_FOOTER_COUNTS_ACCEPTANCE.md.
Initial sandbox screenshot failure retained; interactive desktop rerun passed.

## Accepted 2026-10-11 - Materials autosave status and periodic retry

Measurement saves can leave derived Materials coverage pending. Added a five-minute retry for dirty committed
Materials without committing editors, rebuilding filters or rebinding grids. Existing 450 ms editing saves remain.
Materials save errors now survive statistics refresh and unrelated save messages; missing fields show affected IDs.
Start here Help explains pending data, active cells, retry timing, Last saved and normal close warnings.
Existing disposable CRUD scenario checks callback persistence, validation blocking, sticky errors and recovery;
no new authorization or owner-database access. Solution Debug/Release PASS; disposable CRUD and Full Verification 483/483 PASS.
Final profile 20261011180607-c8ed4367 restores exact baseline business state; evidence in Reports/MATERIAL_AUTOSAVE_EVIDENCE.md.
Exact tested normal Release retained. Owner confirms save/restart, real five-minute retry, focus and Help on 2026-10-11.

## Accepted 2026-10-02 - Measurement footer coverage

Added Izod/Charpy materials with readings, Heat measurement rows and Flexible sessions to the footer.
Existing Materials/Tensile/Impact/Stiffness totals retain their meaning. Counts are independent of filters.
Footer wraps at narrower widths; tooltip and Start here Help explain count units and historical data.
Refresh after module saves without rebinding editors. No schema, calculation or data changes.
Automation assessment: stable read-only count AutomationId; no new scenario for display-only coverage.
Validation 2026-10-02: Debug and Release PASS (zero warnings/errors), Help coverage, release documentation
and git diff --check PASS. Normal Release output updated; artifacts directory is empty.
Read-only owner check: in the main application window, inspect the bottom status bar and resize the window;
expect all eight totals visible and wrapping. Hover over totals for their units. In Help, open Start here
and read Bottom status bar. Do not click Delete, Restore, Recalculate, Production or FTPS for this check.
Owner runtime/visual acceptance 2026-10-02: confirmed the footer works and authorized closing this batch.
Display-only change: no new Full Data Verification run required; no data, schema or calculation contract changed.

## v70.0.4 - Izod and Charpy Methodology
Owner acceptance 2026-09-29: approved the updated methodology and whitepaper and requested continuation.
Exact v70.0.4 tested bytes promoted to App/FilamentDbApp/bin/Release/net9.0-windows without rebuilding.
All 54 files match the accepted manifest; previous Release retained at .private/v70-methodology/pre-promotion-release.
DLL SHA-256 B7B813A25CC8AC29B3D27040F5E486F98FE0DD6D45FDC7DEEF0BCD47581E44CA.
Debug/Release, 482/482 Full Verification, final reports (2,103 artifacts), Help/docs and PDF/portal visual checks PASS.
Final reports profile 20260929130815-41c0b3f6 preserves exact business state; prior failed run remains retained.
Normal website export now regenerates the accepted portal and companion PDF together. Live website, installer/update
packages and FTPS remain unchanged; this local application acceptance is not evidence of external publication.


Dedicated website and native-whitepaper method coverage: direct kJ/m² readings, confirmed specimen geometry,
operator-reported hammer energies, method distinction, valid-sample statistics, NB and fixed 80 kJ/m² scoring.
Historical hollow specimens and legacy energy/angle results are separated from new direct instrument values.
Standards are contextual references; unknown setup/calibration details are not invented or claimed certified.
Whitepaper contents, test matrix and revision history updated; stable v1.0 PDF filename retained for existing links.
A deterministic Full Verification gate covers both sources; existing disposable reports scenario owns export acceptance.
No data/schema/calculation changes or new editor. Help describes export coverage; PDF render and owner visual review required.
Owner accepted v70.0.4; exact build promoted to normal Release. No live website or FTPS publication performed.

## v70.0.3 - Larger Analytics Radar
Owner runtime acceptance 2026-09-29: fixed 80 kJ/m² scores and enlarged radar accepted.
Exact v70.0.3 build promoted to App/FilamentDbApp/bin/Release/net9.0-windows without rebuilding.
All 54 target files match the accepted manifest; prior Release files backed up in .private/v70-large-radar/pre-promotion-release.
DLL SHA-256: 0D5C7B37488BD6124E3D4D31B63191FAD1562CBA2826105500E824D0CFEDA6C8.
Debug/Release and Help/documentation gates PASS. v70.0.2 Full Verification 481/481 and reports PASS remain
calculation evidence; v70.0.3 cosmetic scaling is owner visually accepted, not claimed as a fresh Full Verification run.
No owner-data mutation or external publication. Installer/update packages remain outside this local promotion.


Owner accepted the v70.0.2 score display and requests a radar twice as wide and high.
Analytics now scales the existing 430 x 430 canvas uniformly to 860 x 860, including labels and markers.
The radar column is 900 wide; scrolling keeps the larger content accessible on smaller windows.
Corrected a stale Analytics introduction to the already-approved fixed 80 kJ/m² / five-family scoring contract.
No scoring, data-entry or persistence changes. Existing AutomationIds and underlying canvas coordinates remain intact.
Cosmetic scaling needs owner visual acceptance, not a new automated scenario. Existing v70.0.2 Full Verification
481/481 and reports PASS remain calculation evidence; final Debug/Release and Help/docs gates apply here.
Normal Release is now the owner-accepted v70.0.3.

## v70.0.2 - Fixed Izod and Charpy Score References

Owner confirms 80 kJ/m² (not kJ/mm²) for 100 points in both methods, 2026-09-29.
Policy impact-reference-v2-80-kjm2 scores mean / 80 * 100, clamped 0–100. Raw means above 80 stay unchanged.
Shared projection supplies radar, rankings, Overall and exports. Legacy reference and five-family weighting are unchanged.
Missing measurements remain missing; complete five-family evidence is still required for Overall.
No schema, database recalculation or editor change. Existing disposable reports and Full Verification own acceptance.
Tests cover zero, 3.218 -> 4.0225, 40 -> 50, 80 -> 100, above-reference capping and default projection.
Help explains the owner-approved comparison scale. References can change later under a new policy version.
Debug/Release and Full Verification 481/481 PASS. Reports PASS (2,103 artifacts, exact business-state recovery); owner runtime acceptance pending; v70.0.1 remains the accepted normal Release. Evidence: Reports/V70_FIXED_REFERENCES_EVIDENCE.md.

> Canonical role: chronological implementation and acceptance record.
> `RELEASES.md` is the curated release ledger; this file retains detailed
> implementation history.


## v70.0.1 - Legacy Impact Radar Reference

Owner acceptance 2026-09-28: approved the radar and requested promotion to the accepted application. Exact tested v70.0.1 bytes (54 manifest files) are now in App/FilamentDbApp/bin/Release/net9.0-windows; DLL SHA-256 F34FB9B2C5B56A1959CD877DDDF3914ECCEFB0F10F3AE723F0C227279EEFE80F. Full Verification 481/481 and reports 2,103 artifacts PASS; no rebuild or data mutation. Numeric method references remain deliberately deferred. Application acceptance does not publish installer/update packages; those packages have not received exact-byte acceptance.


Accepted application v70.0.1; prior v69.0.0 and v70.0.0 evidence/history is retained.
Owner requests legacy Impact as a separate visual percentage: average available corrected Flat/Upright means / matching rig maximum × 100.
The matching maximum is AvailableEnergyJ × 1000 / NetAreaMm2, about 56.9735 kJ/m² with accepted settings.
This is rig capacity reference, not a modern material score. Missing orientations are omitted; invalid calibration remains unavailable.
Partial break, bending and hammer drag can raise observed loss; near-ceiling readings are not a clean-break strength ranking.
Overall, Consistency, modern recommendations and score coverage exclude the legacy visual reference.
Owner continues to defer fixed Izod/Charpy score references; raw instrument values remain unchanged and visible.
No schema, owner-data, new editing, ZIP, Production or FTPS change. Existing disposable scenarios own acceptance.
Debug/Release, Help/documentation gates and Full Verification 481/481 PASS. Reports PASS: 2,103 artifacts with exact business-state recovery. Owner runtime acceptance received 2026-09-28. Evidence: Reports/V70_LEGACY_RADAR_EVIDENCE.md.
Acceptance checklist: Docs/V70_LEGACY_RADAR_ACCEPTANCE.md.

## v70.0.0 - Method-aware Engineering Scoring

Candidate only; accepted application is v69.0.0. Owner explicitly defers numeric references until more materials are measured; runtime acceptance remains pending.
Legacy Impact is retained as historical raw/physical evidence but excluded from modern score, Consistency and recommendations.
Overall requires five equal families, with both Izod and Charpy scores sharing one impact family. Thermal remains independent.
Independent versioned fixed references replace cohort maxima; no numeric references are guessed or automatically calibrated.
Raw instrument means remain visible while method scores and Overall await approved references. Missing is never zero.
Analytics shows score coverage and eligible/total group membership; missing radar axes render gaps.
No schema change, owner data write, new editable control, Settings reference field, ZIP or live publication is included.
Existing disposable smoke/report scenarios and Full Verification cover deterministic scoring and downstream contracts.
Debug/Release, final-binary Full Verification 480/480, disposable reports 2,103 artifacts, Help and dependency gates PASS.
Owner runtime acceptance remains pending. Evidence: Reports/V70_METHOD_SCORING_EVIDENCE.md.
Acceptance checklist: Docs/V70_METHOD_SCORING_ACCEPTANCE.md.

## v69.0.0 - Legacy Impact Unit Correction

Owner runtime accepted 2026-09-28: recalculation completed and corrected values confirmed in normal Release.
Correct legacy needle-percent conversion to angular fraction × available J × 1000 / net area mm².
Do not divide the already normalized maximum by area again. Direct Izod/Charpy remain unchanged.
Tools → Legacy Impact Recalculation... previews settings and asks before backup, recalculation and JSON audit.
Raw percentages, notes, measured dates and historical exported artifacts remain intact.
Owner confirms that the stated settings apply to historical samples. Invalid calibration stops numeric results.
Help and disposable acceptance cover calculation parity, raw integrity and the explicit repair boundary.
Debug/Release report zero warnings/errors; initial smoke and Full Verification pass 479/479.
CRUD and local report-export scenarios PASS; final-binary Full Verification PASS 479/479.
Requested candidate ZIP and runnable copy are recorded in Reports/V69_LEGACY_IMPACT_PACKAGE.md.
Evidence: Reports/V69_LEGACY_IMPACT_EVIDENCE.md. The normal Release application was updated and accepted by the owner.
No Production or FTPS publication is included. See Docs/V69_LEGACY_IMPACT_ACCEPTANCE.md.

## v68.0.3 - Izod and Charpy Ranking Integration

Owner runtime accepted 2026-09-21; commit/push authorized. Rankings, category winners and awards expose both methods.
Overall averages seven available components including Izod/Charpy; Consistency includes their actual CV/sample evidence.
Dashboard Insights, local AI context, YouTube stories, alternatives and recommendations use independent method evidence.
Missing values stay unavailable; contextual impact weights are shared across available methods without pooling raw units.
Help and existing disposable acceptance cover the new read-only selectors and calculations. No new external authorization.
No ZIP, schema change, owner fixture mutation or live publication. Existing saved production descriptions remain historical.
Debug/Release, 477/477 Verification with CRUD/restarts, browser runtime, Help, vulnerability and documentation gates PASS.
Acceptance: Docs/V68_RANKING_INTEGRATION_ACCEPTANCE.md. Evidence: Reports/V68_RANKING_INTEGRATION_EVIDENCE.md.

## v68.0.2 - Izod and Charpy Results Integration

Accepted with v68.0.3 on 2026-09-21. Materials gains read-only In Izod and In Charpy.
Owner display correction: flags follow In Flexible, Test Information includes all coverage flags, and Other is hidden.
Saved-layout contract v3 ensures existing v2 layouts receive that placement on startup; widths are retained.
Compare shows only Izod/Charpy means in kJ/m²; detailed statistics remain in Mechanical and measurement tabs.
Tested Status requires six methods: Tensile, Impact, Stiffness, Heat, Izod and Charpy; fewer measured methods are partial.
Material Detail exposes saved summaries across all inner tabs, statistics in Mechanical, and separate comparison/radar axes.
Izod and Charpy normalize against their own comparison cohort; raw kJ/m² and legacy Impact retain their meaning.
Overall retains its existing formula pending an explicit owner decision about weighting the additional methods.
Help and the authorized disposable tester cover status transitions, independent method evidence and refresh.
No new ZIP handoff, owner database fixture mutation, Production promotion or FTPS publication is included.
Debug/Release, 475/475 Full Verification, disposable CRUD and Help/security/docs gates PASS.
Owner display acceptance received 2026-09-21; see Docs/V68_RESULT_INTEGRATION_ACCEPTANCE.md.
Exact tested and final wording-only rebuilt identities: Reports/V68_RESULTS_INTEGRATION_EVIDENCE.md.

## v68.0.1 - Direct Izod and Charpy Entry

Owner runtime accepted 2026-09-21 for layout, speed and normal input; supersedes the unaccepted v68.0.0 run-oriented entry workflow.
Each method now has one automatic row per visible material, ten direct instrument kJ/m² samples, notes and measured date.
Mean, sample SD, actual CV%, Samples and Confidence are read-only; blank/no-break entries are not numeric zeros.
Settings hold the 80 x 4 x 10 mm specimen and 2 mm notch; direct readings require no energy/section calculation.
The shared Fast editor retains canonical source identity after SQLite-first validated commits and follows material filters.
The unaccepted run/metadata UI is removed. Historical energy records, recovery and report interpretation remain supported.
Help and the existing disposable CRUD/smoke contracts change with the workflow; no new destructive authority is introduced.
Debug/Release, 472/472 Verification, disposable CRUD and Help/security/docs gates PASS; owner input acceptance received.
Evidence: Reports/V68_DIRECT_CANDIDATE_EVIDENCE.md; tests: Docs/V68_DIRECT_IMPACT_ACCEPTANCE.md.
Canonical runtime-accepted release is v68.0.1. Prior v67 input deferrals remain independent; no major closure or publication is claimed.
The owner requests local application handoffs rather than new ZIP files from this point forward.

## v68.0.0 - Izod and Charpy Measurement Foundation

Candidate, not runtime accepted. Two direct Fast input tabs store separate MaterialID-linked SQLite runs and specimens.
Schema 45 adds raw energy/hammer, measured geometry, break/validity, print batches and run-condition snapshots with diagrams.
Unknown dimensions remain blank; complete-break statistics, sample SD/CV and condition/batch separation share one calculator.
Separate saved summaries feed Material Detail, reports/PDF and local website exports; legacy Impact and scores retain their meaning.
Help, tester navigation, synthetic input/calculation/persistence/recovery and source-fingerprint contracts extend in this increment.
The existing guarded CRUD scenario also exercises actual new-run/edit/restart paths for its authorized disposable material.
Prior v67 work remains preserved. Candidate evidence and exact owner tests: Docs/V68_IZOD_CHARPY_ACCEPTANCE.md.
Build/Verification evidence is recorded there; owner click/typing/keyboard/restart and visual acceptance remain required.
No canonical release closure, commit/push, Production promotion or live publication.

## v67.0.10 - Fast Flexible Entry

The Flexible tab used WPF DataGrid property-change bindings and synchronous graph/evidence work on each cell completion.
It now shares the Materials/Tensile painted table and overlay editor across sessions, specimens and all four reading types.
Typed text stays local until commit; detached validation protects coupled Recovery heights and source event subscribers.
Calculated values refresh on commit. Graph/evidence saves coalesce after 0.8 s with no editor active; parent switches,
reading actions and close flush pending changes. Rejected input remains available for correction; save failures block navigation.
Natural labels, same-parent selection, read-only skipping and specimen IDs are preserved. Defaults/statistics/schema are unchanged.
Help and Full Verification own the six fast hosts, detached TVL validation, numeric navigation and rejection/retry contracts.
The existing disposable smoke scenario executes these checks; no new owner-data or destructive automation authority.
Hidden DataGrid column/selection bridges have an explicit v67.0.11 retirement after owner accepts this replacement.
Debug/Release and owner runtime evidence are recorded below. No commit/push or publication; prior push approval remains unresolved.



Final v67.0.10 candidate evidence (2026-09-12):
Debug and Release builds: zero warnings/errors. Help coverage 801/801, documentation and git diff audits PASS.
Disposable final smoke 20260912180523-813d1d7c: Full Verification 468/468 PASS, including the new fast-input contract.
Baseline/final database SHA-256: B3447DB0420DB2039C868ECB3F366C8479032EFB7FBB75A933FF002EDBC3B09C.
Baseline/final business hash: 2BA7E47D106B59B77AC10BC97508C96AD49C05095CB9EBA13778DDBD26B77FEF.
Evidence retained in .private/v67-fast-flexible-entry. artifacts is empty; normal Release remains runnable.
Independent review corrected same-parent selection reset, material-name sorting and detached Recovery event subscriptions.
No real owner UI timing is claimed from these deterministic checks. Owner input/switch/restart acceptance remains pending.
No owner data mutation, commit, push or publication in this increment. v67.0.11 retirement waits for runtime acceptance.


v67.0.10 follow-up (2026-09-12): owner reports remaining first-character delay.
Flexible now reuses its text editor and focuses/activates synchronously, including Tab/arrow destinations.
The existing rejection/retry Verification contract also checks reuse of exactly one editor across activations.
Debug/Release zero warnings/errors; Help coverage 801/801 and diff audit PASS. Owner timing acceptance remains pending.
See Docs/V67_FAST_FLEXIBLE_ENTRY_ACCEPTANCE.md for final disposable evidence; earlier candidate bytes are superseded.


v67.0.10 regression correction (2026-09-12): owner could not type after immediate-focus follow-up.
Restored prior deferred focus/editor creation. Flexible ScrollChanged now ignores extent/layout-only notifications.
New regression covers editor retention on layout and commit on real scroll; prior reuse-only acceptance is superseded.
Debug/Release and Help audit pass. Owner single-click typing remains required before closure or bridge retirement.


v67.0.10 timing follow-up: owner confirms first digit is immediate after waiting 2-3 seconds after click.
Flexible now attempts keyboard focus before queued rendering, with no forced layout or editor reuse.
Disposable Verification adds a loaded WPF fixture asserting immediate focus, first-digit text composition and commit.
This synthetic fixture is automation-profile-only; it does not claim owner timing or hardware keyboard acceptance.
Existing Help/input/save ownership is unchanged. Runtime immediate-click typing remains pending.


v67.0.10 owner-requested rollback (2026-09-12): removed the latest synchronous-focus change and loaded-focus-only fixture.
Restored the prior writable deferred-focus editor, preserving selection, save and layout-only scroll protections.
Owner reports the first-character delay in Materials too and explicitly stops further latency work.
Debug/Release zero warnings/errors; Help and diff gates PASS. No further focus optimization or bridge retirement in this batch.
The existing bridge remains a supported column/selection adapter; v67.0.11 is deferred by this owner decision.

## v67.0.9 - Flexible Selection Isolation

Owner reports Shore values appearing to move between sessions. Old parent CurrentCell could override a new selected row during
reentrant binding, while keyboard-only parent cell movement was ignored. Reading edits were also committed after parent changes.
Guard parent transitions, prefer added/selected rows, synchronize current cells and handle keyboard parent navigation.
Commit and validate the outgoing specimen before switching; reject stale/out-of-session specimens for reading actions.
Saved measurement IDs and values are not reassigned. Existing incorrect historical associations are not guessed or rewritten.
Full Verification adds synthetic STA WPF two-session/same-label Shore selection and ID/value isolation checks using real helpers.
The fixture does not claim actual owner edit-validation or restart coverage; existing SQLite contracts remain and owner test follows.
Help and existing AutomationId ownership updated; no new UI field, schema, seed or automated mutation authority.
Owner switch/edit/restart acceptance pending. Previous GitHub push approval block remains unresolved; no push attempted.
Debug/Release, Help 801/801, documentation/diff audit and disposable Full Verification 467/467 PASS.

## v67.0.8 - Shore Template Defaults

Owner reports empty Shore rows with blank time and inherited 10 mm thickness despite new templates already using 10 s/8 mm.
Add Shore Reading now uses the dedicated saved Shore defaults rather than inheriting the selected parent specimen thickness.
Once per database, unused rows with blank hardness/time and blank or legacy 9/10 mm thickness receive 10 s/8 mm.
A verified Manual Backup precedes changes; row updates and AppMeta completion marker commit together. No schema version change.
Measured rows and other custom values are excluded; subsequent deliberate edits are not reset on restart.
Full Verification tests correction scope, preservation and idempotence; existing editor/keyboard/save handlers are unchanged.
Help covers defaults and one-time repair. Owner app was open; builds use isolated ArtifactsPath until Release can be updated.
Owner accepted the corrected Shore defaults on 2026-09-12. No GitHub push; prior push approval remains unresolved.
Normal Debug/Release zero warnings/errors; Help 801/801, documentation and disposable Full Verification 466/466 PASS.

## v67.0.7 - Flexible Session Ordering

Owner reported Session header sorting 1, 10, 2. Session startup and Session header toggling now use numeric label order.
Reuse the accepted specimen comparer, extended for session records, with ascending/descending adapter regression coverage.
Commit active Flexible edits before changing the session view. No saved labels, identities, dates or measurements are rewritten.
Canonical click/keyboard/deferred-save behavior remains; no new editor, AutomationId, schema or tester mutation authority.
Help covers startup/header sorting. Owner accepted final session ordering and completed control cleanup on 2026-09-12.
Debug/Release, Help 801/801, documentation/diff audit and disposable Full Verification 465/465 PASS.

## v67.0.6 - Flexible Control Cleanup

Owner accepted the v67.0.5 session template and successful existing 2/5/3 print-layer correction on 2026-09-12.
Remove the completed correction button/handler and Legacy Experimental Run display column from Flexible Material Testing.
LegacyExperimentalRunId remains owned by saved model/database migration/read/write and historical roundtrip verification.
The shared SQLite graph writer and forced-failure rollback tests remain supported persistence contracts, not retired UI code.
No replacement editor, new input behavior, schema or owner-data mutation. Help and inventory remove the retired destinations.
Retirement gate checks handler/column absence; disposable smoke retains its existing authorization. Owner visual acceptance recorded.
Debug/Release, Help 801/801 and documentation checks PASS; disposable Full Verification 465/465 PASS with exact state recovery.

## v67.0.5 - Flexible Session Templates

Candidate implementation; owner runtime acceptance pending.
New sessions prepare 10 compression specimens with 10/30 s compression and one Recovery row each, plus one separate Shore coupon.
Shore coupon: 50 x 50 mm, default 8 mm thickness, five empty location readings at 10 s. Force/recovered height/hardness stay blank.
Settings own sample count, 230 C, extrusion 1.1, 2 walls/5 top/3 bottom, Shore dwell/thickness; saved defaults remain snapshots.
Eight new settings use existing Settings Manager validation/commit workflow; Flexible shared click/keyboard/save behavior is retained.
Correct existing print layers (2/5/3) confirms all-session scope, creates a verified Manual Backup, then saves transactionally.
Only print layers change on existing specimens; geometry, temperatures, extrusion and raw results remain unchanged.
Full Verification extends template/statistics and actual SQLite graph persistence/rollback tests; no new tester mutation authority.
Help and control inventory cover the template/defaults and correction action. No schema/seed refresh or website publication.
Debug/Release zero warnings/errors; Help 803/803, documentation audit and disposable Full Verification 464/464 PASS.

## v67.0.4 - Flexible List Layout and Ordering

Owner-requested bounded UI correction after accepted v67 closure. Sessions grow up to 625 px (formerly 125 px).
The specimen grid is 292 px with 24 px rows and a 32 px header, leaving room for 10 full rows including scrollbars.
An outer page scroller preserves access to the 360 px reading-tab viewport on shorter windows; grids stay height-bounded.
Specimen labels use natural numeric order initially and when toggling the Specimen header. Long numeric labels cannot overflow.
Sorting reuses the existing cell/row/collection-view commit sequence before applying the view comparer. No record is renamed.
Canonical shared click/keyboard handlers, deferred save and calculated-cell refresh remain. No input field or AutomationId added.
Full Verification adds a pure ascending/descending numeric regression; no pixel-only tester assertions or wider scenario authority.
Help explains list capacities, scrolling and header sort. Owner accepted the corrected UI and requested closure on 2026-09-12.
Owner refinement removes star-row centering above the reading tabs; Auto rows and top alignment keep a 6 px gap.
Debug/Release and 950/1500 px offscreen layout checks pass. Cosmetic-only refinement; prior 463/463 behavior results retained.

## v67.0.3 - Flexible Website Publication and Closure

Documentation-only closure; accepted runnable application remains v67.0.2 and its tested Release bytes are preserved.
Owner published the website and confirmed its live appearance, then requested closure on 2026-09-12.
Independent HTTPS returns 200 for the main site, updated Whitepaper, stable Windows installer and portable ZIP links.
Live HTML includes Flexible Testing and within-specimen Shore statistics; the downloaded PDF confirms the established
50 x 50 x 8 mm, 24-hour, five-position, 10-second Shore method. No Codex FTPS operation or remote-backup claim is made.
All recorded v67 increments are complete. Debug/Release zero warnings/errors; final disposable Verification 462/462 PASS.
Help 802/802, documentation audit and diff checks pass. README and feedback are reconciled; no new milestone is scheduled.
Retained template transforms support existing SQLite website templates and remain actively called; no retired path is unowned.
Application installer/update packages were not rebuilt or promoted in this website release; their separate acceptance still applies.
Evidence: `.private/v67-closure`, `.private/v67-shore`, and `Docs/V67_FLEXIBLE_WEBSITE_ACCEPTANCE.md`.

## v67.0.2 - Flexible Methodology Whitepaper

### Shore method clarification and location statistics

Owner clarified the established procedure: 50 x 50 x 8 mm coupon, 24 hours rest, four locations 10 mm from both corner edges
plus the centre, and a 10-second reading at each of the five positions. Testing additional materials is ongoing.
The corrected whitepaper supersedes the initial planned 30 mm description within this unaccepted increment.
Saved Shore rows now also produce per-specimen valid reading count, mean, sample SD and CV. A/D and dwell/thickness remain separate.
Group statistics still use equally weighted specimen means and independent n; point counts never substitute for specimen counts.
Location summaries appear in Comparable Results, the Mechanical dashboard, website bar popups and private/public reports.
Six public templates share the sanitized projection; public summaries use group-local specimen numbers, without raw IDs or notes.
No schema migration, owner-data rewrite, input handler change, default override, AI payload expansion or Overall change.
Existing smoke gains the pure Shore regression; Help owns the new read-only column and procedure. Coverage is 802/802.
Debug and Release pass with zero warnings/errors. Synthetic arithmetic/public-publisher checks and actual browser popup/report pass.
Owner readability and real-data preview acceptance remain pending; no live website publication.

Chapter 8 now documents timed Recovery from the retained TVL contact zero, including the illustrative 0.14 mm offset calculation.
It records the owner's planned Shore A/D procedure: separate scales, printed 30 x 30 x 8 mm coupons and five locations per specimen.
Within-specimen location means remain separate from independent-specimen n, Sample SD and CV%; no results or dwell time are invented.
The test matrix and Help now cover Recovery and planned Shore. PDF formula backgrounds and following paragraph spacing are corrected.
Debug/Release pass with zero warnings/errors. Canonical PDF has 37 pages; final pages were rendered and visually reviewed.
Existing disposable smoke owns a new methodology-content Verification gate; no new scenario, input field or AutomationId is needed.
Owner accepted v67.0.1 horizontal bars and font correction. Whitepaper readability remains pending; publication belongs to v67.0.3.

## v67.0.1 - Horizontal Website Charts

### Flexible chart text-size correction

Owner found Flexible text too small. Labels, axis ticks and means now use the database chart size of18px.
Canvas measurement uses the same font; wider label space and24px line spacing preserve full-name wrapping.
Actual browser computed styles confirm18px for Flexible text and database x-labels; long names visually pass.
Debug/Release pass with zero warnings/errors. Cosmetic-only: no Help, AutomationId or tester contract changes are warranted.
Prior460/460 behavior verification remains applicable; no calculation/filter/tooltip content changes. Owner preview retry pending.


Owner accepted the v67.0.0 preview after its TPU comparison fix, then requested horizontal bars throughout the main website.
Converts Tensile/Impact paired bars, Stiffness/Thermal single bars, Overall, Consistency, Flexible and Experimental score bars.
Names appear beside bars; values, orientation colors, ranking, grouping, SD whiskers and tooltip facts retain their existing data.
Already-horizontal comparison/value charts and line/scatter/radar charts keep their renderers. No score formula changes.
A versioned transform replaces four vertical renderer bodies in the generated output; the active SQLite template is preserved.
This supported-template adapter owns existing stored templates and fails closed on unsupported function boundaries.
Subagents implemented isolated Flexible and Experimental geometry changes; main integration owns the shared database renderers.
Debug/Release zero warnings/errors, Help 801/801 and disposable smoke/Full Verification 460/460 PASS.
Profile `20260912032400-e8357206`; exact database and business-state recovery retained in its evidence.
Browser checks cover six main charts, paired bars/SD, manufacturer grouping, Flexible statistics and Experimental zero/best/baseline.
Owner visual acceptance remains pending. v67.0.2 publication follows accepted preview; no live website change in this increment.

## v67.0.0 - Flexible Website Explorer

### Owner preview correction — 2026-09-12

Owner Generate Preview failed because the public TPU family comparison artifacts were not generated.
Synthetic reproduction confirmed Path/membership/allowlist/exclusion/artifacts passed but content validation failed.
BuildScoreChart omits charts with no source scores; verification incorrectly required every chart heading anyway.
Validation now requires each chart exactly when its score exists. Null remains absent; measured zero still requires a chart.
The regression covers Flexible-only and partial-score comparisons and rejection of a damaged required chart.
Report rendering, raw measurements, public opt-in and publication guards are unchanged. Help was revalidated: existing public-report
family scope, missing evidence and local Generate Preview behavior already describe the corrected contract; no new control or Help text is needed.
The existing Full Verification smoke gains the regression; no new scenario, seed mutation or broader automation permission.
Initial synthetic reproduction failed before the fix and passed after it. Owner retry remains required for actual preview acceptance.


Candidate implementation — 2026-09-12; owner preview acceptance pending.
Adds Flexible Testing beside Pricing & Value, with synchronized database filters and explicit multi-filament selection.
Each metric/condition/unit has native-unit Mean bars; hover/click and keyboard tooltips show n, Sample SD and CV%.
Compression Force N, Min/Max and private notes are excluded from this website payload. Saved aggregates remain separate;
different n/setup metadata never causes pooling or changes Overall/radar scores. No raw measurements or SQLite data are changed.
Full Verification owns public projection and portal route contracts; existing disposable smoke remains the runner owner.
Browser checks own filtering, chart labels, zero results, CV fidelity and tooltip behavior; Help website.preview owns navigation.
See Docs/V67_FLEXIBLE_WEBSITE_ACCEPTANCE.md for evidence and exact owner steps. Website publication is planned in v67.0.1.

## v66.0.8 - Flexible Integration Acceptance

### Owner acceptance and source release closure — 2026-09-12

Owner accepted the final v66.0.8 research-list integration. Every recorded v66 increment is accepted; earlier candidate notes below
remain chronological evidence. Runtime baseline is v66.0.8, preserving the tested FLEXIBLE-INTEGRATION-CANDIDATE identity/bytes.
Final Debug/Release and 457/457 verification pass; dependency audit reports no vulnerable packages, Help/docs/diff checks pass.
README stable installer/portable routes returned HTTP 200; links describe published artifacts, not a claim that v66 is deployed.
Branch master and origin/master aligned before closure. Commit/push is authorized by standing owner release policy.
No v66 signed distribution package or exact-byte Production runtime acceptance exists; deployment gates have not activated.

Final profile `20260912020243-90444968` passes 457/457 with exact-state recovery. Debug/Release, Help/docs pass.
Normal Release is updated; final research-list owner review remains before closure.

Closure audit found missing Flexible-only readiness in the main planner and measured candidates in legacy research outputs.
Adds separate factual title/thumbnail rows, exact-condition discovery pairs, no-video gaps, calendar slots and a Flexible playlist.
Legacy score engines remain unchanged. Candidate editorial priority is 40 for measured readiness plus 30 without a recorded video;
pair/playlist planning priority is 60. These are content-planning priorities, not material performance scores or Overall.
One representative topic per material prefers matching peers, then stable category/key; the opportunity selector retains all topics.
Calendar reserves the first of every three slots for Flexible when available. Copy paths preserve measured facts and conditions.
Subagent review corrected top-thumbnail ordering and retained facts in Copy Best Thumbnail. Existing saved ideas are not rewritten.
Help, README development focus and consumer inventory reconciled. Unified Compare accepted; earlier manual checks remain pending.
Candidate only; no commit/push, major closure, Production promotion or publication until acceptance requirements are reconciled.

## v66.0.7 - Flexible Comparison and Analytics

Owner correction: Compare now aligns material results by metric/unit/measurement condition, ignoring specimen setup metadata.
Numbered Test setup sections retired. Different n and saved statistics remain per cell; multiple summaries are never pooled.
Shared exact-method ranking/report contracts remain intact; this change owns the selected-material Compare presentation.
Help and deterministic comparison checks updated; owner visual acceptance pending.

Debug/Release and Help/docs pass; disposable profile `20260912012154-8c93dc53` passes 456/456 with exact-state recovery.
Final native-unit chart/Compare render and pure contracts pass; owner review remains pending.

Owner requested the next increment on 2026-09-12. Prior outstanding acceptance is retained, not inferred complete.
Analytics now includes visible Flexible-only materials in separate native-unit charts, before the Overall eligibility filter.
Existing Chart Mode partitions by manufacturer/material type/product line/variant/reinforcement while keeping each material's
mean, n, SD, CV and range. No pooling of specimen counts or statistics; method and condition boundaries remain exact.
Compare keeps its accepted A-D scope and adds dispersion/range to native-unit cells. No universal Flexible winner highlighting.
Selected Mechanical dashboard and Dashboard Insights already own detail/coverage. Existing website chart payloads and normalized
radars remain score-only; safe Flexible public evidence stays in the separately implemented report sections, without publication.
Subagent review identified ambiguous radar coverage and missing unreached context; both are corrected. Zero bars have zero length.
Help and existing disposable Full Verification cover scope/condition/zero/missing/sample contracts. No new input workflow or seed.
Candidate only: owner chart/grouping/Compare review required. v66.0.8 must reconcile outstanding earlier acceptance before closure.
## v66.0.6 - Flexible Research and Intelligence

Owner follow-up: dropdown labels now contain only material and topic, on one line with ellipsis for long names.
Method and condition remain in the selected result; exact-condition identity and saved facts are unchanged.
Help/ledger updated. Cosmetic selector presentation needs visual review, not a new tester contract.

Owner dropdown correction: all three Flexible opportunity selectors now grow to fit wrapped selected text.
Open lists use a 320px scrolling viewport. Local sizing overrides the app's fixed 30px ComboBox style.
Labels, data, selection and save behavior are unchanged; cosmetic-only, no new Help or tester contract required.

Owner accepted v66.0.5 ranking/category/award results and layout. Continuing the recorded integration sequence.
Adds measured Flexible opportunities to YouTube Research, dataset Video Planner and Recommendations, independent of Overall.
Exact method/condition peers, statistics and use-specific guidance share one pure service. Wrapped choices show safe method IDs.
Dedicated Copy Flexible brief is local. Save Flexible idea preserves current facts/peers in the existing global saved-idea queue.
Persist the proposed queue transaction before memory/UI replacement; identical snapshots are deduplicated without rewriting older ones.
Detail clearing now preserves the global saved queue, preventing later saves from dropping ideas hidden by Materials filtering.
Existing idea edits are committed through the canonical grid flow before snapshot insertion; validation failures block the save.
Dashboard Insights adds compact visible coverage. Local AI briefs respect processed 60/250-material scope and announce topic limits.
Existing YouTube reports include the same scoped narrative. OpenAI exact preview includes sanitized Flexible aggregates/hashes;
private method notes remain excluded, request hashes change with results, and explicit consent/store=false/no tools remain enforced.
Saved sessions and ideas are never regenerated by background refresh. No automatic network, owner-data writes or seed migration.
Debug/Release and Help pass; final disposable verification/visual evidence recorded in VERIFICATION_HISTORY. Owner review pending.
Canonical remains v65.0.0; v66.0.2 Settings and v66.0.7-.8 still require closure.

## v66.0.5 - Flexible Rankings, Categories and Awards

Owner accepted v66.0.4 report results and HTML/PDF layout on 2026-09-12. Continuing the recorded Flexible sequence.
Adds separate read-only Flexible sections in Rankings Dashboard, Category Rankings and Awards & Winners.
Visible Materials and Base Material/Manufacturer/Reinforcement filters apply before any rigid-score eligibility.
Category grouping and row limits operate within exact method/condition groups; equal means retain shared competition ranks.
Two distinct measured materials are required for ranks or awards. Missing/unmatched values remain unranked; zero remains measured.
Retention, force reduction and recovery have explicit directional awards; force/stress/Shore are descriptive without universal winners.
Overall stays unchanged. Flexible category selectors and Export Flexible CSV are independent of the existing score lists.
Saved refresh, filter changes, Reset and empty-scope clearing update all three sections. Ranked report HTML/text uses the same renderer.
Help and Full Verification cover scope, peers, ties, missing data and safe exports. No new editable grid, seed change or runner scenario.
Debug/Release and Help/docs pass. Profile `20260912003327-0cfad714` passes 454/454 with exact-state recovery.
Synthetic WPF rows and exports reviewed. Final HTML header-spacing correction rebuilt separately; owner runtime review remains.
Canonical remains v65.0.0; no live publication or milestone closure.

## v66.0.4 - Flexible Reports and PDF Exports

Candidate: saved active-session Flexible aggregates now follow each report's actual MaterialID scope in HTML, text and PDF.
All six public report families use a closed aggregate DTO with numeric conditions and opaque group/method identifiers.
Private notes, printer identity, specimen identifiers and raw method keys are excluded. Owner approved public templates 2026-09-12.
Flexible source tables participate in freshness fingerprints. Legacy Overall and rigid-test completeness remain unchanged.
Fallback PDFs continue across pages; certificate validation counts materials independently from page count.
Full Verification now checks safe projection, all six publishers, missing values, continuation and certificate identity.
Existing smoke owns these pure synthetic contracts; no new input, AutomationId, runner authorization or seed migration is needed.
Help/docs and Debug/Release pass with zero warnings. Profile `20260912001436-525fe4d1` passes 453/453 and exact recovery.
Reports scenario validates 699 catalog entries and 2103 artifacts. Synthetic PDF layout passes; owner export review pending.
Canonical remains v65.0.0. This candidate neither uploads reports nor closes the v66 milestone.

## v66.0.3.1 - Flexible Material Detail Handoffs

Owner accepted the compact v66.0.3 layout. Adds saved Flexible information to Material Detail Compare, Video Planner and Recommendations.
Compare uses the exact method/condition key, A-D identities, mean/unit/n and an unmatched-peer marker; no universal winner or score.
Selected-material video briefs use measured topics; guidance relates recorded load/retention/recovery/hardness to comparison choices.
Matching candidates require shared measured keys and distinct MaterialIDs within the current Materials scope. Empty data remains empty.
Both panels identify the displayed material, work without Overall and refresh from saved evidence; saved ideas remain immutable.
Existing Overall and global ranking/planner/research/export contracts remain owned by the recorded later increments.
Help and existing Full Verification cover isolation, matching, missing/zero and measured-topic guidance. No new input or scenario.
Debug/Release, Help and documentation gates pass. Profile `20260911234829-81ae08d6` passes Full Verification 452/452 and exact recovery.
Synthetic WPF renders inspected; owner runtime review pending. Canonical remains v65.0.0; no publication or release closure.
## v66.0.3 - Canonical Flexible Evidence and Material Details

Adds a saved active-MaterialID evidence projection shared with Comparable Results, including Recovery residual height loss.
Material Detail > Mechanical > Engineering Dashboard shows compact Flexible tables with mean, n, SD, CV, range and units.
General shows only coverage and the Mechanical location; Test setup expands each method once.
Inactive sessions and unfinished edits do not enter material summaries; all active saved sessions may contribute matching specimens.
Stress derives from raw force/geometry; force/stress distinguishes displacement; reduction requires unique matched 10/30 s holds.
Existing Overall, raw data, schema44 and historical relaxation storage remain unchanged. Internal method metadata stays private.
Help, saved-evidence and detail-format Verification contracts are extended; the existing disposable smoke owns acceptance.
No new input surface, runner authorization, seed migration or external publication. Visual/owner acceptance remains required.
The full owner request is tracked through v66.0.4-.8; reports/PDF, rankings/awards, research and analytics are not yet integrated.
Debug/Release and Help/docs pass. Profile `20260911223150-70e446de` passes Full Verification 451/451 and exact recovery.
Canonical release remains v65.0.0; owner runtime acceptance is pending.
### Owner layout correction

Owner rejected repetitive General method/statistics prose and requested Mechanical dashboard parity.
General now contains coverage and the Mechanical location only. Mechanical / Engineering Dashboard has a Flexible table per method,
with condition, result/unit, mean, n, SD, CV and range. Each saved method appears once in collapsed Test setup; shared conditions
are shown once. The original verbose field builder is replaced, with no unused adapter retained. Saved cache and raw inputs persist.
Selected-material dashboard scope moved forward from v66.0.7; other analytics remain planned. Overall remains unchanged.
Existing Verification checks the revised read-only renderer, setup grouping and empty results; no new editable grid or scenario.
Help, field ownership, Debug/Release and documentation gates pass. Profile `20260911230648-cd4b8e83` passes Full Verification 451/451 and exact database/business-state recovery.
Synthetic WPF table rendering inspected; owner review of the revised Mechanical dashboard remains pending.


### Wide-window spacing correction

Flexible tables use bounded 330/220 px text columns plus compact numeric columns, aligned left (950 px total).
Long conditions wrap; narrow viewports retain horizontal scrolling. Enlarging the window no longer expands the columns.
Debug/Release pass with zero warnings/errors. Actual WPF synthetic renders inspected at 1100 and 1900 px; spacing remains identical.
Cosmetic-only change: no data, calculations, entry behavior, Help labels or scenario authorization changed; no new tester test warranted.
Existing Help ownership remains valid. Owner visual acceptance of the new spacing is pending.

## v66.0.2 - Recovery Hold-time Default

Adds Default recovery compressed hold under Settings Manager / Flexible Material Testing, initially 30 s. Add Recovery snapshots it
into Compressed hold s; existing measurements and the separate 60 s rest default remain unchanged. Missing settings are added by the
existing SQLite default-maintenance path without replacing saved choices. Nonnegative finite input is required by editor and Save.
Help and existing Full Verification cover default presence, validation and row snapshots. No schema/seed or new runner scenario.
Debug/Release and Help/docs pass. Profile `20260910182851-e2f30af3` passes Full Data Verification 450/450 and exact database/business-state recovery.
Owner runtime acceptance pending; no release closure or publication.

## v66.0.1 - Recovery TVL Contact Entry

Adds TVL contact offset mm as an alternate Recovery input. With TVL zero retained from initial contact, 0.14 mm means height loss;
10 mm initial height gives 9.86 mm recovered height. Direct height entry remains supported and historical offsets are derived.
The existing height columns remain canonical; no schema/seed change. Decimal-comma input and invalid pending text are preserved.
Shared input/focus handlers remain unchanged; property notifications synchronize fields without rebinding.
Help and existing calculation/persistence Verification contracts are extended. No new runner scenario or authorization is required.
Debug/Release and Help/docs pass. Profile `20260910181732-9500d441` passes Full Data Verification 449/449 and exact database/business-state recovery.
Owner runtime acceptance is pending; canonical release remains v65.0.0.

## v66.0.0 - Compression Force Retention

Owner accepted tab/summary behavior. Follow-up correction: Add Recovery defaults to 20% compression for new rows only.
Help is synchronized. No new tester scenario is warranted for this literal default; input, calculation and storage paths are unchanged.

- Candidate: adds calculated Force retention % to Compression, using compatible factual constant-displacement holds and the unique
  earliest time as reference. Missing/unreached readings, ambiguous reference times and zero reference forces produce no percentage.
- Reference changes notify dependent rows without rebinding or moving the active editor; accepted shared input handlers are reused.
- Removes Add Relaxation Point and its handler. Saved Stress Relaxation appears only for specimens with historical rows.
- Comparable Results summarizes unrounded per-specimen retention by method, target, displacement, cycle and actual time interval.
  Repeated readings do not inflate independent n; mean, sample SD, CV and range use the existing summary conventions.
- Existing Full Verification owns formula and UI contracts; no new runner scenario or authorization is needed. Help is updated.
- Debug/Release, Help/docs and vulnerability gates pass. Profile `20260910173647-74918792` passes Full Data Verification 448/448 and exact database/business-state recovery.
- Owner runtime acceptance remains pending. Canonical release remains v65.0.0; no commit or publication yet.

## v65.0.0 - Catalog-driven Material Entry Choices

- Refreshes the new-Material Base Material dropdown from all non-empty canonical Base Materials immediately before the row is created
  and focused, so newly added entries such as PEBA do not require an application restart.
- Retains canonical BaseMaterialId binding and historical fallback values.
- Keeps the Materials Base Material filter occurrence-based; unused catalog entries do not appear as zero-result filters.
- Help and deterministic verification cover the split dropdown/filter contract. Debug/Release pass with zero warnings/errors; profile
  `20260910000134-b1e178be` passes Full Data Verification 447/447 and exact-state recovery. Owner runtime acceptance passes on
  2026-09-10: PEBA is available and selectable for a new Material without restart.

## v64.0.8 - Flexible Edit-transaction Rebind Safety

- Prevents Flexible specimen/session navigation from replacing reading ItemsSources while WPF still owns an active AddNew/EditItem
  transaction.
- Commits the active measurement cell, row and editable collection view before rebind. Failed validation keeps the current reading
  rows visible with an actionable status; a final guard contains an unexpected rebind failure rather than closing the application.
- Preserves raw values, calculation/save behavior, direct-entry focus and keyboard navigation.
- Windows event 1026 supplied the exact exception and stack. Debug and Release build with zero warnings/errors; disposable profile
  `20260909230628-1b4f91ed` passes Full Data Verification 446/446 and exact-state recovery. Owner runtime acceptance passes on
  2026-09-09: immediate specimen switching after measurement entry causes no crash or lost value.

## v64.0.7 - Flexible Measurement Membership in Materials

- Adds read-only `In Flexible` immediately after `In Heat` in Fast Materials.
- Derives Yes from a MaterialID-linked Flexible specimen only when it has a factual compression/relaxation force, recovery height or
  Shore hardness value. Empty specimens and blank prepared compression rows remain No.
- Keeps Tested Status unchanged and explicitly four-module: Tensile, Impact, Stiffness and Heat only.
- Advances the saved-layout contract and inserts In Flexible after In Heat without resetting other saved widths/order.
- Help and deterministic verification cover placement, derivation and Tested Status isolation. Debug/Release pass with zero
  warnings/errors; profile `20260909222055-b67b19e2` passes Full Data Verification 445/445 and exact-state recovery. Owner runtime
  acceptance passes on 2026-09-09: placement and Yes/No behavior are correct and Tested Status remains four-module only.

## v64.0.6 - Flexible Cell Entry and Keyboard Navigation

- Editable Flexible cells now focus and create their editor during the original mouse action, then restore the precise text caret;
  Compression `Force N` no longer intentionally waits for a second click.
- Flexible grids register the shared handled-events keyboard route. Tab/Shift+Tab and arrows commit the current edit, move across
  editable cells and skip calculated/read-only columns.
- v64.0.5 selection, consecutive deletion, Settings defaults and historical reading behavior remain unchanged.
- Repository rules now require every new WPF data-entry surface to inspect and match the accepted Tensile Measurements click, focus,
  keyboard, validation, commit/save and non-rebinding behavior before implementation and runtime acceptance.
- Help and deterministic Verification cover the new editor-focus and keyboard-navigation contracts. Debug and Release build with zero
  warnings/errors; profile `20260909214927-33d87e07` passes Full Data Verification 444/444 and exact-state recovery. Owner runtime
  acceptance passes on 2026-09-09: single-click typing and keyboard movement retain editor focus.

## v64.0.5 - Flexible-grid Direct Editing and Displacement Default

- Editable cells in all six Flexible Material Testing grids now enter edit mode on the first plain click; calculated columns remain
  read-only and ordinary cell/row-header selection is preserved.
- Settings Manager adds a positive SQLite-backed `Default compression displacement`, built in as 2 mm. New prepared 10 s/30 s rows
  and manually added compression points snapshot it; existing readings are never rewritten.
- Help and Full Data Verification cover the four settings, direct-edit registration and prospective compression-point defaults.
- Delete Selected Reading now resolves the active cell's row before the legacy SelectedItem fallback and shows guidance when no row is
  selected. It removes the row from both canonical storage state and the filtered visible list, so deletion is shown immediately.
- Consecutive deletes retain normal WPF selection state: CurrentCell is no longer invalidated or the child grid rebound after each
  delete, and current/selected-cell changes update the remembered reading.
- After a successful delete, the adjacent surviving row is explicitly selected and remembered so the next delete action has an
  unambiguous target without specimen navigation or an extra recovery click.
- Isolated and normal Release builds pass with zero warnings and zero errors. Disposable profile
  `20260909201802-a3da3946` passes Full Data Verification 443/443, navigation and exact-state recovery. Owner runtime acceptance
  is accepted on 2026-09-09; consecutive deletes now work without switching specimens.

## v64.0.4 - TPU Pending-row Validation Fix

- Fixes Add Compression Specimen being rolled back because its newly prepared 10 s/30 s rows had no displacement yet.
- Completely blank preparation rows now persist normally. Once force is entered on a reached row, displacement remains required;
  Target reached off continues to mean a genuine force-limited outcome.
- Adds deterministic pending/invalid/completed/force-limited validation coverage without changing saved data or schema.
- Owner confirms the formerly failing Add Compression Specimen path works on 2026-09-09; v64.0.2-v64.0.4 and the v64 milestone close.
- Debug/Release and documentation/Help gates pass. Disposable profile `20260909175133-18ad8ba2` passes Full Data Verification 442/442
  and exact database/business-state recovery.

## v64.0.3 - TPU Compression Method v1.0

- Governs `3DPIceland Labs TPU Compression Test` as method `3DP-TPU-COMP-v1.0`: nominal Ø9 x 10 mm, 100% rectilinear,
  Z compression, approximately 15-second manual approach and 20% strain.
- New compression specimens receive editable first-cycle 10 s and primary 30 s reading rows. Existing specimens and historical method
  snapshots are unchanged; new general compression points default to 20% / 30 s.
- Comparable Results adds sample SD (n−1), CV, minimum and maximum, and reports 10-to-30-second force reduction separately.
- Adds MaterialID-linked/public-allowlisted website payload fields and visible detailed-result wording without adding compression to the
  general score. Missing or ineligible results remain unavailable rather than inferred.
- Adds the exact non-standard method and limitations to Help, public Methodology and the generated whitepaper source. The supplied 64D
  ten-specimen round remains unlinked verification/documentation evidence; its corrected specimen-2 30 s value is 405 N.
- Debug/Release and Help/release-documentation gates pass. Disposable profile `20260909172724-bc37a4b1` passes Full Data Verification
  441/441, all website/whitepaper TPU contracts and exact database/business-state recovery.
- Debug/Release and Help/release-documentation gates pass. Disposable profile `20260909172724-bc37a4b1` passes Full Data Verification
  441/441, all website/whitepaper TPU contracts and exact database/business-state recovery.

## v64.0.2 - Configurable Flexible-specimen Defaults

- Adds SQLite-backed Settings Manager values for default flexible-specimen diameter, height and Shore thickness, initially 9 mm.
- Copies the positive-mm defaults only into new specimens; existing saved geometry and calculated results are never rewritten.
- Save validates all three values; Reload restores saved values and Restore Built-in Defaults restores 9 mm.
- Help and Verification are extended. Owner acceptance covers prospective creation, restart and preservation of an earlier specimen.
- Isolated Debug/Release builds, Help and release-documentation gates pass. Disposable smoke profile
  `20260909031115-ccf084cb` passes Full Data Verification 439/439 and exact database/business-state recovery.

## v64.0.1 - Standalone Flexible-material Testing Workspace

- Moves flexible-material compression, relaxation, recovery and Shore measurement entry from the Experimental Testing editor into a
  dedicated top-level Flexible Material Testing tab. Experimental Testing remains focused on controlled Series/Runs and its legacy
  Tensile, Impact, Stiffness and Results workflow.
- Adds schema v44 MaterialID-linked test sessions. New flexible tests no longer require an Experimental Series or Run; existing v43
  specimen graphs migrate losslessly into sessions while retaining the former Run ID as read-only provenance.
- Preserves all specimen settings, raw readings, calculated results and comparison rules. Session deletion remains explicitly confirmed,
  and deleting an Experimental Run no longer removes migrated or standalone flexible-test history.
- Shows MaterialID together with Website Display Name in the session selector, places specimen actions above the specimen table and
  reading actions below it, and removes the obsolete requirement for a specimen to retain an Experimental Run ID.
- Fixes the owner-reproduced Add Compression Specimen crash by persisting an absent optional Experimental Run foreign key as SQL NULL.
  Failed session/specimen saves now roll back the just-added UI row and surface the error in the workspace instead of terminating WPF.
- Changes only the editable defaults for newly created specimens to 9 mm diameter and 9 mm height/thickness. Existing saved specimen
  dimensions and their calculated results remain unchanged.
- Updates contextual Help, Navigate, stable AutomationIds, the control inventory, Excel recovery and deterministic migration/persistence
  contracts. Debug/Release builds and Help/release-documentation gates pass. Final profile `20260909000443-cb78306f` visits
  24/24 top-level and 16/16 nested tabs, passes Full Data Verification 438/438 and restores the exact business-state hash. Owner confirms
  the corrected Add Compression Specimen path works; v64.0.1 and the v64 milestone are runtime accepted on 2026-09-08.

## v64.0.0 - TPU Compression and Shore Measurement Foundation

- Adds schema v43 specimen-aware storage under Experimental Runs for flexible-material specimens, compression points, stress
  relaxation points, recovery observations and Shore readings while preserving the legacy Experimental five-result graph unchanged.
- Snapshots actual specimen geometry, optional mass, infill/pattern, nozzle, layer, shell, temperature, extrusion multiplier, other
  print settings and method version/notes with each specimen. The initial cylinder/profile values are editable defaults.
- Calculates compressive strain from displacement/initial height and apparent compressive stress from force/gross cylindrical area.
  Named target results retain actual hold time; force-limited targets are explicitly not reached and never become zero or estimates.
- Calculates actual-time force retention within the same specimen/cycle/compression group and Residual Height Loss after a recorded
  rest. The UI explicitly avoids Compression Strength, Young's Modulus and Compression Set claims.
- Stores Shore A and D as separate measured scales, distinct from manufacturer-provided hardness, without conversion or cross-scale
  averaging. Comparable Results groups exact saved methods/conditions, reduces repeats per specimen and reports independent specimen
  count, mean and sample standard deviation.
- Extends in-application Help, stable AutomationIds, the control inventory, schema-42 recovery compatibility and deterministic formula/
  reopen-persistence Verification. Website publishing, general scoring, equipment integration and full Compression Set remain out of scope.
- Debug and Release isolated solution builds pass with zero warnings/errors. Help and release-documentation gates pass. Disposable
  Release smoke profile `20260908211459-c4332cb0` visits 23/23 top-level and 17/17 nested tabs, resolves Flexible Materials Help,
  passes Full Data Verification 438/438 and preserves the exact business-state hash.
- Owner confirms all guided specimen creation, compression, force-limit, relaxation, recovery, separate Shore A/D, comparable-results
  and restart/reload checks work normally. v64.0.0 and the v64 milestone are runtime accepted on 2026-09-08.

## v63.0.1 - Public Heat Deflection Methodology

- Adds Heat Deflection to the Methodology overview chip, jump navigation and responsive measurement-card grid.
- Documents the immutable `3dp-thermal-deflection-fixture-v1` specimen, 110 mm span, nominal 54 g load, 2.00 mm endpoint, nearby
  BlueDOT probe-indicated °C result and non-linear oven-ramp context without claiming specimen temperature, ASTM D648 or ISO 75 HDT.
- Synchronizes the embedded website portal and governed whitepaper source; the stable methodology v1.0 filename and all measurement,
  score, storage and publication contracts remain unchanged.
- Adds deterministic rendered-portal and whitepaper-source drift checks. Disposable profile `20260824215920-ede0ec4b` passes Full
  Data Verification 437/437 with exact business-state evidence.
- Whitepaper renders as a clean 32-page PDF after removing an orphaned continuation page; Heat Deflection and revision pages pass
  visual review. Owner accepts desktop/narrow HTML Preview content and layout and confirms Verification PASS on 2026-08-24.
- v63.0.0-v63.0.1 are complete and the v63 public-website-accuracy milestone closes; Production and FTPS remain blocked.
- README runtime/development identity is synchronized, and its stable installer and portable routes return HTTP 200 during closure.
- Automation assessment: the existing read-only smoke and Full Verification boundary owns the content contract; no mutating scenario
  is warranted. Help assessment: no in-app control, label, navigation or workflow changed, so in-application Help is unaffected.

## v63.0.0 - Impact Chart Orientation-label Integrity

- Scopes website orientation terminology to the owning chart instead of globally replacing the shared Flat/Upright legend.
- Keeps `Tensile Strength` and `Layer Adhesion Strength` on the tensile chart while using `Impact Strength Flat` and
  `Impact Strength Upright` on the Impact Resistance chart, including chart tooltips.
- Adds actual-render website Verification plus a deterministic cross-chart leakage probe; Full Data Verification passes 435/435 with
  exact business-state recovery on disposable profile `20260824213737-c2e22572`.
- Does not change measurements, units, colors, calculations, saved data or report snapshots. Production and FTPS remain blocked.
- Automation assessment: the existing read-only website Verification path owns the deterministic contract; no new mutating runner
  scenario is warranted. Help assessment: no in-app control, label, navigation or workflow changed, so Help content is unaffected.
- Debug and Release solution builds pass with zero warnings/errors. Owner accepts desktop/narrow Preview rendering and confirms Full
  Data Verification PASS on 2026-08-24; v63.0.0 is complete.

## v62.0.3 - Materials Heat Coverage and Tested-status Integration

- Adds read-only `In Heat` immediately after `In Stiffness` in Fast Materials.
- Derives Heat coverage from valid canonical Heat Deflection results by stable MaterialID; the field is never independently editable.
- Changes Tested Status to Not tested for zero modules, Partially tested for one to three, and Fully tested only for all four.
- Introduces schema v42 `InHeat` compatibility across SQLite persistence, material mappings, spreadsheet export, recovery and report fingerprints.
- Refreshes Materials immediately after Heat add/update/clear and extends disposable thermal automation to verify Yes/No persistence.
- Updates Materials Help and deterministic Full Verification.
- Migrates existing saved Materials layouts by inserting `In Heat` immediately after their saved `In Stiffness` position without
  resetting any other saved width/order; this corrects the owner-observed new-column fallback to the far right.
- The migration is one-time/versioned, including repair of the initially appended `DisplayIndex 52`; later intentional user moves remain saved.
- Debug/Release, Help 703/703, documentation and NuGet gates pass. Canonical-seed profile `20260824212528-729ab735` passes
  Full Data Verification 434/434 with exact business-state recovery.
- Owner accepts Heat values, four-module status behavior and corrected saved-layout placement on 2026-08-24; v62.0.3 is complete.

## v62.0.2 - Purchase-order Line Editor Focus and Keyboard Navigation

- Gives the Purchase Order line grid the accepted one-click TextBox/ComboBox edit
  activation and handled-events keyboard navigation path.
- Commits valid values on Enter, Tab, Shift+Tab and arrow navigation, then moves
  predictably across visible bound editable cells.
- Skips dynamically locked landed-cost inputs while retaining editable receiving,
  material-link, storage and Notes fields on calculated orders.
- Does not attach generic bulk-update or paste actions to Purchase Order lines.
- Updates both Purchase Order Help topics; deterministic Verification owns grid
  configuration/lock scope while physical mouse and caret behavior remains manual.
- Debug/Release pass with zero warnings/errors; Help 703/703, release documentation
  and NuGet gates pass; disposable Full Data Verification passes 433/433 with exact
  state recovery.
- Owner accepts one-click, keyboard navigation and calculated-order lock behavior
  and confirms Full Data Verification PASS on 2026-08-24; v62.0.2 is complete.

## v62.0.1 - Materials Pricing Derived-field Immediate Refresh

- Recalculates MSRP/Landed USD and USD/kg synchronously when a committed Fast
  Materials edit changes amount, currency or spool weight.
- Refreshes the active owner-drawn row snapshot in the same commit without moving
  selection, rebuilding rows or resetting viewport offsets.
- Retains the existing debounced canonical auto-save and dependent-module sync.
- Adds deterministic amount/currency/weight, parallel MSRP/Landed, snapshot and
  unrelated-field preservation coverage.
- Help requires no change because labels and canonical auto-save ownership remain;
  Help 703/703 and release documentation pass.
- Debug/Release pass with zero warnings/errors; disposable Full Data Verification
  passes 432/432 with exact state recovery and the NuGet audit reports no findings.
- Corrects the v61.0.3 thermal population gate exposed by owner-data growth: every
  retained result must have canonical method, range, MaterialID and governed
  workbook/manual provenance, while supported manual add/update/clear may change
  the historical workbook-source count.
- Owner accepts immediate pricing refresh and confirms corrected Full Data
  Verification PASS on 2026-08-24; v62.0.1 is complete.

## v62.0.0 - Inventory Material-name Projection Integrity

- Reuses the canonical Website Display Name in the Inventory material selector,
  editable spool grid, filtering, default sorting and purchasing reports.
- Falls back to the computed material identity and then MaterialID only when the
  canonical display name is absent; no Inventory, purchase or Material data changes.
- Adds deterministic single-prefix, fallback and downstream report coverage.
- Help assessment: no update required because labels, navigation, save timing and
  user decisions are unchanged.
- Debug/Release pass with zero warnings/errors; Help coverage passes 703/703 and
  disposable Full Data Verification passes 431/431 with exact state recovery.
- Direct/transitive NuGet vulnerability audit reports no vulnerable packages.
- Owner accepts the corrected Inventory and downstream report presentation on
  2026-08-24; v62.0.0 is complete.

## v61.0.8.4 - Final Help, Evidence and Owner Acceptance

- Reconciles the four hidden tester-only thermal controls into the Help inventory
  without adding them to normal user guidance; Help coverage passes 703/703.
- Aligns README development focus, canonical VERSION and the v61 feedback ledger
  while retaining v60.0.6 as the runtime-accepted application release.
- Passes documentation, 136-column roadmap, diff and dependency-vulnerability
  gates. Owner confirms Full Data Verification PASS and accepts the final runtime
  checklist on 2026-08-14; v61 is complete. Production and FTPS remain blocked.

## v61.0.8.3 - Cross-surface Deterministic Contract Closure

- Reconciles one deterministic owner for every thermal projection, missing-value,
  analytics, ranking, award, YouTube, AI privacy and public-output contract.
- Confirms Full Data Verification 430/430 covers stable data contracts while
  browser and PDF layout remain owner-accepted manual visual evidence.

## v61.0.8.2 - Disposable Thermal Persistence Runtime Automation

- Adds a bounded `thermal` AutomationRunner scenario with exact disposable
  MaterialID authorization and no owner-database or external-publication authority.
- Verifies add, restart persistence, update, restart persistence, clear and final
  missing-state persistence through the canonical manual thermal save path.
- Requires exact final logical database and business-state recovery; disposable
  profile `20260814222751-a8d4ae0a` passes Full Data Verification 430/430.

## v61.0.8.1 - Final Thermal Coverage and Gap Ledger

- Maps every v61 persistence, UI, analytics, AI, ranking, YouTube and public-output
  contract to deterministic, disposable-runtime, manual-visual or retired ownership.
- Confirms the one-time Excel transition remains retired and must not be revived.
- Identifies one genuine gap: bounded disposable UI add/update/clear/restart thermal
  persistence with exact final-state recovery.

## v61.0.7 - Public Website, Reports and Thermal Radar Accepted

- Adds nullable fixture °C, normalized score, method version and concise BlueDOT/
  non-standard limitation fields to canonical Website DATA and public DTO allowlists.
- Expands website and material-report performance radars to the six accepted axes;
  legacy Overall remains separate and missing thermal evidence remains unavailable.
- Adds thermal evidence to material and comparison reports without exposing source
  files, hashes, internal notes or paths. Production and FTPS remain blocked.
- Adds a dedicated raw fixture-temperature chart below Stiffness and a selectable
  °C metric in Selected filament vs material type averages.
- Adds normalized Thermal to Material Family Heatmap with missing-value honesty.
- Owner accepts local website/report output and Full Data Verification PASS on
  2026-08-14. Production and FTPS remain separately guarded.

## v61.0.6 - AI Assistant Thermal Context and Safety Boundary

- Adds allowlisted raw fixture °C, normalized score, method version and explicit
  non-standard limitation to local AI briefs and exact provider payload preview.
- Extends material intelligence, recommendations, comparisons, collection briefs
  and pipeline coverage without inferring missing results.
- Excludes source filenames, hashes, notes, paths and timestamps from provider data.
- Preserves exact preview, one-time live consent, store=false, no-tools, cancellation
  and deterministic fake-provider boundaries.
- Full Verification asserts thermal fields, ASTM/ISO safety wording and privacy exclusions.
- Owner accepts local output, exact payload preview, methodology/privacy wording
  and Full Data Verification PASS on 2026-08-14.

## v61.0.5 - App-wide Thermal Decision Surfaces and Radars

- Adds one versioned fixed-200 °C thermal analytics projection; missing results
  remain unavailable and legacy five-axis Overall is unchanged.
- Adds Thermal to Material Detail Charts, Compare, Analytics grouping and the
  six-axis radar, Rankings Dashboard, Category Rankings, Awards and Insights.
- Extends local YouTube planning with thermal strongest-axis, title and talking-
  point context while retaining fixture-specific/non-standard interpretation.
- Requires two measured peers before thermal rank or winner context is shown.
- Adds deterministic formula, saturation, missing-value, surface and Overall-
  invariance Verification. Existing smoke owns safe read-only surface traversal.
- Owner review adds raw Deflection temperature °C to Compare Measured Properties
  and an always-visible Thermal evidence column/status count to YouTube Research.
- Owner accepts corrected Compare, YouTube Research, all named thermal surfaces
  and Full Data Verification PASS on 2026-08-14.

## v61.0.3 - Thermal Canonical Population and Transition Retirement

- Used a preview-first, source/state-verified transaction to populate the accepted
  one-time MaterialID/Hitamæling source; blanks remained non-destructive.
- Owner confirms source SHA-256 `5CC2742C...58CE`. Canonical schema-v41 seed now
  contains 191 results and preserves 30 blanks; SHA-256 is `28741D5F...8E25`.
- Owner accepts preview/apply, 191 populated rows, restart, export and Verification.
- Retires the completed one-time import/export buttons, handlers, service, verifier,
  Help and automation discovery. Direct app entry is now the supported workflow;
  governed disaster recovery retains thermal data.
- Owner accepts the final post-retirement UI and Verification PASS on 2026-08-14.

## v61.0.2 - Native Heat Deflection Workspace, Help and Persistence

- Adds a 23rd top-level `Heat Deflection` workspace and grouped Navigate item.
- Uses a 15-column Fast grid synchronized to Materials scope, with one editable
  25-300 °C result, measured date and notes per MaterialID.
- First result defaults an empty date to today; valid commits auto-save. Blank
  result explicitly deletes its thermal row, date and notes.
- Method version is read-only and bound to the immutable fixture-v1 snapshot.
- Central Help documents the fixture, BlueDOT limitation, non-linear oven ramp
  and non-ASTM/non-ISO boundary.
- Profile `20260814174328-29081146` passes 427/427, 23/23 tab/menu navigation
  and exact business-state recovery. Help coverage passes 696/696.
- Owner accepts entry, invalid-value rejection, restart persistence, explicit
  clear, layout and Help readability on 2026-08-14.

## v61.0.1 - Canonical Thermal Schema and Governed Workbook Import

- Advances the canonical SQLite schema from v40 to v41 with one thermal result
  per MaterialID and an immutable fixture-method snapshot.
- Adds preview-first `.xlsx` parsing with exact MaterialID binding, source
  SHA-256, 25-300 °C validation and insert/update/unchanged classification.
- Blank workbook cells never clear accepted results. Duplicate, unknown,
  non-numeric, non-finite or out-of-range rows block the complete apply.
- Adds both thermal tables to governed Excel disaster recovery while preserving
  compatibility with schema-v40 and older accepted recovery packages.
- Adds deterministic Verification for successful/idempotent apply, invalid-row
  rejection and immutable-method enforcement.
- No user-facing control exists until v61.0.2; Help and UI automation changes
  are therefore intentionally deferred. Public outputs and scores are unchanged.
- App, runner and verifier Debug/Release builds pass; disposable v40 migration
  and refreshed v41 seed profiles each pass Full Data Verification 426/426.
- The governed corrected-workbook preview against the configured 221-Material
  database resolves every ID: 191 inserts, 30 blanks and zero issues. The
  earlier stale 201-Material seed was corrected; preview remains read-only.
- Owner accepted the corrected 221-Material preview and schema/import
  foundation on 2026-08-14. No thermal measurement was imported.

## v60 Parent Closure - Bug Fixes and Workflow Reliability

- Reconciles all six owner-accepted v60 feedback increments under the final
  v60.0.6 `WORKFLOW-RELIABILITY` application identity.
- Corrects the v60 roadmap and Engineering Reports feedback disposition drift.
- Reconciles final README, Help, automation and Verification without changing
  schema v40 or owner data. Profile `20260814155640-b34540e5` passes 425/425,
  627 report artifacts and exact database/business-state recovery.
- Help 694/694, documentation, dependency vulnerability and app/runner
  Debug/Release gates pass with zero warnings/errors.
- Owner runtime accepts the exact Candidate installer and portable bytes;
  Production and FTPS remain unchanged until clean-tree promotion.
- Candidate package gates pass. Exact-portable profile
  `20260814160759-c1d6442f` passes Verification 425/425, 627 report artifacts
  and exact state recovery; owner installer/portable acceptance passes.
- Byte-preserving Production promotion at commit `f9d1ea3`, guarded remote
  backup and FTPS publication pass. Independent versioned/stable HTTPS downloads
  reproduce exact installer, portable, update ZIP and BOM-less feed bytes.

## v60.0.6 - Bug Fixes and Workflow Reliability

- Adds one shared active-Windows-culture calendar-date display/input codec with
  canonical ISO `yyyy-MM-dd` persistence and known Icelandic legacy reading.
- Applies it to PO, Inventory, Fast Materials, Video Publish and native/
  Experimental measured dates, including read-only PO rate-date presentation.
- Canonicalizes PO-to-Materials/Inventory propagation and rejects invalid WPF
  or complete Fast Materials date edits without partial persistence.
- Localizes internal purchasing-report calendar values while retaining ISO
  generated timestamps and unchanged public/deterministic artifact contracts.
- Leaves schema, seed, Excel/JSON interchange, immutable snapshots, UTC, IDs,
  file names, logs, manifests, public reports, Production and FTPS unchanged.
- Updates Help and deterministic Verification. Existing reports automation owns
  runtime acceptance; no new mutating scenario or AutomationId is warranted.
- Debug/Release app and AutomationRunner builds pass. Disposable profile
  `20260814153636-06cea92b` passes 425/425, 627 artifacts and exact state recovery.
- Owner accepts the Icelandic runtime presentation and confirms Full Data
  Verification PASS.

## v60.0.5 - Engineering Reports Main-site Navigation

- Removes the redundant standalone-directory link and technical catalog/manifest
  note from the bottom of the embedded page without removing their stable routes.
- Converts Engineering Reports from an ordinary standalone link to a true
  `#reports` main-site tab with the existing button, focus and hash semantics.
- Embeds the exact identified content from the canonical generated report
  package instead of duplicating its catalog renderer or fetching it in-browser.
- Preserves `reports/index.html`, `reports/index-test.html` and every existing
  report HTML/PDF/metadata deep route as supported standalone destinations.
- Keeps tab clicks, direct hashes and browser Back/Forward under the existing
  `pushState`/`hashchange` owner; individual report links remain normal navigation.
- Removes the redundant standalone-directory link from the bottom of the
  embedded page while preserving the stable standalone route contract.
- Adds a responsive, keyboard-focusable material-directory wrapper and retains
  the existing horizontally scrollable mobile tab strip.
- Website generation requires the validated fragment and fails closed if it is
  absent. Public allowlists, report content, staging scope, Production and FTPS
  are unchanged.
- Updates Website Preview Help and deterministic Preview/Production, embedded
  fragment, no-iframe, route and history contracts. Existing reports automation
  owns runtime generation and exact-state recovery.
- Debug/Release app and AutomationRunner builds plus Help/docs gates pass with
  zero warnings/errors. Disposable reports profile
  `20260814142236-007cbc3a` passes Full Data Verification 424/424, verifies 627
  artifacts and restores exact logical/business state.
- The dedicated shared-renderer, `#reports`, stable-route and no-iframe/client-
  fetch gate passes. Owner runtime/visual acceptance passes on the final Preview;
  Production and FTPS remain untouched.

## v60.0.4 - Manufacturer Report Table Containment

- Contains the complete 17-column public Manufacturer Report product table in
  a responsive horizontal region instead of allowing it to escape the report.
- Makes the region keyboard-focusable, adds a visible focus indicator and
  preserves every existing column, cell, public link and allowlisted value.
- Allows natural wrapping in descriptive columns while keeping compact score
  and price columns stable across desktop and narrow HTML.
- Preserves a separate print/PDF layout that removes the screen wrapper,
  restores full-page width and wraps every column without dropping content.
- Extends deterministic public-report verification for the wrapper,
  accessibility label, screen minimum width and print override.
- Help is unchanged because no application control, label, navigation path or
  user decision changed. Visual HTML/PDF acceptance remains owner-manual.
- Debug/Release app and AutomationRunner builds, Help/docs gates and disposable
  reports profile `20260814134142-7857ce51` pass. Full Data Verification is
  423/423; 627 artifacts and exact logical/business-state recovery pass.
- The four-page Prusa3D PDF retains all 17 columns and links without clipping
  or overlap. The owner accepts contained HTML with horizontal access to the
  rightmost columns, PDF presentation and Verification PASS. v60.0.4 is complete.
- Production and FTPS remain unchanged.

## v60.0.3 - Material Identity Refresh Across Measurement Views

- Routes every Materials identity synchronization through one ordered
  MaterialID-based Tensile, Impact and Stiffness pass.
- Compares Material ID, Manufacturer, Product Line, Marketing Name, Base
  Material, Category, Variant / Finish, Reinforcement and Color independently
  rather than using a combined display identity.
- Reloads all three Fast measurement views once after every row model has
  received the new identity, preventing partial old/new snapshots.
- Preserves samples, measured dates, notes, calculations, filters and viewport
  ownership.
- Adds deterministic Black/Yellow/Black Color-only coverage when Marketing Name
  is also Black, Marketing Name-only follow-up and measurement-evidence
  preservation.
- Owner retest exposed two remaining save-path defects: duplicate advisory
  display names blocked silent SQLite save, and close committed the final
  Materials editor after stopping the identity-sync debounce. Duplicate display
  names now remain validation warnings keyed safely by MaterialID; successful
  auto-save and close synchronize and persist all three measurement identities.
- Debug/Release pass with zero warnings/errors. Disposable Release smoke
  `20260730151123-a5098658` passes Full Data Verification 423/423 with exact
  logical/business-state recovery. The follow-up fix builds Debug/Release with
  zero warnings/errors. Corrected smoke `20260730162359-1eaaead1` passes
  423/423 with exact state recovery. Owner accepts Black/Yellow/Black across
  Materials and all measurement views, clean close, restart persistence and
  Verification PASS. v60.0.3 is complete.

## v60.0.2 - Fast Materials Editor Focus and Keyboard Navigation

- Prevents delayed `LostKeyboardFocus` or ComboBox close events from closing a
  newer active Fast Materials editor.
- Defers only background canonical synchronization while an intentional editor
  remains active; explicit reload, close and reset continue to commit normally.
- Preserves auto-save, validation, filters, selected row/column, viewport and
  canonical SQLite ownership.
- Documents arrow, Tab/Shift+Tab, mouse transfer and Escape behavior in Help.
- Adds deterministic stale/current editor-event and background-refresh
  deferral contracts.
- Debug/Release pass with zero warnings/errors. Disposable Release smoke
  `20260730145422-31f69821` passes Full Data Verification 422/422 with exact
  logical/business-state recovery.
- Owner accepts four-direction arrows, Tab/Shift+Tab, mouse transfer, rapid
  edits, restart persistence and Full Data Verification PASS. v60.0.2 is
  complete on 2026-07-30.

## v60.0.1 - Purchase-order Material Creation Integrity

- Routes `Create Material from Selected Item` and `Create Materials + Received
  Spools` through one fail-closed parent-Material/Purchase-link workflow.
- Persists the complete canonical Material snapshot and Purchase Order
  headers/lines in one SQLite transaction; foreign keys remain enforced.
- Rolls back candidate Materials and links in memory when validation or SQLite
  persistence fails, keeps the application running and shows one actionable
  `Material Creation Blocked` warning.
- Preserves immutable landed-cost snapshot fields and makes retry
  duplicate-free. Inventory creation begins only after parent/link commit.
- Updates Purchase Orders Help and Full Verification. The disposable contract
  covers selected and multi-line success, forced foreign-key rollback,
  landed-cost retention and retry.
- Debug/Release and Help/documentation gates pass. Release smoke
  `20260730144248-13602dab` passes Full Data Verification 421/421 with exact
  logical/business-state recovery.
- Owner selected-item, bulk and retry behavior pass. The first owner Verification
  exposed and bounded a false v53.0.1 failure: legitimate versioned
  cross-currency Inventory rates were incorrectly required to equal legacy 1:1.
  The gate now accepts positive versioned rates with calculation provenance and
  retains exact 1:1 validation for `legacy-v1`.
- Owner rerun confirms corrected Full Data Verification PASS. v60.0.1 is
  runtime accepted and complete on 2026-07-30.

## v59.0.11 - Public Base-material Printing Guidance

- Resolves public Printing Recommendation guidance only through canonical
  `BaseMaterialId`; unlinked and invalid links fail closed without text matching.
- Publishes reviewed Base Material Catalog nozzle, bed, speed, cooling, drying,
  enclosure and profile-reference fields with explicit units.
- Labels the values base-material guidance and preserves exact per-field
  `Not recorded` rather than claiming manufacturer-, spool- or printer settings.
- Adds metadata/manifest allowlisting, catalog-aware stale-package fingerprinting,
  synchronized Help and disposable reports automation checks.
- Debug/Release builds pass with zero warnings/errors. Disposable reports profile
  `20260729173741-50c1c3bb` passes Verification 420/420, validates and hashes 627
  report artifacts and restores exact database/business state.
- Representative linked and all-missing PDFs passed Codex layout review. The
  owner accepted the full-data HTML/PDF presentation and Verification PASS.
- Partial, unlinked and orphan behavior remains deterministically covered
  because the owner catalog already has complete guidance data.
- Production and FTPS were not touched.

## v59.0.10 - Usage History Cleanup

- Adds a backup-first `Delete Material Usage History...` maintenance action for
  owner-identified development/test ledger data.
- Scopes deletion to the currently selected exact MaterialID and shows ledger
  row plus linked-spool counts in the accepted default-No dialog.
- Deletes correction/reversal rows before originals in one SQLite transaction
  and rejects cross-Material correction references.
- Preserves Materials, spools, Inventory remaining weight, measurements,
  purchasing and all private/public output data outside the selected ledger.
- Adds Help/control coverage, a synthetic SQLite preservation contract and
  disposable automation blocking for the destructive action.
- Debug/Release and Help/docs/NuGet gates pass. Smoke
  `20260729152013-913df565` passes 420/420; CRUD
  `20260729152131-1cc71adc` passes cleanup blocking and exact recovery.
- Owner acceptance confirms cancel safety, selected cleanup, released linked
  spool/Material deletion and Full Data Verification PASS; v59.0.10 is canonical.

## v59.0.9 - Spool Restricted-removal Recovery

- Prevents a Usage-referenced spool deletion from reloading the same
  `ObservableCollection` during its active `CollectionChanged` event.
- Runs the user-confirmed delete through one save path, so a restricted
  deletion produces one warning, one rollback and one canonical reload.
- Identifies the blocked Spool ID and MaterialID and explains that Usage is an
  immutable ledger filtered by its currently selected Material.
- Keeps SQLite `ON DELETE RESTRICT`, canonical Usage history, report, website,
  publication and schema-v40 contracts unchanged.
- Adds deterministic recovery coordination Verification; disposable smoke
  `20260729150254-6fd9ba36` passes 419/419 with exact state recovery.
- Owner runtime acceptance confirms the blocked deletion no longer crashes and
  Full Data Verification passes; v59.0.9 is canonical.

## v59.0.7 - Canonical Navigation and Materials Layout

- Freezes the final v59 application-byte identity for installer, portable and
  public-demo compatibility acceptance.
- Carries forward the runtime-accepted 22-tab/grouped-menu navigation and exact
  52-column Materials layout contracts.
- Keeps schema v40 and all v58 document-branding behavior unchanged.
- Candidate v59.0.7 installer and portable artifacts pass governed package
  verification. No Production or FTPS action is performed.
- Deterministic demo A/B SQLite and ZIP generation passes with schema v38,
  36 fully tested Materials, 718 valid Impact samples and empty private domains.
- Disposable application smoke passes 418/418; demo scenario passes 406/406
  applicable checks with exactly 12 governed Website N/A checks.
- Owner clean-VM acceptance confirms install, demo restore/restart, Full
  Verification and uninstall/reinstall user-data preservation.
- Guarded application, demo and signed-update publication completes with remote
  backup and stable-route-last activation.
- Independent HTTPS downloads reproduce every frozen installer, portable,
  demo and update hash; `latest.json` identifies v59.0.7 exactly.

## v59.0.8 - Navigation Parent Closure

- Closes parent v59 as a documentation-only reconciliation.
- Confirms every recorded increment is complete and README release identity,
  development focus and stable download routes align.
- Preserves accepted v59.0.7 application, installer, portable, demo and updater
  bytes unchanged.

## v59.0.6 - Materials Column Order Implementation and Acceptance

- Applies the owner-approved exact 52-column default order to clean profiles and
  explicit Materials Reset Columns only.
- Preserves existing saved Materials layouts across upgrade and leaves all
  columns visible and unfrozen.
- Corrects Reset Columns to clear both current and compatibility Materials
  layout stores so the reset remains effective after restart.
- Runtime follow-up maps Reset Columns No, Escape and window close to unchanged
  layout through the accepted named default-No dialog.
- Places Purchase Currency directly after Purchase Price in the exact default
  sequence.
- Adds exact default-order and isolated reset contracts to Full Data
  Verification; report, PDF, website and canonical-data contracts are unchanged.
- Corrected Debug/Release and Help/documentation gates pass. Disposable smoke
  `20260729012749-9dc37e1a` passes 418/418 with exact state; focused owner
  dialog/order acceptance passes.
- Owner confirms exact order, saved/reset restart behavior, Purchase
  Price/Currency adjacency, No/Escape/window-close safety and Full Data
  Verification PASS. v59.0.6 is runtime accepted.

## v59.0.5 - Materials Column-order Research and Decision

- Maps all 52 visible/unfrozen Materials columns, editability, persistence and
  export/report ownership before implementation.
- Records the owner-approved exact default order and the decision to preserve
  existing saved user layouts.
- Identifies a restart defect where Reset Columns left the current keyed
  Materials layout store populated.

## v59.0.4 - Navigation Help, Automation and Verification Reconciliation

- Confirms all 22 Navigate commands have covered Help inventory ownership and
  map to 22 unique stable top-level tab AutomationIds.
- Confirms 22 top-level and 16 nested tabs remain covered while retired
  Website/prototype names survive only in explicit absence assertions.
- Passes Help coverage, release-documentation, roadmap line-length and
  whitespace/static audits.
- Reuses accepted smoke `20260729005051-359d2f59`, which passes 417/417 with
  exact logical and business state.
- Adds no tester scenario because v59.0.2 already invokes all menu destinations
  and v59.0.3 already owns deterministic retirement evidence.

## v59.0.3 - Redundant Navigation and Prototype Retirement

- Removes the accepted-replaced one-command Website menu and its retired
  header-based handler.
- Removes the snapshot-only Materials Rendering Prototype menu/window
  entrypoint after tracing its callers and replacement condition.
- Preserves Navigate > Publishing > Website Export and the shared embedded
  renderer used by Materials, measurements, Settings and Base Materials.
- Reconciles AutomationRunner, Verification, Help catalog/matrix, runtime
  registry and generated control inventory.
- Debug/Release and smoke `20260729005051-359d2f59` pass 417/417 with exact
  logical and business state.
- Owner confirms retired entries are absent, supported rendering is normal and
  Full Data Verification passes.

## v59.0.2 - Grouped Navigate Menu

- Adds six ordered workflow groups with 22 stable commands covering every
  supported top-level tab.
- Routes every command through one non-mutating AutomationId selector that
  selects, brings into view and focuses the existing tab.
- Preserves legacy Website navigation and the snapshot prototype command until
  their separate post-acceptance retirement increment.
- Updates menu Help, control inventory, coverage ownership, Verification and
  AutomationRunner.
- Debug/Release and smoke `20260729004027-cb36e901` pass 416/416 with exact
  logical and business state.
- Owner accepts mouse and keyboard navigation plus the Website replacement;
  Full Data Verification passes.

## v59.0.1 - Canonical Top-level Tab Order

- Makes the owner-approved 22-tab sequence authoritative in XAML and retires
  startup tab mutation.
- Preserves all stable AutomationIds, nested tabs, F1 destinations, lazy
  activation and guarded-action boundaries.
- Updates AutomationRunner to visit the same ordered registry while continuing
  to select every destination by stable AutomationId.
- Replaces Inventory delete-and-reinsert autosave with stable-identity upserts.
  Usage-referenced spool deletion now rolls back and reloads instead of
  terminating the process.
- Debug/Release and corrected disposable smoke
  `20260729002614-0f7d20d1` pass 415/415 with exact logical and business state.
- Owner accepts all tabs, stable Inventory navigation/editing and Full Data
  Verification PASS.

## v58.0.6 - Governed Document Branding Closure

- Advances the final v58 parent-closure candidate after schema-v40 migration,
  recovery, renderer and identity contracts pass.
- Supplies disposable wide, tall, square and transparent PNG fixtures for
  manual report, website-document and customer-quote layout review.
- Aligns README development focus while retaining v57.0.5 as the advertised
  runtime-accepted release until final owner acceptance.
- Debug/Release and disposable smoke pass 414/414 with exact logical state.
- Owner accepts default plus wide, tall, square and transparent logo output
  across reports, website documents and customer quotes; parent v58 closes.

## v58.0.5 - Document Branding Migration and Recovery

- Extends synthetic Verification across valid, invalid-signature and
  oversized-dimension PNGs, source immutability, cache/hash parity, restart,
  corrupt fallback and Restore Default.
- Proves normalized Brand / Organization Name validation plus custom
  logo/name equality in a consistent SQLite backup.
- Preserves the prior schema-v39 seed as a supported migration fixture and
  promotes only the validated disposable schema-v40 derivative.
- Keeps AutomationRunner on its existing bounded disposable smoke contract;
  no file-dialog automation, owner database, Production or FTPS is authorized.
- Schema-v39 migration and current-schema smoke both pass 413/413 with exact
  logical database and business-state equality.

## v58.0.4.1 - Governed Document Brand Identity

- Adds an optional Brand / Organization Name beside the governed document logo,
  with `3DPIceland Labs` as the default and invalid-state fallback.
- Saves a normalized 1–80 character name immediately in schema-v40 SQLite and
  preserves it across restart, backup, restore and supported migration.
- Applies the selected brand to prominent report, public website-document and
  customer quote headings while retaining a smaller
  `Generated with 3DPIceland Engineering Platform` release provenance.
- Keeps application identity, stable report routes, canonical public main-site
  branding, historical generated files and saved calculation snapshots intact.
- Restore Default clears both custom document name and logo after the existing
  default-No confirmation.
- Owner accepts custom identity, restart persistence, combined Restore Default
  and one exact platform-provenance line; Full Data Verification passes
  412/412.

## v58.0.4 - Canonical Document Branding Renderer Integration

- Resolves one immutable Default, Custom or Fallback branding asset for
  generated report HTML, customer quote HTML/PDF, public report website
  documents and native PDF evidence.
- Embeds the normalized selected PNG in HTML while deriving a deterministic
  white-background JPEG for the stable
  `assets/3dp-iceland-labs-logo-pdf.jpg` package route and native PDF object.
- Preserves public report routes, manifests, public-data allowlists,
  HTML-to-WebView2-to-PDF rendering and saved quote calculation snapshots.
- Leaves application chrome plus canonical public main-site logo/favicon
  unchanged and does not rewrite existing generated files automatically.
- Adds deterministic provenance, source/JPEG hash and renderer parity contracts.
- Owner accepts custom/default report, public report website-document and quote
  outputs; Full Data Verification passes 411/411.

## v58.0.3 - Document Branding Settings Workflow and Help

- Adds a dedicated Settings Manager group with Select PNG, Preview and one
  Restore Default action plus honest Default/Custom/Fallback
  status and a contained aspect-ratio preview.
- Saves an accepted normalized PNG immediately to schema-v39 SQLite without
  changing the source file or retaining its path; generic Save Settings and
  Restore Built-in Defaults remain separate.
- Keeps Restore Default default-No and limits this increment to configuration
  and preview; accepted renderer output remains built-in until v58.0.4.
- Updates in-app Help, stable AutomationIds, coverage ownership and deterministic
  release contracts. Visual, keyboard, restart and dialog acceptance were
  retained as owner-runtime gates.
- Owner accepts custom/default preview, restart persistence, Escape/X-safe
  restore and the corrected non-overlapping Settings layout. Full Data
  Verification passes 410/410.

## v58.0.2 - Governed Custom Document Branding Foundation

- Advances the canonical SQLite schema to v39 with one optional document
  branding singleton that stores normalized PNG bytes and governed metadata.
- Validates PNG signature, full decode, encoded size, dimensions, decoded
  pixels and transparency before metadata-free re-encoding and SHA-256 storage.
- Materializes a fixed contained cache atomically and verifies written bytes;
  the selected source remains unchanged and its path is never persisted.
- Adds deterministic Default/Custom/Fallback, restart, corruption and reset
  contracts without changing any visible Settings control or renderer.
- Retains canonical website/app branding and accepted report/quote output until
  their separately recorded replacement increments pass runtime acceptance.
- Preserves the accepted v38 seed as an explicit migration fixture and promotes
  the validated v39 derivative after two disposable 409/409 PASS smokes.

## v57.0.5 - Public Website Experience and Canonical Branding

- Adds the accepted standalone printing-price workflow as a responsive
  `#calculator` portal tab without SQLite, Materials or website DATA coupling.
- Corrects total-material Qty, quote printing and 0-100 uptime normalization;
  owner calculation, PDF and usability review pass.
- Stages the canonical Labs header logo and favicon through exact Preview and
  Production plans, with responsive wrapped navigation and relative routes.
- Publishes the coordinated main page and noindex `/price` redirect after owner
  authorization; main, redirect, logo and favicon pass independent HTTPS checks.
- Owner visual/runtime acceptance and Full Data Verification pass 407/407 with
  release identity, calculator, branding and v57.0.5 closure gates PASS.

## v57.0.2 - Current Windows Installer and Demo Compatibility

- Gives the current schema-v38 application a new release identity and builds
  signed installer/portable Candidate bytes from one governed payload.
- Corrects restored public-demo Verification classification with one explicit
  AppMeta marker and the existing exact 12-check website exclusion allowlist.
- Produces immutable demo v56.0.6.1 without changing fictional identities,
  measurements, relationships or excluded private/operational domains.
- Clean-VM install, demo restore and Public Demo Verification pass 393/393
  applicable checks with 12 canonical-data N/A and zero mandatory N/A.

## v57.0.1 - Governed Public Demo Download and Lifecycle Guidance

- Adds a separate exact-one-ZIP public-demo deployment plan and guarded owner
  action without widening installer/portable or website allowlists.
- Activates the immutable versioned route before the stable download route,
  retaining remote backups and rolling back partial activation.
- Requires both public HTTPS downloads to reproduce the governed byte count
  and SHA-256 after FTPS activation.
- Adds root/package README and in-app Help instructions for guarded demo
  install and removal through verified pre-restore recovery.

## v56.0.6 - Governed Public Demo Dataset

- Records owner acceptance of privacy, usefulness, runtime, reports and the
  corrected 36-row Impact surface.
- Produces a four-file local governed package with SQLite, README, public
  manifest and checksums.
- Builds the ZIP twice with fixed entry timestamps and requires byte-identical
  output plus expanded allowlist/checksum/SQLite validation.
- Keeps Production, FTPS and stable-route activation separately unauthorized.

## v56.0.5.2 - Demo Impact Percentage Correction

- Restores only the 567 hash-pinned legacy Impact values that exceed the
  current 0-100 percentage contract.
- Applies one fail-closed decimal rule: 557 integer values ending in zero are
  divided by 100 and 10 integer values ending in five are divided by 10.
- Leaves all 151 already-valid Impact samples unchanged and requires all 718
  output values to remain within 0-100.
- Rebuilds byte-identical Debug/Release A/B artifacts with 36 Fully tested
  fictional materials and adds deterministic tester coverage.
- Owner runtime accepts all 36 Impact rows as normal.

## v56.0.5.1 - Demo Report Privacy and Pagination Correction

- Removes MaterialID from customer-facing Material Summary HTML/PDF and
  selected-material identity while retaining canonical internal metadata.
- Uses compact customer identity, four-row CSS-grid ledgers and repeating
  `@page` margins to prevent clipping or fragmented PDF rows.
- Adds Verification, disposable runtime and Help contracts for the privacy and
  pagination boundary.

## v56.0.5 - Disposable Runtime, Verification, Help and Reports

- Adds a bounded public-demo AutomationRunner scenario with restart, exact
  filter/AI/collection scope, local Material Summary export and source-seed
  immutability evidence.
- Adds `DEMO / DISPOSABLE` identity and Public Demo Verification: 391/391
  applicable PASS, 12 declared owner website-publication N/A and zero
  mandatory N/A.
- Keeps Production, FTPS, updates, CRUD, landed-cost, recovery and the
  canonical tester seed outside the demo scenario.

## v56.0.4.1 - Demo Coverage and Verification Parity Correction

- Derives Tensile, Impact, Stiffness and Tested status from valid current
  result inputs rather than row presence.
- Corrects optional pricing validation so blank currencies are valid when no
  price amount exists.
- Rebuilds byte-identical A/B artifacts with 9 Fully tested and 27 Partially
  tested fictional materials.

## v56.0.4 - Deterministic SQLite Builder and Privacy Gates

- Adds fresh-build `DemoDatasetTool build` generation with immutable,
  query-only source access and create-new contained outputs.
- Generates exact schema v38 with 25 tables, 17 indexes and 6 triggers.
- Rewrites 36 Materials into the accepted fictional identity graph and retains
  only approved tensile, impact and stiffness measurements.
- Recomputes tensile results and derives app-parity status, category,
  SortOrder, SourcePriority, display name and MaterialKey.
- Keeps 17 operational/private domains empty, public flags false, notes/URLs/
  prices absent, and `sqlite_sequence` empty.
- Requires A/B byte equality, per-table counts/hashes, aggregate logical
  equality, integrity/FK/schema/relationship/privacy gates and unchanged source.
- Independently reloads source/contracts for A and B, checks all 36 recomputed
  tensile results against accepted app-calculated rows and uses typed,
  primary-key-ordered table hashing.
- A second Release process reproduces both outputs; all four generated SQLite
  files are byte-identical.
- Release candidate SQLite SHA-256 is
  `8D68E8B8E03F5714565D1258EB9D79D9BBDD851D4E8A5FB8B4A10ED024C082D9`.
- AutomationRunner and Help remain owned by v56.0.5 runtime acceptance.
- The original v56.0.4 bytes were superseded by the bounded v56.0.4.1
  coverage-parity correction before runtime acceptance.

## v56.0.3 - Fictional Identity and Transformation

- Adds a public-safe 36-row transformation spec with fictional Manufacturer,
  Product Line, Marketing Name, Color and Variant values.
- Retains only approved generic Base Material and `CF`/`GF` taxonomy.
- Derives stable integer IDs, display names, MaterialKeys and fixed timestamps
  from one immutable identity graph.
- Adds deterministic validation against the pinned private allowlist without
  emitting source IDs, labels or paths.
- Requires approval/bijection, exact partitions, NFC/trim canonicalization,
  unique derived identity and one Manufacturer parent per Product Line.
- Two final Release validations are byte-identical with logical manifest
  SHA-256
  `82C62984153513CD78797FDBE71839BE4B4F4E805F009234105CF5A3EE30F621`.
- Final Debug/Release, documentation, Help coverage, roadmap-length and
  read-only NuGet vulnerability gates pass.
- No SQLite is generated. SortOrder/SourcePriority app parity is deferred to
  v56.0.4; Full Data Verification/runtime remain owned by v56.0.5.
- Owner accepted the fictional identity and transformation contract; v56.0.3
  is complete and v56.0.4 is current.

## v56.0.2 - Read-only Input Inspection

- Adds a separate explicit-path `DemoDatasetTool` with no WPF/profile,
  migration, generation, Production or FTPS ownership.
- Opens only immutable/read-only/query-only SQLite and binds the approved
  private registry, source SHA-256, schema v38 and exact schema-object hash.
- Validates integrity, foreign keys, 36-Material dependency closure and
  measurement coverage.
- Emits a deterministic counts/hashes/failure-codes-only dry-run manifest with
  no source paths, raw MaterialIDs or private product identities.
- Debug/Release builds and self-test pass. Two Release manifests are
  byte-identical; disposable schema/source drift fixtures fail closed.
- AutomationRunner and in-app Help are unchanged because runtime demo
  acceptance remains owned by v56.0.5.
- Owner accepts the hardened deterministic inspector, privacy-safe manifest
  and fail-closed source, registry and schema drift evidence. v56.0.2 is
  complete.

## v55.0.6 - Operational Safety and Disposable Hygiene

- v55.0.5.1 unifies Material and Base Material deletion on one Windows-like
  safe-delete dialog after owner feedback exposed blocked Escape/window close
  and inconsistent appearance.
- No is focused/default; Enter, Escape and close cancel. Only explicit Yes
  reaches either mutation path.
- Owner runtime accepts both dialog workflows, consistent appearance and Full
  Data Verification PASS. v55.0.6 is canonical and parent v55 is complete.
- Final profile `20260728135719-4ac326ab` passes 403/403 with exact
  database/business-state equality.
- Adds a named Yes/No Base Material delete warning with No as the explicit
  default and no mutation for any non-Yes response.
- Uses one transactional BaseMaterialID delete with referenced-row protection
  and canonical reload containment after an unexpected view-refresh failure.
- Adds runner-owned cleanup inventory with latest-PASS-per-scenario, FAIL,
  aborted, malformed and explicit-pin retention.
- Keeps cleanup dry-run by default; apply requires an exact reviewed plan hash,
  full-tree drift checks, reparse/path containment and same-root quarantine.
- Adds disposable SQLite and synthetic cleanup contract probes plus synchronized
  Help and read-only Diagnostics ownership. Schema remains v38.
- Release smoke `20260728132054-713375ea` passes 402/402 with exact state.
- CRUD `20260728132200-3f006c6b` passes restart and exact business-state
  recovery. Final reviewed cleanup dry-run retains four and removes zero.
- Owner dialog/runtime acceptance remains pending.

## v54.0.6 - Materials Scope and Collection Workflow

- Owner accepts six-facet mouse/keyboard interaction, wrapping, restart,
  empty-result behavior, collection parity, local previews and Verification.
- Retires the hidden scalar Manufacturer, Base Material and Reinforcement
  ComboBoxes plus their obsolete matcher after replacement acceptance.
- Moves unlinked Manufacturer/Base Material Verification to stable facet keys.
- Final Debug/Release builds pass with zero warnings/errors. Profile
  `20260728124401-5f1d1f99` passes 400/400 with exact database/business-state
  equality; v54.0.6 is canonical and parent v54 is complete.

## v54.0.5 - Materials Multi-select and Exact Scope Candidate

- Adds no-modifier multi-select for Manufacturer, Base Material, Variant /
  Finish, Reinforcement, Color and Product Line.
- Uses OR within each facet and AND across facets, Search, Category and Test
  status, with visible selections/counts and per-filter/global Clear.
- Persists exact profile-local Search and facet selections without changing
  canonical SQLite data; unavailable saved selections remain clearable.
- Preserves archived Materials in manager scope and excludes them from the
  canonical active visible scope used by AI, collections and visible reports.
- Adds deterministic visible MaterialID set hashing, exact collection snapshot
  hashes and active/archived/missing collection diagnostics.
- Makes OpenAI 40, local brief 60 and Material Intelligence 250 limits honest
  through explicit source, processed and omitted counts.
- Keeps website DATA candidates and opted-in public publication scope
  independent from Materials filters.
- Adds Help, AutomationIds, AutomationRunner discovery and Full Data
  Verification contracts.
- Disposable Release smoke `20260728122340-f5ff3f77` passes 399/399 with exact
  database and normalized business-state equality. Runtime acceptance remains
  pending.

## v53.0.5 - Post-v50 Help Reconciliation

- Audits every user-visible v51-v53 change against current Help, source
  controls, runtime surfaces and the machine-checkable coverage ledger.
- Formally records v51 runtime-profile and Verification classification
  ownership that was already explained in Help but absent from the registry.
- Correctly assigns the two visible v53 Draft landed-cost controls and six
  disposable-only lifecycle controls to their actual increments.
- Expands Inventory Help with the retained invoice/landed currency, rate,
  observation/fetch and calculation provenance boundary.
- Updates the exact XAML inventory from 656 to 664 candidates and reconciles
  the ledger with current control counts.
- Adds deterministic post-v50 markers and a Full Data Verification gate.
- No schema, database, business-logic or visible-control change; schema
  remains v38.
- Debug/Release and static/documentation/security gates pass. Disposable smoke
  `20260727234421-49e325d1` passes 393/393 with exact database-state equality.
- Owner accepts Help search/navigation/readability and Full Data Verification
  PASS. v53.0.5 is canonical and parent v53 is complete.

## v53.0.4.4 - Diagnostics, Help and Final Acceptance

- Separates current, legacy, other-versioned and uncalculated/unversioned
  landed-cost snapshot counts in System Diagnostics.
- Keeps diagnostic evidence aggregate-only; no order, supplier, Material,
  credential or raw provenance values are added.
- States that Diagnostics never executes schema migration or Excel recovery.
- Adds calculation UTC/version provenance and diagnostic aggregate ownership
  to current in-application Help.
- Extends smoke and Full Data Verification with exact read-only markers.
- Keeps historical Verification gates valid after later release increments.
- Restores three optional Inventory provenance fields from the exact retained
  baseline after authorized CRUD cleanup, preventing `NULL`/empty drift.
- Preserves four-part versions in disposable guarded-updater fixtures.
- No schema or visible-control change; schema remains v38.
- Final smoke passes 392/392; landed-cost, migration, recovery, Clean, Reports,
  corrected CRUD and corrected updater disposable scenarios pass.
- Static/security gates pass. Owner accepts aggregate Diagnostics, Help
  search/readability, unchanged canonical data and Verification 392/392.
- v53.0.4.4 is canonical; mandatory v53.0.5 remains before parent closure.

## v53.0.4.3 - Migration, Recovery and Historical Stability

- Adds a read-only schema-v37 startup-migration AutomationRunner scenario.
- Requires schema v38 and exact equality for every shared historical column.
- SHA-256 guards the preserved source fixture against mutation.
- Extends governed Excel recovery with an exact disposable calculated v53
  Purchase Order, Material and Inventory lifecycle.
- Mutates only authorized recovery records, then requires exact whole-table
  restoration for Purchase Orders, lines, Inventory, Materials, Usage and
  Quotes.
- Requires exact cleanup, restart absence and baseline business-state equality.
- Migration `20260727224150-47f14b19` and recovery
  `20260727224236-eaa2bdb1` pass Verification 391/391.
- Final smoke `20260727224717-d81709b9` passes 391/391 with exact state.
- Owner accepts 200 intentional Materials, unchanged Purchase Orders/Inventory,
  zero automation residue and Full Data Verification 391/391.
- Schema remains v38; v53.0.4.3 is canonical.

## v53.0.4.2 - Disposable Landed-cost Lifecycle

- Adds a dedicated, default-off `landed-cost` AutomationRunner scenario.
- Uses exact disposable Purchase Order, Material and Inventory identities.
- Exercises default, cancellation, override, calculation, downstream and
  cleanup checkpoints across five controlled restarts.
- Reuses production snapshot, allocation, calculation-stamp, Material pricing
  and Inventory provenance helpers.
- Retains only secret-safe exact-ID, rate/provenance, checkpoint and hash
  evidence.
- Adds a deterministic lifecycle surface gate; schema remains v38.
- Replaces broad Inventory save/sync after the final-state gate exposed legacy
  normalization and historical derived-field drift.
- Release profile `20260727222431-7383588f` passes 390/390 and exact normalized
  business-state equality; owner runtime acceptance remains pending.
- Read-only smoke `20260727222716-fdeff6d3` passes 390/390 with exact state.
- Owner runtime accepts the intentional 200-Material dataset, zero automation
  residue and Full Data Verification PASS. v53.0.4.2 is canonical.

## v53.0.4.1 - Landed-cost Acceptance Contract and Automation Surface

- Adds default-off, exact-triplet disposable landed-cost authorization.
- Rejects unsafe, missing or duplicate PO/Material/Inventory identities.
- Keeps Clean Readiness and every existing scenario unauthorized.
- Defines secret-safe landed-cost evidence fields without supplier, notes,
  credentials, payloads or owner paths.
- Adds stable AutomationIds for the real Purchase Order lifecycle controls,
  lines grid and validation result.
- Extends read-only smoke discovery without invoking Purchase Order mutation.
- Adds aggregate diagnostics and a deterministic authorization/control gate.
- Debug/Release, documentation/static and NuGet gates pass. Disposable Release
  smoke `20260727215805-25c18520` passes 389/389 with exact state equality.
- Owner runtime accepts the unchanged Purchase Orders surface and secret-safe
  diagnostics on 2026-07-27. v53.0.4.1 is canonical.
- No schema change; the mutating lifecycle remains owned by v53.0.4.2.

## v53.0.3 - Cross-currency Landed-cost Calculation

- Keeps invoice inputs and allocated components in invoice currency.
- Converts only accepted Landed line/unit/kg outputs using the saved cross-rate.
- Computes on temporary results so validation failure cannot erase saved values.
- Stamps a one-time UTC/version snapshot and blocks later recalculation.
- Separates invoice and landed values in Material and new Inventory handoffs.
- Copies full landed-rate provenance into newly created Inventory spools.
- Updates purchasing reports to use saved landed-currency-to-ISK derivation.
- Adds Help, diagnostics and deterministic Verification coverage.
- Corrects the prior per-kg formula so total line weight includes quantity once.
- Prevents calculated financial cells from entering edit mode, avoiding a WPF
  edit-transaction crash after PropertyChanged updated a locked row.
- Makes the OpenAI timeout/cancellation Verification deterministic without an
  intentional TaskCanceledException under Visual Studio.
- Retains standard DataGrid currency commit behavior after owner accepted the
  required Enter/focus-change as minor deferred UI friction; experimental
  immediate-event adapters were removed.
- Adds the omitted ECB EUR base leg and refreshes missing or older-than-24-hour
  cache opportunistically when New Order is explicitly requested.
- Disposable Release smoke `20260727214133-34260e52` passes 388/388 with exact
  database and business-state equality.
- Owner runtime acceptance and Full Data Verification 388/388 pass. Standard
  DataGrid currency commit after Enter/focus-change remains accepted minor
  deferred UI friction.

## v53.0.2 - Landed-cost Currency Default and Draft Override

- Adds the governed Purchasing Settings default for newly created Drafts only.
- Adds a reviewed, default-No Draft override with rate direction and provenance.
- Uses same-catalog ECB cross-rates or two positive manual ISK reference legs.
- Locks legacy, calculated and non-Draft orders without rewriting saved data.
- Adds safe diagnostics, searchable Help, AutomationIds, Verification and smoke
  coverage for the new contract.
- Defers all monetary cross-currency calculation to v53.0.3.
- Corrects the Settings value to an exact governed currency dropdown.
- Restricts legacy backfill to pre-v38 migration and repairs only affected
  uncalculated v53 Draft markers so override eligibility survives restart.
- Disposable Release smoke `20260727200102-a16f943f` passes 387/387 with exact
  database and business-state equality.
- Owner runtime re-acceptance confirms the governed dropdown, Draft override,
  restart persistence and Full Data Verification 387/387.
- v53.0.2 is canonical and runtime accepted; v53.0.3 becomes current.

## v53.0.1 - Governed Landed-cost Currency Contract and Additive Schema

- Defines invoice values and charges as invoice-currency inputs and a separate
  landed-result currency with an explicit conversion direction.
- Adds schema v38 Purchase Order and Inventory landed-currency, rate,
  provenance and calculation snapshot fields.
- Backfills legacy rows with their existing currency, a 1:1 rate and explicit
  legacy provenance without changing any stored monetary value.
- Extends Full Verification with isolated v37-to-v38 exact-value migration and
  Excel recovery column ownership.
- Replaces stale current-schema verification literals with the central
  `BuildInfo.CurrentDatabaseSchema` contract.
- Debug/Release, documentation, Help coverage and NuGet vulnerability gates
  pass.
- Disposable Release smoke `20260727190229-ad32a552` passes 386/386 with exact
  database and business-state equality.
- Candidate awaits owner runtime acceptance; Settings and calculation workflow
  remain in v53.0.2-v53.0.3.
- Owner runtime acceptance passes. Its two test orders had no items; populated
  monetary migration remains covered by the deterministic exact-value fixture.
- Promotes the validated schema-v38 canonical seed and retains the prior
  schema-v37 seed as an explicit migration fixture.
- Canonical-seed Release smoke `20260727192919-e558dc25` repeats 386/386 with
  exact database and business-state equality.

## v52.3.3 - Bounded Owner Live Evaluation and Closure

- Completes the five-call owner evaluation with four PASS and one strict
  grounding/no-invention failure.
- Proves exact-request repeat stability with the same SHA-256 and materially
  consistent advisory boundaries.
- Reconciles current project Usage at seven requests, 13,461 tokens and
  USD 0.37.
- Retains `gpt-5.6-sol` as Provisional rather than pinned.
- Makes no runtime, schema, Help or deterministic automation change.
- Removes one tester nullable warning after an existing mandatory UI guard;
  behavior and authorization remain unchanged.
- Debug and isolated Release builds pass with zero warnings/errors.
- Disposable smoke `20260727182043-ab84a0eb` passes 385/385 with exact logical
  and business-state equality and no live network action.
- Closes parent v52 with the accepted read-only pilot and offline fallback.

## v52.3.2 - OpenAI Operational Evidence and Failure Harness

- Constrains structured `evidenceMaterialIds` to an exact enum of outbound
  MaterialIDs while retaining parser-side unknown-ID rejection.
- Corrects insufficient reasoning/output budgeting for the 40-material GPT-5.6
  request with explicit low effort and a 4,000-token output budget.
- Safely classifies incomplete/token-limit and other validation failures and
  captures returned usage without retaining raw provider content.
- Owner live retest completes the 40-material request in 34.7 seconds with
  secret-safe token, timing, request-ID and completed-outcome evidence.
- Corrects the state-sensitive Verification assertion: Copy Operational
  Evidence is disabled without a live attempt and enabled when safe evidence
  exists in memory.
- Adds secret-safe in-memory evidence for outcome, UTC timing, model,
  prompt/schema versions, request hash, material count, tokens and request IDs.
- Adds explicit Copy Operational Evidence; it remains disabled before a live
  attempt and excludes raw payload/response, secrets and material identity.
- Keeps cost unavailable until dated official pricing or Usage/Costs evidence
  is reviewed.
- Blocks Save Session when the current output is an exact outbound payload
  preview, including defense-in-depth raw-request fingerprints.
- Distinguishes completed, cancelled, timed-out, API, validation and transport
  outcomes without exposing raw provider bodies.
- Adds scripted no-network success, safe error, timeout and parser-failure
  Verification plus runtime preview-persistence automation.
- Owner live generation, secret-safe evidence, validated advisory Save Session
  and Full Data Verification 385/385 pass on 2026-07-27.
- Schema remains v37; v52.3.2 is canonical and runtime accepted.

## v52.2.0 - Read-only OpenAI Responses Pilot

- Adds an exact no-network outbound payload preview with SHA-256 evidence.
- Limits outbound material data to eight catalog/identity fields and forty
  canonical visible MaterialIDs.
- Excludes purchasing, Inventory, Usage, Quotes, costs, URLs, paths,
  credentials, internal notes and raw measurements.
- Requires a second full-payload review and unchecked one-time consent.
- Uses Responses API with `store=false`, no tools/files/web search and strict
  Structured Outputs.
- Adds a unique client request ID, 60-second bound and explicit cancellation.
- Rejects responses that cite any unknown evidence MaterialID.
- Keeps output advisory and unsaved until Save Session is explicitly invoked.
- Extends deterministic preview, Verification, Help and secret/data-boundary
  coverage without allowing automation to issue a live request.
- Release smoke passes 384/384; Clean passes 284/284 plus 100 N/A. Both retain
  exact business-state equality.
- Schema remains v37; owner runtime and bounded live acceptance pass on
  2026-07-27.

## v52.1.0 - Optional AI Provider Foundation

- Records the owner-accepted v52.0 provider, payload, retention and failure
  contract before implementation.
- Adds replaceable local, OpenAI-foundation and deterministic fake providers.
- Keeps local deterministic behavior as the default and offline-safe path.
- Stores provider and explicit model preferences outside SQLite.
- Adds masked Save/Replace/Delete controls whose secret owner is Windows
  Credential Manager.
- Adds a local-only provider foundation test; it performs no network request
  and sends no application data.
- Forces disposable automation to the fake provider with owner credentials
  inaccessible.
- Extends Diagnostics, Verification and deterministic tester evidence without
  recording credential values, Authorization headers or outbound payloads.
- Release smoke passes 383/383 with exact business state; Clean passes 283/283
  applicable plus 100 N/A and a controlled restart.
- Debug/Release, Help/release audits and the read-only NuGet vulnerability
  scan pass.
- Corrects an owner-reported Settings Grid overlap by giving the optional
  provider panel its own Auto-sized row.
- Post-correction Release smoke passes 383/383 with exact business-state
  equality.
- Schema remains v37; owner runtime acceptance passes on 2026-07-27.

## v51.4.0 - Profile Reconciliation

- Prevents disposable/Clean startup and Diagnostics from inspecting owner
  LocalApplicationData update-transaction history.
- Extends the runtime descriptor with credential, update-transaction, evidence
  and cleanup ownership.
- Retires caller-free `AutomationRuntimeProfile.VisibleIdentity` and the
  generic `DemandNetworkAndProductionBlocked` adapter after v51.1-v51.3
  replacement paths received runtime acceptance.
- Retains manifest validation and scenario-specific report, CRUD, recovery and
  updater authorization guards.
- Extends Diagnostics/tester evidence to require inaccessible owner
  credentials and zero owner update transactions in disposable profiles.
- Clean Debug profile `20260727150741-e127db3c` passes 282/282 applicable plus
  100 N/A with zero mandatory N/A and all 17 mandatory-evidence checks.
- Release Clean `20260727150915-c3619774` passes 282/282 plus 100 N/A.
- Populated Smoke `20260727150947-13052381`, Reports
  `20260727151027-2bcf3bb2`, CRUD `20260727151210-ced8e3ea`, Recovery
  `20260727151328-6e7fd208` and Updater `20260727151426-82bbb19b` pass 382/382
  with zero N/A and exact state. Updater proves commit and rollback paths.
- Owner Production, Diagnostics, Verification 382/382 and Clean runtime
  acceptance pass on 2026-07-27. v51.4.0 and parent v51 are canonical; schema
  remains v37 and v52.0 research is current.

## v51.3.0 - Verification Classification

- Separates runtime profile identity/capabilities from the Full Data
  Verification or Application Readiness data profile in Verification output.
- Classifies every check as Mandatory or CanonicalDataDependent and exports
  the complete matrix in automation JSON.
- Flags 16 runtime, path, recovery, updater, deployment and diagnostic/support
  checks as mandatory evidence in every profile.
- Removes free-form detail text as an N/A authority; only governed check
  names/families can become N/A without canonical Materials.
- Extends the tester to reject mandatory N/A, mandatory-evidence failures,
  unclassified N/A and populated runs containing any N/A.
- Clean Debug profile `20260727145307-ec78b262` passes 281/281 applicable,
  100 CanonicalDataDependent N/A and zero mandatory N/A/failures.
- Clean Release profile `20260727145433-df2701f4` repeats 281/281 plus 100
  classified N/A; populated Release `20260727145601-56734ac4` passes 381/381
  with zero N/A. Both retain exact business-state equality.
- Owner Production and Clean runtime acceptance pass without visible errors on
  2026-07-27. v51.3.0 is canonical; schema remains v37 and v51.4 is current.

## v51.2.0 - Clean Readiness Profile

- Adds the explicit `clean-readiness` manifest purpose and visible
  `CLEAN / READINESS` runtime identity.
- Creates the clean database from no seed and confines database, preferences,
  output and evidence to the disposable manifest root.
- Rejects every mutating scenario authorization in a Clean Readiness manifest;
  Production, FTPS and updates remain hard-blocked.
- Extends deterministic automation with seedless first-start, zero canonical
  Materials, Application Readiness evidence and controlled restart checks.
- Classifies ten exact recovery/reporting composite gates as legitimate
  zero-data N/A without weakening release, identity or security failures.
- Profile `20260727143116-3138cb93` passes 280 mandatory checks, zero FAIL and
  100 explicit N/A checks with exact post-initialization state equality.
- Release clean profile `20260727143346-142a5972` repeats 280/280 applicable
  and 100 N/A; populated Release smoke `20260727143423-7961372f` passes Full
  Data Verification 380/380 with exact state recovery.
- Debug/Release app and tester builds, Help/document audits and the read-only
  NuGet vulnerability scan pass. Owner runtime acceptance remains pending;
  schema remains v37.
- Fixes an owner-observed UIA race where an anonymous transient WPF Help-menu
  popup could be mistaken for an unexpected dialog.
- Retries only a fully anonymous owned window for at most one second; any
  identified or persistent window remains blocked.
- Consecutive Clean Release profiles `20260727144106-e4feeaf6` and
  `20260727144139-15e29155` pass, followed by populated Release profile
  `20260727144213-6e88b752` at 380/380 with exact state.
- Owner Clean rerun completes without unexpected dialogs or PowerShell errors;
  v51.2.0 is canonical and runtime accepted on 2026-07-27. Schema remains v37
  and v51.3 is current.

## v51.1.0 - Runtime Profile Foundation

- Records v51.0 research and the authoritative v51.1-v51.4 delivery sequence
  before implementation.
- Defines one runtime descriptor for implicit Owner Production and the existing
  manifest-governed Disposable Verification runtime.
- Shows `OWNER / PRODUCTION` or `VERIFICATION / DISPOSABLE` in the main header
  with effective owner-database, Production/FTPS and update capabilities.
- Adds profile kind, ID, actual database path, preferences/output ownership and
  capability evidence to Verification, System Diagnostics and tester JSON.
- Preserves the existing automation marker name, path containment, executable
  SHA-256, scenario authorizations and hard Production/FTPS/update locks.
- Updates Help and its zero-gap inventory for the renamed runtime identity
  field; deterministic smoke verifies the Help boundary and diagnostics.
- Debug/Release app and tester builds pass with zero warnings/errors.
- Disposable profile `20260727141117-d8438ac6` passes Full Data Verification
  379/379 with exact logical/business-state equality.
- Owner Verification and Diagnostics confirm `OWNER / PRODUCTION`, the canonical
  database path and allowed governed capabilities.
- Owner runtime acceptance and Full Data Verification 379/379 pass on
  2026-07-27; schema remains v37 and v51.2 is current.

## v50.4.4 - Help Zero-gap Final Acceptance

- Replaces the long flat Help contents list with an expandable category/topic
  tree while retaining the accepted two-pane Help presentation.
- Whole-catalog search shows only matching categories, expands them and selects
  the highest-ranked topic; title/summary/body highlighting and jump behavior
  remain unchanged.
- Contextual Help/F1 clears search, expands the owning category and selects the
  exact requested topic.
- Adds stable category/topic AutomationIds and deterministic Tree/TreeItem
  runtime acceptance without invoking mutating actions.
- The authoritative inventory has 0 planned rows across 645 XAML candidates,
  six custom registries and eight runtime surfaces.
- Debug/Release app and tester builds pass with zero warnings/errors.
- Disposable profile `20260727134442-edf82227` passes Full Data Verification
  378/378 with exact logical/business-state equality.
- Final owner tree/readability and zero-gap acceptance passes on 2026-07-27.
- v50.4.4 and parent v50 are canonical; schema remains v37 and v51.0 research is current.

## v50.4.3 - Output and Runtime Control Help

- Adds five detailed searchable control/field topics for Reports, Website
  Export, AI Assistant, YouTube Research, application menus and runtime windows.
- Covers all 156 v50.4.3 XAML candidates and routes the eight declared runtime
  surfaces to exact Help destinations or an explicit unsupported-user boundary.
- Separates local report generation, Website Preview, local Production, FTPS
  Test/Production and live Website restore into distinct contracts.
- Documents transient credentials, confirmations, retained evidence and the
  read-only versus mutating boundaries for recovery, diagnostics and updates.
- Records that AI output is local/deterministic, YouTube actions are
  clipboard-only and hidden automation shell controls are not owner-facing UI.
- Adds deterministic Verification depth/marker checks and five safe tester
  searches without invoking Production, FTPS, restore, update or recalculation.
- Debug/Release app and tester builds pass with zero warnings/errors.
- Disposable profile `20260727132731-ea4e1d20` passes Full Data Verification
  377/377 with exact logical/business-state equality.
- Owner runtime/readability acceptance passes on 2026-07-27.
- v50.4.3 is canonical; schema remains v37 and parent v50 continues at v50.4.4.

## v50.4.2 - Engineering Control and Field Help

- Adds four detailed searchable control/field topics for native Measurements,
  Experimental Testing, interactive Material Detail and global Analysis.
- Covers 267 registered XAML candidates plus 108 owner-drawn native
  measurement columns.
- Explains raw versus calculated values, units/ranges, auto-save, selected-
  Series scope, baseline/history rules and read-only Results projections.
- Documents Analytics/Compare selection, editable local Video Planner fields,
  Recommendation handoff and read-only recommendation evidence.
- Documents Rankings, Category Rankings, Awards and Insights filters, defaults,
  CSV export and read-only output columns.
- Adds deterministic Verification depth/marker checks and four safe tester
  searches.
- Initial smoke exposed one superseded Rankings destination and one
  source-wrapping-sensitive Experimental marker; both are corrected.
- Debug/Release app and tester builds pass with zero warnings/errors.
- Disposable profile `20260727131457-dee03dd4` passes Full Data Verification
  376/376 with exact logical/business-state equality.
- Owner runtime/readability acceptance passes on 2026-07-27.
- v50.4.2 is canonical; schema remains v37 and parent v50 continues at v50.4.3.

## v50.4.1 - Data and Configuration Control Help

- Adds nine detailed searchable control/field topics for Materials,
  Manufacturers, Purchase Orders, Inventory, Usage, Printers, Print Job
  Quotes, Base Materials and Settings.
- Explains individual actions, selectors, editable/read-only columns, units,
  validation, save timing, destructive boundaries and historical stability.
- Documents all 52 Fast Materials columns plus Bulk Update scope, overwrite
  summary, disabled state, cancellation and normal validation/save behavior.
- Routes all 222 v50.4.1 XAML candidates and three custom column registries to
  exact control/field Help destinations.
- Adds deterministic Verification depth/marker checks and safe tester searches.
- Initial tester work exposed one ambiguous Settings query, one case-sensitive
  marker and one stale InformationalVersion; all three are corrected.
- Debug/Release app and tester builds pass with zero warnings/errors.
- Disposable profile `20260727125607-36733e81` passes Full Data Verification
  375/375 with exact logical/business-state equality.
- Owner runtime/readability acceptance passes on 2026-07-27.
- v50.4.1 is canonical; schema remains v37 and parent v50 continues at v50.4.2.

## v50.3.0 - Safety and Recovery Help

- Adds 18 substantive Help destinations for File/storage, Recovery,
  Verification, Diagnostics, updates, application/Website publishing safety
  and symptom-led troubleshooting.
- Separates read-only refresh/integrity/report actions from mutating
  recalculation, restore, storage, update and live publishing actions.
- Documents default-No guarded updates, interrupted recovery, rollback evidence
  and the rule that SQLite is never automatically restored.
- Adds stable menu/runtime AutomationIds for read-only support inspection.
- Smoke opens and inspects Recovery, Diagnostics and Verification without
  invoking restore, recalculation, update, Production or FTPS.
- Initial smoke exposed System Diagnostics window ID bound to Verification;
  the stable ID now belongs to the correct runtime-built window.
- Profile `20260727120029-14c0556f` passes Full Data Verification 374/374 with
  exact logical/business-state equality.
- Owner runtime/safety acceptance passes on 2026-07-27.
- Schema remains v37; parent v50 continues at mandatory v50.4.

## v50.2.4 - Contextual Help Coverage

- Adds unique stable AutomationIds to all 22 top-level and 16 nested tabs.
- Makes F1 and the new Help for Current View menu action resolve the selected
  Experimental or Material Detail nested view in the one central Help window.
- Keeps Documentation as the whole-system Start-to-finish entry point.
- Adds the four planned Experimental editor/results destinations plus Tools
  validation and Help-menu references.
- Replaces the disabled Website Export Preview dead-end with read-only
  navigation to the supported Website Export tab.
- Extends smoke with exact 22/22 top-level and 16/16 nested navigation evidence,
  representative contextual-link checks and unexpected-dialog/state guards.
- Disposable profile `20260727113500-3bc427ca` passes Full Data Verification
  373/373 with exact logical/business-state equality.
- Owner runtime/UI acceptance passes on 2026-07-27; parent v50.2 is complete.
- Schema remains v37; parent v50 continues at v50.3.

## v50.2.3 - Output and Tool Reference

- Adds 34 stable searchable destinations for Reports/PDF, Website Export,
  AI Assistant, YouTube Research and packaged Whitepaper/Changelog/About help.
- Expands every destination from the initial structural draft into
  multi-paragraph control, scope, write-boundary, failure and evidence guidance
  after owner review found the first leaf texts too placeholder-like.
- Separates local preview/build actions from guarded Production and FTPS.
- Documents scope, template, credential, allowlist, evidence, clipboard and
  local-planning boundaries without changing output behavior.
- Corrects stale Reports import and first-production-report UI guidance.
- Adds exact IDs/mappings, minimum substantive-content rules and
  local-versus-publish safety markers to Verification and disposable smoke.
- Aligns the accepted wrapping probe with the new direct Report scope leaf.
- Disposable smoke `20260727110155-90afdea3` passes Full Data Verification
  372/372 with exact logical/business-state equality.
- Expanded-content smoke `20260727111924-0056eda1` supersedes that evidence and
  passes the deeper contract, 372/372 and exact state equality.
- Owner runtime/content acceptance passes on 2026-07-27.
- Schema remains v37; parent v50 continues at v50.2.4.

## v50.2.2 - Testing and Analysis Reference

- Adds 22 stable searchable Help destinations for native measurements,
  Experimental Series/Runs/editors/results, Material Detail and global analysis.
- Documents raw versus calculated fields, input ranges, Settings ownership,
  auto-save, validation, baseline/history scope and read-only projections.
- Preserves Rankings Top 25 and Category Rankings 10-row defaults explicitly.
- Corrects stale Material Detail Notes, Rankings, Category Rankings and Awards
  runtime guidance without changing calculations or persistence.
- Extends Full Data Verification and disposable smoke with exact section,
  mapping, scope, lifecycle and stale-guidance checks.
- Disposable smoke `20260727103712-93b32f7b` passes Full Data Verification
  371/371 with exact logical/business-state equality.
- Owner review shortens the three Experimental result-view titles to directly
  searchable Dashboard, Table and Charts names and lists them in Series Help.
- Search now ranks title matches before summary, category and body matches, so
  a named reference opens before an overview that merely mentions it.
- Correction profile `20260727104534-dc519c51` passes Full Data Verification
  371/371 with exact logical/business-state equality.
- Owner review replaces the `immutable usage events` summary with accepted
  events and append-only correction terminology; ledger behavior is unchanged.
- Help > Documentation now always opens the whole-system Start-to-finish
  overview; F1 remains contextual to the active top-level tab.
- Correction profile `20260727105308-cc3ce0b1` passes Full Data Verification
  371/371 with exact logical/business-state equality.
- Schema remains v37. Owner accepted all references, corrected terminology,
  direct Experimental discovery, title-first search relevance and the
  whole-system Help menu overview. v50.2.2 is canonical; parent v50 continues
  at v50.2.3.

## v50.2.1 - Data, Cost and Configuration Reference

- Replaces three coarse Help topics with nine stable searchable references for
  Materials, Manufacturers, Purchase Orders, Inventory, Usage, Printers, Print
  Job Quotes, Base Materials and Settings Manager.
- Documents every visible command, editable/read-only field group, filter,
  validation state, persistence boundary and cross-tab handoff in this scope.
- Makes auto-save, explicit Save, calculated persistence and non-mutating
  layout/backup actions distinct.
- Preserves the governed prospective boundary: ECB and Settings may inform new
  work, but existing saved evidence is not automatically recalculated.
- Describes Quotes as saved read-only history with explicit deletion, not as
  immutable history.
- Corrects stale Settings and Printer lifecycle guidance without changing their
  runtime behavior.
- Adds exact tab-to-section mappings, required content markers and deterministic
  Help searches to Full Data Verification and the disposable smoke scenario.
- Disposable smoke `20260727101000-dddd3159` passes Full Data Verification
  370/370 with exact logical/business-state equality.
- Quote-terminology correction smoke `20260727101828-1f53f4e1` also passes
  370/370 with exact logical/business-state equality.
- Extends highlighting from body-only text to visible category, title and
  summary text; hidden keyword-only hits no longer produce unhighlightable
  results.
- Corrects Start-to-finish step 6 from `immutable purchase snapshot` to
  `retained purchase evidence`.
- Highlight correction smoke `20260727102551-3b35ebbc` passes 370/370 with
  exact logical/business-state equality.
- Schema remains v37. Owner accepted all nine references, corrected Quote and
  purchase terminology, wrapping, and search highlighting in headers and body.
  v50.2.1 is canonical; parent v50 continues at v50.2.2.

## v50.1.0 - Start-to-finish Workflow Guide

- Expands central Help into a thirteen-stage owner workflow from Purchase Order
  creation through receiving, Inventory, Materials, measurements, engineering
  review, reports, Website Preview, Verification and guarded publishing.
- Corrects Purchase auto-save and separates `Receive / Reconcile` from the
  Inventory-creating `Create Materials + Received Spools` action.
- Documents `Calculate Landed Costs` as a validating persistence boundary and
  preserves saved rate, Inventory, Usage and quote history.
- Corrects native measurement guidance: Materials filters define visible
  MaterialID rows; valid raw edits calculate and auto-save without a manual
  Recalculate step.
- Separates optional Experimental Series/Runs from native measurements and
  records immediate readiness-confirmed Website persistence.
- Distinguishes main Website DATA scope from public-report and public-test-detail
  permissions, plus report preview scope from public package actions.
- Documents Preview, Verification `READY FOR PUBLISH`, isolated Test, local
  Production generation and the second live FTPS confirmation.
- Corrects the Website Export safety panel to match active/non-archived DATA
  scope.
- Highlights every match inside the selected Help topic, scrolls the first
  match into view and normalizes source-only line breaks for natural wrapping.
- Removes a WPF selection-refresh race by rendering the first filtered topic
  directly on every Search/Clear change instead of relying on SelectionChanged.
- Extends smoke and Verification with deterministic start-to-finish handoff
  checks.
- Debug/Release, documentation audit, vulnerability scan and disposable smoke
  pass Full Data Verification 370/370 with exact business-state equality.
- Schema remains v37. Owner accepted the full workflow, corrected wrapping,
  highlighted search/jump and immediate Search/Clear refresh; v50.1.0 is
  canonical.

## v50.0.0 - Comprehensive User Help

- Replaces the obsolete modal raw-document viewer as the primary Documentation
  entry with one reusable non-modal central Help window.
- Adds offline full-text topic search and contextual F1 navigation based on the
  active top-level tab.
- Documents the complete purchase, inventory, material, measurement, analysis,
  report, website publishing, Verification and recovery workflow.
- Preserves immutable history explicitly: ECB refresh can prefill only new
  unsaved purchases and never recalculates saved purchases, inventory lots,
  material costs or quotes.
- Keeps Production/FTPS default-No and recovery/owner-database boundaries
  explicit.
- Adds deterministic UI Automation and Full Data Verification contracts for
  Help opening, search, unique content and contextual mappings.
- Corrects owner-runtime contents-list clipping by stretching each topic to the
  visible column, disabling horizontal scrolling and wrapping all topic text.
- Debug/Release, documentation audit, read-only NuGet vulnerability scan,
  disposable smoke and Full Data Verification 370/370 pass.
- Schema remains v37. Owner runtime and final visual acceptance pass;
  v50.0.0 is canonical.

## v49.0.0 - Experimental Workflow Integrity

- Aligns signed-package generation, independent verification and application
  startup on the governed schema-v29 through schema-v37 update range so the
  accepted v49 release can follow the guarded Production publish workflow.
- Publishes the runtime-accepted installer, portable ZIP and signed update feed
  in governed order; independent remote downloads match Production SHA-256.
- Makes active Runs the default canonical Results, Analytics, Dashboard and
  Charts comparison scope, matching governed website publication.
- Adds explicit `Include inactive history` review without deleting or changing
  retained Runs.
- Resets duplicated Runs to Planned, non-baseline and without a measured date.
- Replaces free-text Run status editing with governed lifecycle choices while
  preserving existing historical values.
- Adds publication readiness for active-run count, completeness, baseline,
  high CV and contradictory Completed status.
- Requires explicit owner confirmation before an incomplete Series remains
  selected for website output.
- Replaces three destructive Experimental save transactions with one atomic,
  targeted UPSERT/snapshot synchronization and guarded UsageEvent references.
- Adds baseline ownership, workflow-integrity and release Verification gates.
- Extends diagnostics and smoke navigation with Experimental counts, readiness
  and inactive-history controls.
- Corrects owner-runtime findings: Series `Active only` now starts checked,
  Results history scope is labeled explicitly and Website readiness appears on
  the first checkbox click instead of after leaving the cell.
- Adds a deterministic default-No publication-decision gate.
- Debug/Release, documentation/security gates and disposable smoke pass Full
  Data Verification 368/368 with exact logical/business-state preservation.
- Owner Verification
  `3DPIceland_FilamentDB_Verification_20260726_220656.txt` passes 368/368 and
  accepts the corrected filter, Results scope and immediate Website prompt.
- Removes the retired v48 Experimental delete/reinsert persistence methods
  after the atomic replacement received runtime acceptance.
- Schema remains v37. Production, FTPS and owner-database automation remain
  blocked.

## v48.2.0 - Optional Official Exchange-rate Reference Catalog

- Selects the documented ECB SDMX HTTPS API and derives ISK cross-rates through
  the shared EUR reference observations.
- Adds schema v37 Purchase Order rate source, observation date and fetch-time
  provenance while preserving schema-v36 Excel recovery compatibility.
- Restricts ECB prefill to Purchase Orders created in the current session.
- Removes the legacy Settings live-sync that rewrote persisted Purchase Order
  exchange rates.
- Keeps ECB refresh out of Materials, Inventory, Printers, saved purchases and
  immutable quote snapshots.
- Uses a validated per-profile cache with bounded timeout, response-size limit,
  no redirects and manual governed Settings fallback.
- Adds offline-safe diagnostics, deterministic parser/immutability Verification
  and Purchase Orders smoke navigation without live-network automation.
- Automated gates and Full Data Verification 364/364 pass. Owner accepted live
  ECB retrieval, new-order prefill, offline behavior and historical-data
  immutability.
- Canonical tester seed is schema v37; the prior schema-v36 seed is retained as
  an explicit migration fixture.

## v48.1.2 - Print Job Quote Workflow

- Adds schema v36 with append-only immutable PrintJobQuotes snapshots.
- Supports exact MaterialID landed USD/kg or explicit manual cost/currency.
- Applies grams per part × quantity once and snapshots Printer, Settings, FX,
  component totals, margin, provenance and calculation version.
- Adds saved quote history, explicit owner deletion and customer-facing PDF
  export without internal JSON evidence.
- Separates print/post-processing, consulting and design/change labor minutes.
- Corrects comma-decimal parsing so a Printer buffer of `1,3` remains 1.3.
- Expands governed Excel recovery to 24 tables with exact v35 compatibility.
- Extends disposable CRUD automation with quote persistence, identity
  immutability and exact cleanup.
- Debug/Release and disposable CRUD/recovery automation pass; candidate Full
  Data Verification is 363/363.
- Owner accepted the final quote workflow and customer-safe Labs-branded PDF;
  Full Data Verification passes 363/363.

## v48.1.1 - Printer and Pricing Settings Foundation

- Adds schema v35 with canonical PrinterProfiles and exact governed recovery.
- Adds a Printers tab with stable IDs, CRUD/archive and editable cost inputs.
- Restricts printer currency selection to a governed Settings-backed dropdown.
- Adds seven SQLite-canonical Print Job Pricing defaults under Settings.
- Calculates deterministic capital, electricity and buffered ISK/hour rates.
- Extends disposable CRUD automation across restart and exact cleanup.
- Debug/Release and disposable CRUD/recovery automation pass; Verification is
  362/362 in the candidate profile.
- Quote creation and immutable snapshots remain v48.1.2.
- Owner accepted Printer CRUD, restart persistence, governed currency
  selection and rate refresh; Full Data Verification passes 362/362.
- Refreshes the canonical tester seed to validated schema v35 and retains the
  prior schema-v33 seed as an explicit migration fixture.

## v48.0.7 - Internal Usage Analytics

- Adds private selected-Material summary cards for effective events, immutable
  ledger rows, net grams, durations, counts and evidence coverage.
- Corrects projection semantics so reversed originals and reversal rows do not
  inflate effective-event or evidence counts.
- Keeps quantitative totals as append-only net projections and missing evidence
  as `Not recorded`.
- Extends disposable CRUD automation to prove 100 g/60 minutes before
  correction and 80 g/55 minutes after correction. Public outputs are unchanged.
- Owner accepted private analytics and visually confirmed no Usage fields in
  public report/website previews; Verification passes 361/361.

## v48.0.6 - Bounded Usage UI and Automation

- Adds a private Usage tab with exact canonical MaterialID selection and
  optional same-Material Inventory spool linkage.
- Records immutable originals and exposes explicit correction as appended
  reversal plus replacement; normal edit/delete actions remain absent.
- Presents a read-only ledger and stores UI minutes as canonical whole seconds.
- Extends disposable CRUD automation to verify stable Usage controls and ledger
  state across restart. Public reports and website output remain unchanged.
- Owner accepted empty-Inventory behavior, optional no-spool usage, linked
  Inventory reconciliation and correction; Verification passes 360/360.

## v48.0.5 - Canonical Usage Persistence and Recovery

- Adds schema v34 with private append-only `UsageEvents`, exact canonical
  relationships and one-reversal-per-original enforcement.
- Commits linked Inventory weight deltas atomically with original, reversal
  and replacement events.
- Expands governed Excel recovery to 22 tables while accepting exact schema-v33
  packages as an empty UsageEvents migration.
- Extends disposable CRUD automation with restart, correction, Inventory and
  cleanup evidence. No normal Usage UI or public output is added.
- Owner runtime accepted normal behavior and Full Data Verification 359/359;
  v48.0.5 is canonical.

## v48.0.4 - Disposable Usage Domain Prototype

- Adds pure immutable Usage Event domain records and a non-persistent service.
- Validates canonical MaterialID, exact compatible InventoryItemID, UTC
  evidence, non-negative originals and measured/slicer grams provenance.
- Builds exact append-only reversal and replacement corrections while blocking
  duplicate reversal and cross-Material correction.
- Projects nullable private totals without turning missing evidence into zero.
- Produces equal/opposite inventory deltas for original/reversal events without
  writing Inventory.
- Adds deterministic Verification; no schema, UI, seed, report, website or
  owner-data behavior changes.
- Owner runtime accepted normal startup and all four usage-domain contracts;
  Full Data Verification passes 358/358.

## v48.0.3 - Usage Event Contract

- Audits native measurement, Experimental Run, Inventory, Purchasing, report,
  recovery, diagnostics and automation ownership before schema/UI work.
- Finds no canonical general Print Job or Test Session identity.
- Keeps specimen counts as measurement evidence rather than inferred usage.
- Recommends one append-only event ledger with exact relationships and explicit
  reversal/replacement correction.
- Blocks schema and UI until inventory atomicity, units, provenance and
  private/public boundaries receive owner approval.
- Requires future persistence to extend the strict governed Excel recovery and
  disposable automation contracts in the same increment.
- Owner approved append-only ownership, reversal/replacement, atomic inventory
  updates, explicit grams provenance, seconds-based duration and private
  default scope. v48.0.3 is complete without a runtime release change.

## v48.0.2 - Governed Value Index

- Adds one non-persisted Overall engineering score/MSRP USD/kg service.
- Shows both inputs, comparison scope and missing-data reason in Recommendation Detail.
- Synchronizes a selected Material's exact canonical Base Material into the
  Recommendation scope so recommendations, alternatives, hidden gems, MSRP and
  value index cannot remain on a previously selected family.
- Labels Recommendation MSRP with the exact recommended material name and
  MaterialID, distinguishing it from the Materials row used to choose scope.
- Uses the same formula for hidden-gem ordering and existing Manufacturer intelligence.
- Labels the index as comparative rather than a physical property.
- Adds stable AutomationId and deterministic Verification coverage.
- Does not change schema, scores, MSRP, public report allowlists or canonical data.
- Owner runtime accepted exact PLA/ASA scope, recommendation-price identity and
  alternatives; Full Data Verification passes 354/354.

## v48.0.1 - Canonical Pricing Provenance

- Centralizes canonical MSRP resolution and material USD conversion.
- Removes landed-cost substitution from manufacturer value intelligence.
- Makes missing rates and unsupported currencies `Not recorded`, never 1:1 USD.
- Preserves source amounts, source currency, purchase, inventory and landed-cost evidence.
- Adds deterministic pricing-provenance Verification without a schema change.
- Owner runtime accepted Materials, Advisor and Manufacturer/website behavior;
  Full Data Verification passes 351/351.

## v47.0.3 - Stable Coverage Identity

- Extends coverage JSON with optional stable collection-ID and MaterialID fields.
- Preserves legacy collection-title and material-label snapshots and exact fallback.
- Adds an explicit unique-exact binding preview with default-No confirmation.
- Leaves unmatched and ambiguous legacy entries unchanged without fuzzy remapping.
- Writes new coverage statuses with stable identity.
- Makes coverage clearing and collection deletion identity-aware.
- Adds AutomationIds, isolated tester evidence and a deterministic Verification probe.
- Leaves SQLite schema, external AI access and canonical material data unchanged.
- Owner runtime accepted identity visibility, zero-legacy behavior, status
  workflows, dashboard/pipeline propagation and Full Data Verification 350/350.

## v47.0.2 - AI Collection Workflow Clarity

- Shows whether the current collection title will create a new collection or
  update an existing one.
- Adds a read-only visible-collection preview with exact counts and bounded
  MaterialID evidence.
- Repeats the bounded MaterialID preview in the final save confirmation.
- Makes both create and update confirmations default-No.
- Warns that update replaces saved membership while retaining existing local
  pipeline-status metadata.
- Loads a selected existing collection title into the editor so update intent
  is explicit.
- Adds stable AutomationIds, deterministic read-only tester coverage and an
  extended Verification contract.
- Preserves all existing collection, session and coverage JSON formats.
- Corrects a candidate-only Verification lookup mismatch by adding stable WPF
  names alongside the AutomationIds.
- Routes AI session/collection storage to the disposable PreferencesFolder
  during automation, preventing personal AppData reads or evidence leakage.
- Corrects cancelled-update output so it shows unchanged persisted membership
  instead of presenting the discarded current-filter proposal as the collection.
- Debug/Release, documentation audit and NuGet vulnerability scan pass.
- Final profile `20260726135702-ceb78987` passes preview automation, cancel-state
  honesty, explicit disposable AI-storage isolation, Full Data Verification
  349/349 and exact business-state equality.
- Owner runtime accepted create/update state, exact preview, default-No cancel
  behavior and unchanged persisted membership after cancellation.
- Owner Full Data Verification passes 349/349; v47.0.2 is canonical.

## v47.0.1 - AI Assistant Scope Clarity

- Labels the workspace as local rule-based functionality with no external AI.
- Explains that generated output is advisory and cannot change canonical data.
- Shows current visible-row and unique-MaterialID counts before generation.
- Adds a bounded visible MaterialID preview and explicit scope refresh action.
- Clarifies that the editable planning note is included for reference rather
  than interpreted by an external AI model.
- Separates local brief generation from MaterialID collections and pipeline
  tracking.
- Adds stable AutomationIds and deterministic runner coverage for tab
  navigation, scope evidence and full-brief output.
- Adds a Full Data Verification contract for local identity and visible-scope
  clarity.
- Preserves all existing session, collection and coverage JSON formats.
- Isolated Debug/Release builds and the NuGet vulnerability scan pass.
- Disposable smoke profile `20260726122624-99485959` passes the new scope
  automation contract, Full Data Verification 348/348 and exact business-state
  equality.
- Owner runtime accepted layout, local-only purpose, filter-aware MaterialID
  scope, planning-note honesty and saved workflow compatibility.
- Owner Full Data Verification passes 348/348; v47.0.1 is canonical.

## v46.0.0 - Application Branding

- Restored the supplied transparent application-icon source and rebuilt the
  governed multi-size Windows ICO from it.
- Retained the application icon in the splash and introduced the supplied
  3DPIceland Labs wordmark as a distinct main-header resource.
- Expanded the main-header light card for readable dark wordmark presentation.
- Replaced the ineffective short splash dash with one full-length vector draw:
  the baked filament is masked only on splash and the blue trace renders from
  the nozzle across the complete 2.0-second visible interval.
- Starts the trace only after UI-thread-heavy MainWindow construction, avoiding
  a frozen first segment followed by a near-instant completion.
- Fits the trace to the measured blue-pixel bounds of the supplied icon and
  restores the original thin stroke and open upper bend.
- Preserved the accepted public HTML/PDF JPG branding contract unchanged.
- Extended Verification to require both embedded splash and header resources.
- Deterministic tester automation is unchanged because final branding,
  clipping and Windows icon acceptance are visual/manual contracts.
- Disposable profile `20260726115305-e5fa34a1` passes Full Data Verification
  347/347 and exact logical/business-state equality.
- Owner runtime accepted Windows/titlebar transparency, the separate readable
  header wordmark and the final smooth complete splash trace.
- Full Data Verification passes 347/347; v46.0.0 is canonical.

## v45.2.1 - Canonical Base Material Identity

- Adds nullable `BaseMaterialId` identity while preserving every legacy text value.
- Provides explicit exact-name binding, unlinked review, ID-owned rename propagation and referenced-delete guards.
- Makes Base Material selection canonical across Materials, reports, website, recovery and printing-profile consumers.
- Refreshes renamed/new Base Material dropdown choices immediately without restart.
- Owner runtime accepted zero unlinked Materials and Full Data Verification 347/347.

## v45.2.0 - Base Materials Workspace

- Moves the canonical Base Material Catalog from Settings Manager into a
  dedicated top-level tab.
- Adds Add, Duplicate, guarded Delete, editable Fast-grid and independent
  column-layout controls.
- Extends disposable CRUD across Base Material create/edit/duplicate/delete
  persistence while leaving schema and `BaseMaterialId` for v45.2.1.
- Owner accepted immediate startup rendering, catalog CRUD and Full Data
  Verification 346/346.

## v44.7.18 - Guarded Updater Acceptance

- Added explicit `updater` scenario authorization without releasing general
  update, Production or FTPS locks.
- Forwarded the exact disposable profile to post-update health and rollback
  relaunch processes.
- Restricted automation profiles and health evidence to the dedicated
  temporary automation root.
- Exercised the real updater helper against a copied portable build only.
- Retained transaction state, health acknowledgement, rollback snapshots and
  SHA-256 evidence for 54 governed build files.
- Candidate runtime reaches `Committed`, then forces a failed health launch
  and reaches `RolledBack` with exact file hashes restored.
- Disposable and owner Full Data Verification pass 344/344; owner accepted
  normal startup and owner-data behavior.

## v44.7.17 - Disposable Backup and Recovery Acceptance

- Added explicit disposable recovery scenario authorization.
- Verified manual `.bak` and retained legacy `.sqlite` discovery, integrity,
  compatibility and hashes.
- Automated governed Excel export, disposable mutation, Excel restore and
  controlled same-manifest restart without automating SQLite restore.
- Added post-Excel-restore SQLite evidence and rollback from verified
  pre-restore evidence if post-restore verification fails.
- Disposable Stage 4 and Full Data Verification pass 343/343 with equal
  baseline/final business-state hashes.
- Owner accepted backup discovery, governed Excel recovery, pre/post evidence
  and Full Data Verification 343/343.

## v44.7.16 - Disposable CRUD Acceptance

- Added an explicit disposable `crud` scenario authorized for one exact
  generated MaterialID.
- Added canonical create/save, restart/edit/save, restart/delete/save and final
  restart/absence checks without automating Fast-grid cells.
- Retained per-action SQLite snapshots, full logical hashes and a final
  business-state hash that normalizes only `UpdatedAtUtc`.
- Kept general deletion, owner paths, Production, FTPS, updates and restore
  blocked.
- Disposable Stage 3 and Full Data Verification pass 342/342 with equal
  before/after business-state hashes.
- Owner accepted normal create/edit/delete persistence and cleanup; owner Full
  Data Verification passes 342/342.

## v44.7.15 - Automated Report Acceptance

- Added an explicit disposable `reports` scenario over the canonical public
  report package workflow.
- Bound automated report output to the disposable profile and rejected report
  writes without per-scenario authorization.
- Added stable report action, output, completion and log Automation IDs.
- Added catalog-driven containment, type coverage, HTML marker, PDF header,
  JSON, byte-count and SHA-256 evidence checks.
- Corrected a rendered Material Summary continuation-table clip with fixed
  columns and deterministic 20-row presentation tables.
- Corrected owner-found Material Summary screen-HTML right-edge clipping with
  readable column widths, normal word wrapping and horizontal narrow-window
  scrolling without changing the PDF contract.
- Disposable acceptance passes Verification 341/341 with 211 catalog entries,
  639 verified artifacts and identical logical database hashes.
- Kept Production, FTPS, updates, restore, delete, formulas, report models,
  routes and publication approvals unchanged.
- Owner visual review accepted the representative landscape PDF and responsive
  HTML behavior; owner Full Data Verification passed 341/341.

## v44.7.14 - Automated Runtime Acceptance Foundation

- Added a disposable automation-profile manifest bound to the exact application
  executable SHA-256 and confined below a dedicated temporary root.
- Isolated database, preferences, output and evidence paths without owner
  database discovery or legacy copy behavior.
- Hard-blocked Production, FTPS, update, restore and Material deletion while
  the automation profile is active.
- Added stable Stage 1 Automation IDs and machine-readable Verification JSON/TXT
  evidence.
- Added a native Windows UI Automation runner with exact-process input,
  unexpected-dialog blocking, owned-window screenshots and before/after
  consistent SQLite snapshots plus canonical logical database hashes.
- Prevented SQLite WAL checkpoint/header normalization from producing a false
  read-only mutation failure, and made failure evidence resilient to file locks.
- Disposable runner and isolated Full Data Verification pass 340/340 with
  matching logical hashes; owner runtime acceptance and Full Data Verification
  also pass 340/340.
- Kept Fast-cell editing, report generation, CRUD, recovery and updater
  automation outside the Stage 1 candidate.

## v44.7.13 - Public HTML Trust Hardening

- Added a 5 MiB limit and structural `const DATA` object validation for new
  website-template imports.
- Added an explicit default-No executable-content trust warning before an
  imported template is stored and immediately activated.
- Preserved all existing stored templates and accepted website generation,
  Preview/Production and FTPS ownership.
- Hardened the hidden WebView2 PDF host against unexpected navigation, popups
  and permissions while retaining scripts and local assets during printing.
- Added Verification probes for malicious public text/link encoding, template
  import validation and the WebView2 host policy.
- Deliberately deferred CSP and broad HTML sanitization until compatibility and
  visual evidence can prove they do not break accepted outputs.
- Owner runtime testing accepted the import trust workflow, website Preview,
  complete Public Report Package and sampled HTML/PDF output.
- Full Data Verification passed 339/339; v44.7.13 is canonical.

## v44.7.12 - Clean Baseline Retirement

- Removed the caller-free hand-built MainWindow PDF renderer, chart/text
  projection helpers and unused `ReportFoundationResult.PdfLines`.
- Preserved canonical HTML-to-WebView2 PDF and the separately owned typed report
  renderer/certificate pipeline.
- Removed retired workbook-import write helpers and `WorkbookImportData` while
  preserving compatibility, migration and recovery owners.
- Removed retired website-template file UI/handlers, standalone manufacturer
  template helpers and residual legacy measurement handlers.
- Removed the unowned `3dp-iceland-app-icon-source.png` project/output asset;
  active application, installer and report branding remain.
- Added a v44.7.12 Verification gate for absence of retired entry points and
  continued canonical reporting ownership.
- Corrected the Public Report Package source fingerprint to read canonical
  native measurement tables instead of retired workbook-era tables.
- Owner runtime review accepted normal Engineering Package output, branding
  and all public report families; sampled HTML and final Verification passed.

## v44.7.11 - Settings Manager Command Clarity

- Renamed `Load Settings` to `Reload Saved Settings` and added a default-No
  confirmation before current unsaved Settings edits are discarded.
- Clarified that reload reads General and Deployment values from SQLite and
  leaves Base Material Catalog unchanged.
- Corrected built-in restore to replace and save only General Settings instead
  of also replacing the in-memory Base Material Catalog.
- Preserve Deployment Settings and canonical Base Materials through built-in
  restore.
- Refresh existing measurement, currency, purchase-rate and Material
  validation consumers after reload or restore.
- Renamed `Reset Fast Columns` to `Reset Columns`; retained its two-layout,
  machine-local scope and default-No confirmation.
- Hid the duplicated generic `Reload current Materials filters/data` footer
  from both Settings views; it did not reload SQLite and the explicit toolbar
  reload owns that workflow.
- Owner reload, restore, cancellation, restart, layout and visual tests passed;
  Full Data Verification passed 336/336.

## v44.7.10 - Canonical MaterialID Default Row Order

- Added one shared natural numeric MaterialID comparer to the Fast Materials,
  Tensile, Impact and Stiffness presentation row builders.
- Default unsorted views now place the lowest numeric MaterialID first and the
  newest/highest last without changing canonical collection or SQLite order.
- Reapply active header sorting when filters, reload, Add or Duplicate change
  the visible source set; preserve selected source identity.
- Kept sort session-owned and column layout preferences unchanged.
- Corrected close-time persistence ordering discovered during runtime testing:
  active Fast editors commit first, followed by parent Materials, FK-child
  measurements and derived Material test-status.
- Block measurement auto-save when its parent Material save failed, avoiding a
  secondary foreign-key error and duplicate close prompts.
- Restore the last selected MaterialID, then reset the startup viewport to the
  top-left after deferred filter refresh; Add/Duplicate keeps its new selected
  row visible.
- Make newly added and duplicated rows immediately save-safe by including the
  generated MaterialID in their editable Product Line/copy presentation text,
  avoiding duplicate computed Website Display Names.
- Debug/Release, static/documentation and read-only NuGet advisory gates passed.
- Owner Add, Duplicate, sorting, close/restart and startup viewport tests
  passed; Full Data Verification passed 335/335.

## v44.7.9 - Public Measurement Date Provenance

- Added typed, allowlisted canonical Tensile, Impact and Stiffness measured
  dates to Material Engineering and Test Session public reports.
- Render dates in ISO `yyyy-MM-dd`; missing/invalid dates remain exactly
  `Not recorded` and are never inferred from edit timestamps.
- Preserved per-material publication opt-in and the separate approval boundary
  for raw inputs and notes.
- Left schema, measurements, formulas, report routes, PDF-from-HTML,
  website/FTPS and other report families unchanged.
- Renamed the misleading `Build Selected Public Reports` action to
  `Build Public Material Reports` and clarified that Report template/scope
  govern preview/export rather than the report-family public batch buttons.
- Added wrapping to the existing shared tooltip template so longer button
  guidance remains readable inside its established maximum width.
- Made the Reports workflow button group wrap onto additional rows in narrower
  windows instead of clipping later report-family actions.
- Debug/Release and static/documentation gates passed. Owner accepted HTML/PDF
  date provenance, missing-data honesty, responsive actions and wrapped
  tooltips; Full Data Verification passed 334/334.

## v44.7.8 - Backup Filename Compatibility

- Added readable purpose-specific `.bak` filenames for newly created automatic,
  manual, SQLite-restore and Excel-restore SQLite backups.
- Kept `.bak` as a presentation convention only; online SQLite backup bytes,
  integrity/schema inspection and canonical database ownership are unchanged.
- Extended Recovery Center catalog and direct restore selection to both new
  `.bak` and every existing `.sqlite` backup.
- Preserved all legacy files without rename/move and limited the continuing
  20-file rotation to new automatic `.bak` backups.
- Preserved explicit/default-No restore, verified pre/post-restore evidence,
  updater backup-path evidence and the prohibition on automatic SQLite restore.
- Added a v44.7.8 Verification gate for naming, dual-format compatibility,
  Recovery Center, updater and interrupted-recovery boundaries.
- Aligned the accepted v44.7.3-v44.7.5 CHANGELOG/BUILD_HISTORY headings with
  their canonical final titles so the release-documentation audit passes.
- Isolated Debug/Release builds passed with zero warnings/errors; aliases,
  136-column, diff and canonical release-documentation gates passed.
- First owner runtime pass verified manual/automatic and SQLite pre/post-restore
  `.bak` names, legacy `.sqlite` discovery and Full Data Verification 333/333.
- Corrected diagnostics that combined retained legacy automatic `.sqlite`
  evidence with the new 20-file rotating `.bak` count; both are now explicit.
- Excel export correctly creates no pre-restore snapshot; the separate explicit
  Excel restore path creates its snapshot only after explicit restore approval.
- Final owner runtime testing confirmed the Excel pre-restore `.bak`, corrected
  diagnostics and Full Data Verification 333/333. v44.7.8 is complete.

## v44.7.7 - Legacy Grid Retirement

- Hid Materials preview switching and all `Use Legacy Grid(s)` buttons.
- Retained Reset Columns and every canonical edit/save action.
- Retained collapsed legacy DataGrids temporarily as internal Fast column and
  row adapters.
- Deferred legacy XAML/handler deletion until explicit Fast contracts replace
  those dependencies and Stage 1 passes runtime acceptance.
- Aligned informational and assembly release identity after the first
  Verification run exposed one cascading metadata mismatch.
- Owner runtime testing accepted the Fast-only UI and Full Data Verification
  passed 319/319; Stage 1 is complete.
- Replaced Tensile, Impact and Stiffness DataGrid-derived columns with explicit
  Fast schemas preserving accepted headers, widths, editability and layout
  keys.
- Replaced measurement DataGrid item sources with canonical measurement
  collections scoped by the established visible Materials MaterialID set.
- Added a Verification gate for exact schema counts, unique stable keys,
  filtered row parity and canonical source-object ownership.
- Owner runtime testing accepted all three measurement contracts and Full Data
  Verification passed 320/320; Stage 2 is complete.
- Replaced the Materials DataGrid-derived schema with an explicit 52-column
  Fast contract preserving read-only, checkbox and ComboBox boundaries.
- Replaced `NativeMaterialsGrid.Items` with the canonical Materials collection
  scoped by the established filter/search MaterialID set.
- Added Verification coverage for Materials schema count, editor kinds, stable
  keys, filtered row parity and canonical source ownership.
- Preserved current Materials row order and selection when edits do not change
  the active filter scope.
- Made Duplicate/Archive/Unarchive/Delete prefer the owner-visible Fast
  selection over the stale hidden DataGrid selection.
- Forced Fast surface redraw after tab reload and preserved selection across
  canonical scope synchronization.
- Delayed new MaterialID measurement synchronization until Materials SQLite
  persistence succeeds, preventing close-time foreign-key failures.
- Kept blocked Materials saves dirty so the close guard remains honest.
- Made Delete persist measurement-child removal before immediate parent
  MaterialID removal, preserving SQLite foreign-key and Verification parity.
- Routed Archive and Unarchive into the normal Materials auto-save queue.
- Owner runtime retest confirmed correct editing, selection, CRUD, tab redraw,
  201/201 SQLite parity and Full Data Verification 321/321; Stage 3 is complete.
- Replaced General Settings and Base Material Catalog DataGrid-derived columns
  with explicit six- and 23-column Fast contracts.
- Preserved Value-only General Settings editing and the three governed Base
  Material ComboBox choice sets.
- Added Verification coverage for Settings schema counts, unique keys,
  Value-only editability, ComboBox ownership and canonical row parity.
- Owner runtime testing accepted Settings validation/save/rollback,
  Base Material editing/CRUD, layouts and tab redraw; Full Data Verification
  passed 322/322 and Stage 4 is complete.
- Removed Tensile, Impact and Stiffness legacy toggle controls, click handlers,
  fallback state and reset branches.
- Added Verification coverage requiring the three measurement fallback
  controls and handlers to be absent.
- Owner runtime testing accepted Fast-only measurement workflows and Full Data
  Verification passed 323/323; Stage 5A is complete.
- Removed the complete legacy Tensile DataGrid XAML and its grid-specific
  bind/edit/commit/filter/layout/warm-up/close lifecycle.
- Added Verification coverage requiring the Tensile legacy XAML and named
  lifecycle methods to be absent.
- Owner runtime testing accepted Tensile after complete legacy deletion and
  Full Data Verification passed 324/324.
- Removed the complete legacy Impact DataGrid XAML and its grid-specific
  bind/edit/commit/filter/layout/warm-up/close lifecycle.
- Added Verification coverage requiring the Impact legacy XAML and named
  lifecycle methods to be absent.
- Retained the accepted Fast Impact schema, canonical filtered rows,
  validation, calculations and SQLite persistence.
- Owner runtime testing accepted Impact after complete legacy deletion and
  Full Data Verification passed 325/325.
- Removed the complete legacy Stiffness DataGrid XAML and its grid-specific
  bind/edit/commit/filter/layout/close lifecycle.
- Removed the obsolete deferred legacy measurement DataGrid warm-up after the
  final measurement fallback grid was deleted.
- Added Verification coverage requiring the Stiffness legacy XAML, named
  lifecycle and obsolete warm-up methods to be absent.
- Retained the accepted Fast Stiffness schema, canonical filtered rows,
  validation, calculations and SQLite persistence.
- Owner runtime testing accepted Stiffness after complete legacy deletion and
  Full Data Verification passed 326/326.
- Completed retirement of all three legacy measurement DataGrids and their
  obsolete deferred visual-tree warm-up.
- Removed the retired global Tools workflow-column reset command and its
  uncalled generic reset handler family.
- Added a local Materials `Reset Columns` action to retain the accepted reset
  capability at its owning Fast workspace.
- Retained each accepted Fast workspace's local Reset Columns action,
  confirmation and saved-layout ownership.
- Owner runtime testing accepted global-menu retirement, local resets and
  restart persistence; Full Data Verification passed 326/326.
- Removed the hidden Settings legacy-grid toggle, handler and fallback
  activation state.
- Made the accepted Fast General Settings and Base Material views the only
  activatable Settings UI; legacy XAML deletion remains runtime-gated.
- Owner runtime testing accepted Fast-only Settings behavior and Full Data
  Verification passed 326/326.
- Removed both legacy Settings DataGrid XAML blocks and their grid-specific
  bind, edit, undo, layout, recovery-commit and selection fallback callers.
- Made Fast canonical selection the sole owner of Base Material deletion while
  retaining Settings collections, SQLite save, validation and recalculation.
- Owner runtime testing accepted Settings after complete legacy-grid deletion
  and Full Data Verification passed 327/327.
- Removed the hidden Materials preview toggle, fallback handler/state and
  legacy-view reactivation method.
- Made the accepted Fast Materials view the only activatable Materials UI;
  legacy XAML deletion remains runtime-gated.
- Owner runtime testing accepted Fast-only Materials behavior, 201-row
  canonical parity and Full Data Verification 327/327.
- Made Fast-owned canonical Materials selection the sole selection source for
  reports and Duplicate/Archive/Unarchive/Delete.
- Removed hidden-DataGrid focus and refresh ownership from new-row focus,
  archive/restore and recalculation paths.
- Owner runtime testing accepted exact Fast selection for reports and
  Materials CRUD; Full Data Verification passed 328/328.
- Moved Materials filters, visible report/count scope and governed column
  Verification from hidden DataGrid state to canonical Fast contracts.
- Routed Enter-key search focus to the Fast Materials view.
- Owner runtime testing accepted canonical filter, ranking/report scope and
  restart parity; Full Data Verification passed 329/329.
- Removed hidden Materials DataGrid commit/edit handlers and their
  recovery/update/close/validation/inventory/manual-save callers.
- Retained canonical Fast autosave coalescing and routed validation refresh
  directly to the Fast view.
- Preserved SQLite, formulas, filters, validation, Settings CRUD, reports,
  FTPS, updater and recovery behavior.

## v44.7.6 - Fast Workflow Grid - Settings

- Added startup-default Fast views for general Settings and Base Material
  Catalog with a shared visible legacy fallback.
- Kept only general `Value` editable and preserved manual/close-time canonical
  save.
- Preserved immediate Deployment validation/SQLite save with transactional
  rollback of rejected host, port or username edits.
- Preserved all Base Material text/ComboBox fields, immediate SQLite save,
  Materials recalculation and Fast-aware add/delete selection.
- Added separate keyed layouts and Default-No in-place reset for both views.
- Prevented a first-open Settings crash by normalizing transient DPI, width,
  height and coordinates before shared WPF `FormattedText` construction.
- Deferred Fast Settings construction until the Settings tab is realized,
  correcting blank first-render surfaces.
- Moved Fast Settings toggle/reset actions from an accidentally matched
  Materials toolbar into the Settings Manager toolbar.
- Assigned stable occurrence-qualified layout identities to duplicate unbound
  columns such as measurement spacers.
- Added one-time canonical fallback for legacy ambiguous spacer layouts so
  Impact/Stiffness separators restore and subsequently persist independently.
- Propagated the existing Materials visible-MaterialID filter result into
  already-created Fast Tensile, Impact and Stiffness snapshots.
- Preserved Credential Manager password ownership, SQLite schema, reports,
  publishing, updater and recovery.
- Debug/Release, static/security gates, Full Data Verification and owner
  runtime acceptance passed.

## v44.7.5 - Fast Workflow Grid - Stiffness

- Added Fast Stiffness as the startup-default Stiffness view with a visible
  one-click legacy-grid fallback.
- Reused accepted Fast rendering, editing, navigation, rejected-cell rollback,
  in-place refresh/reset and immediate layout-persistence contracts.
- Preserved canonical Stiffness rows, formulas, filters, summaries,
  measurement dates, test-status refresh and SQLite auto-save.
- Enforced revolutions 0–10 and degrees 0–359 at Fast and canonical row
  boundaries.
- Added separate keyed Fast Stiffness width/order state and Default-No reset.
- Fixed narrow-grid rendering that left a leading blank region and positioned
  Revolutions/Degrees editors one column left. The surface is explicitly
  left/top aligned and editors use WPF surface-to-overlay coordinates.
- Preserved SQLite schema, reports, publishing, updater and recovery behavior.
- Debug/Release and static/security gates passed.
- Owner runtime retest accepted bounds, editing, calculations, layout,
  fallback and corrected editor alignment.
- Full Data Verification passed 317/317; v44.7.5 is accepted.

## v44.7.4 - Fast Workflow Grid - Impact

- Added Fast Impact as the startup-default Impact view with a visible
  one-click legacy-grid fallback.
- Reused the accepted Fast Workflow Grid rendering, editing, navigation,
  in-place refresh and immediate layout-persistence contracts.
- Preserved canonical Impact rows, 0–100 validation, measurement dates,
  formulas, filters, summaries, colors, test-status refresh and SQLite
  auto-save.
- Added separate keyed Fast Impact column width/order state and Default-No
  reset.
- Rejected negative samples at both Tensile and Impact canonical row
  boundaries.
- Restored rejected Fast input to its previous cell value after one warning,
  preventing repeated warnings from an unapplied snapshot.
- Changed Fast Tensile/Impact reset to apply startup-default layout in place,
  preserving current row order, selection and scroll.
- Preserved SQLite schema, reports, publishing, updater and recovery behavior.
- Debug/Release and static/security gates passed.
- Owner runtime retest accepted all input, navigation, calculation, layout and
  fallback corrections.
- Full Data Verification passed 316/316; v44.7.4 is accepted.

## v44.7.3 - Fast Workflow Grid - Tensile

- Generalized the accepted Fast Materials renderer so canonical workflow rows
  can reuse its viewport-only rendering and editing contracts.
- Added Fast Tensile as the startup-default Tensile view with a visible
  one-click legacy-grid fallback.
- Reused canonical tensile row objects, formulas, filters, validation,
  measurement-date assignment, summaries, test-status refresh and SQLite
  auto-save.
- Retained tensile sample color bands, computed-cell distinction, keyboard
  navigation and single-cell copy/paste.
- Fixed the first runtime finding where committing MAT0206 rebuilt the visible
  list, restored canonical order and moved selection to MAT0102. Computed
  values now refresh in place without changing row order or selection.
- Added separate keyed Fast Tensile column width/order persistence and a
  Default-No reset.
- Retained immediate native DataGrid layout persistence as fallback safety.
- Left Impact, Stiffness and Settings on their accepted paths until sequential
  runtime migration.
- Preserved SQLite, reports, publishing, updater and recovery behavior.
- Debug and Release passed with zero warnings/errors; documentation/static and
  vulnerability gates passed.
- Owner runtime testing accepted the complete checklist and reported that Fast
  Tensile is noticeably snappier than the legacy grid.
- Full Data Verification passed 315/315; v44.7.3 is accepted.

## v44.7.2 - Validation Help Clarity

- Added concise Materials help defining the five required row-identity fields.
- Clarified that `OK` means those fields are present, not that measurements,
  pricing or every other material field have been verified.
- Expanded the invalid-row tooltip with the same exact required-field scope.
- Preserved ValidationSummary calculations, dataset duplicate checks,
  auto-save blocking and manual-save warning behavior.
- Added a Verification gate for the help contract and established OK/missing
  results.
- Debug/Release, documentation and vulnerability gates passed. Owner runtime
  screenshot review and Full Data Verification PASS completed the release.

## v44.7.1 - Category Rankings Scope Controls

- Added 5, 10, 50, 100 and All choices to Category Rankings rows per group.
- Kept 10 as the bounded default and Reset Filters value.
- Preserved canonical visible MaterialID scope, score formulas, category
  selectors, grouping, tie-break ordering and rank assignment.
- Kept the separate Rankings Dashboard and its Top 25 reset behavior unchanged.
- `All` removes only the final per-group row limit after canonical ordering;
  DataGrid row virtualization remains enabled.
- Added a Verification gate for every supported scope and the safe fallback.
- Debug/Release passed with zero warnings/errors. Owner runtime acceptance and
  Full Data Verification 313/313 PASS completed the release.

## v44.6.2 - Canonical Measurement Date Foundation

- Added nullable canonical measurement dates for native Tensile, Impact and
  Stiffness test sets and for Experimental runs.
- A date is assigned from the local calendar only when the first actual
  measurement input is entered. Existing dates are preserved; legacy rows are
  not backfilled and dates remain manually editable.
- Advanced SQLite to schema v31 with additive columns in
  `NativeMeasurementNotes` and `ExperimentalRuns`.
- Preserved schema-v30 canonical migration, governed Excel disaster recovery,
  explicit SQLite restore, updater, website/report and FTPS behavior.
- Runtime review exposed and corrected premature native date assignment on
  cell activation and per-keystroke year normalization during manual editing.
- Replaced direct nullable-`DateTime` grid binding with a blank-safe
  `dd.MM.yyyy` text projection so clearing a date persists `null` without
  locking the DataGrid row in WPF validation.
- Added read-only Tensile, Impact and Stiffness measured dates to Material
  Detail > General > Test Information, with `Not recorded` for missing dates.
- Synchronized blank-safe date text during editing so Stiffness auto-save
  cannot run before a completed manual date or deliberate clearing reaches the
  canonical model.
- Rejected the Stiffness template-editor experiment after runtime keyboard and
  row-height failures. Restored the standard compact DataGridTextColumn and
  explicitly commits its blank-safe text binding before auto-save.
- Retained partial date text during editing so a complete manual Stiffness date
  can be formed before canonical parsing; only valid full dates or blank input
  change stored metadata.
- Rejected the visually inconsistent DatePicker experiment. Removed the
  Stiffness-only synchronous navigation save that blocked first-click editing,
  restoring the same compact DataGridTextColumn and edit-ending save pattern
  used by Tensile and Impact.
- Attach shared first-click and keyboard workflow handlers when the lazy
  Stiffness grid is initialized, so one click enters editing before typing.
- Corrected shared cell lookup after user column reordering so logical and
  visual column positions cannot activate different editors.
- Runtime accepted with compact Stiffness rows matching Tensile/Impact,
  editable dates before and after reordering, restart persistence and Full
  Data Verification 312/312 PASS.

## v44.6.1 - Canonical Release Documentation Audit

- Defined distinct canonical ownership for CHANGELOG, BUILD_HISTORY, RELEASES
  and MILESTONES.
- Reconciled the accepted v44.5.2-v44.6.0 sequence into the three release
  documents that had stopped at v44.5.1.
- Added a read-only repository audit and explicit bounded baseline for known
  historical duplicate version identifiers.
- New duplicate identifiers, missing recent canonical entries and recent title
  conflicts now fail the documentation gate; historical entries are never
  edited, deleted, renumbered or reordered automatically.
- Connected the audit to Candidate/Production release gates without changing
  runtime, SQLite, recovery, updater, website/report or FTPS behavior.
- Runtime accepted with Full Data Verification 311/311, schema v30, six Ready
  backups, zero incomplete updater transactions and unchanged guarded Recovery
  Center behavior.

## v44.6.0 - Recovery Center Clarity

- Removed the always-visible verbose updater transaction/evidence box from
  Backup and Recovery Center.
- Replaced the persistent compatibility glossary with one concise sentence.
- Preserved exact selected-backup details, compatibility classification,
  guarded Default-No restore and all updater evidence in System Diagnostics and
  Verification.
- No schema, backup, evidence, restore, updater, website/report or FTPS behavior
  changed.
- Runtime accepted with Full Data Verification 311/311, concise Recovery Center
  presentation, selected-backup verification and updater evidence retained in
  System Diagnostics.

## v44.5.9 - Supported Migration Naming

- Renamed internal loaders so canonical SQLite projection, supported
  empty-target JSON migration and built-in defaults have distinct ownership.
- Removed misleading `TransitionStorage`, `ImportedNative` and `ExcelDefaults`
  method names without changing callers, conditions or execution order.
- Corrected the remaining user-visible `SQLite transition storage` validation
  phrase to `canonical SQLite storage`.
- Preserved all five JSON migration snapshots/readers, schema v30, governed
  Excel disaster recovery, explicit SQLite restore, updater, website/report and
  FTPS behavior.
- Added a Verification gate proving the old internal names are absent and every
  renamed supported boundary remains present.
- Corrected the first runtime candidate after MAT0206 exposed whole-revolution
  stiffness being marked covered but not calculated.
- Added bounded close-time commit/save for active Tensile, Impact and Stiffness
  edits with a Default-No close-anyway failure prompt.
- Runtime accepted with Full Data Verification 310/310, MAT0206 active-cell
  persistence across restart, visible whole-revolution Stiffness output and
  report coverage parity restored.

## v44.5.8 - Retired Transition UI Residue

- Removed nine private load/import-sync click handlers with no XAML or code
  callers.
- Removed their four caller-exclusive discard-confirm helpers.
- Removed six unused JSON state allocations from measurement save paths;
  canonical SQLite saving is unchanged.
- Preserved all five supported empty-canonical JSON migration snapshot readers,
  built-in Settings defaults, governed Excel disaster recovery, explicit SQLite
  restore, updater, website/report and FTPS behavior.
- Added a Verification gate proving the obsolete handlers remain absent while
  required migration readers remain present.
- Runtime accepted with Full Data Verification 309/309, schema v30, successful
  measurement auto-save/restart evidence and current backups Ready.

## v44.5.7 - Legacy Workbook Schema Retirement

- Advanced canonical SQLite to schema v30.
- Added retained verified backup-first, transactional removal of all 13
  original-workbook/normalized legacy tables.
- Moved engineering metric consumers from `TestSummaryValues` to canonical
  in-memory measurement rows and made database measurement readers canonical.
- Updated active-database inspection for canonical v30 and supported pre-v30
  migration shapes.
- Preserved governed Excel disaster recovery, explicit SQLite restore and JSON
  migration snapshots.
- Corrected the first runtime candidate after it exposed schema-v29 acceptance
  assumptions, a missing post-migration v30 restore-ready backup and blank
  Impact/Stiffness metric adapters.
- Added direct canonical SQLite fallback for Impact/Stiffness dashboard metrics
  and aligned the local restore release gate with restore-ready schema v30
  backups after the second runtime run reached 300/308.
- Runtime accepted with Full Data Verification 308/308, canonical
  Impact/Stiffness values and scores visible, and schema v30 backups Ready.

## v44.5.6 - Retired Workbook Metadata Readers

- Removed imported-workbook sheet status from Material Detail.
- Removed the legacy Database Engine Stats UI and original import metadata from
  System Diagnostics.
- Removed the two caller-exclusive database readers and display models.
- Preserved legacy tables for a separate backup-first schema migration.
- Preserved compatibility inspection, governed Excel disaster recovery,
  explicit SQLite restore and JSON migration snapshots.
- Runtime Full Data Verification passed 307/307 with zero failures; Material
  Detail, diagnostics and governed Excel disaster-recovery export were accepted.

## v44.5.5 - Retired Legacy Write Entry Points

- Removed caller-free `ReplaceWorkbook`, `ReplaceMaterials` and `ClearCache`
  public database write entry points.
- Preserved imported-workbook tables and active readers required by Material
  Detail, diagnostics and supported-schema compatibility inspection.
- Preserved governed Excel disaster recovery, explicit SQLite restore and JSON
  migration snapshots.
- Added a Verification gate for the retired write/read-compatibility boundary.
- Runtime Full Data Verification passed 306/306 with zero failures; Material
  Detail, diagnostics and recovery surfaces were accepted.

## v44.5.4 - Measurement Help Clarity

- Removed duplicated instruction fragments from Tensile, Impact and Stiffness.
- Added stable names and Verification coverage for all three help surfaces.
- Preserved measurement calculations, storage and recovery behavior.
- Runtime Full Data Verification passed 305/305 with zero failures; all three
  corrected measurement instructions were visually accepted.

## v44.5.3 - Canonical Storage Terminology

- Replaced remaining user-visible `JSON transition`, mixed-storage and general
  Excel-import wording with canonical SQLite terminology.
- Preserved all four supported JSON empty-database migration readers.
- Preserved governed Excel disaster recovery and explicit SQLite restore.
- Added a Verification gate for terminology and compatibility-path retention.
- Runtime Full Data Verification passed 304/304 with zero failures; About and
  all three measurement storage summaries were visually accepted.

## v44.5.2 - Canonical SQLite UI Boundaries

- Removed misleading Reload Local Cache and Clear Local Cache menu actions.
- Retired the owner-approved `MaterialsImport` table after the required verified
  SQLite migration backup; retained backups remain untouched evidence.
- Removed its sync command, reader/writer and automatic empty-database fallback.
- Preserved other legacy tables for separate caller-by-caller audit.
- Renamed Settings restoration to built-in defaults, matching its actual
  code-owned source.
- Removed a dead unbound Excel-material reset handler/helper and added a
  Verification ownership/table-retirement gate.
- Runtime Full Data Verification passed 303/303 with zero failures; distinct
  Verification and System Diagnostics export filenames were runtime accepted.

## v44.5.1 - Active SQLite Compatibility Safety

- Replaced automatic deletion of an incompatible active SQLite file with
  read-only inspection, exact evidence-copy retention and fail-closed startup.
- Blocks newer schemas before an older application can initialize or rewrite
  their schema marker.
- Added isolated supported, canonical-only, newer and unreadable fixture
  verification with active-file and evidence SHA-256 parity.
- Disabled pooling on compatibility-inspection and fixture connections after
  runtime Verification exposed a retained Windows handle before evidence copy.
- Preserved supported migration backups, explicit restore, updater boundaries
  and the no-automatic-SQLite-restore contract.
- Runtime Full Data Verification passed 302/302 with zero failures after the
  pooling-handle correction.

## v44.5.0 - Retired Excel Import Surface

- Removed the unreachable original-Excel database import handler and its
  caller-exclusive workbook/material importer services.
- Preserved lower-level SQLite compatibility tables and fallback readers,
  governed Excel disaster recovery and legacy JSON migration snapshots.
- Replaced stale empty-data instructions that pointed to the unavailable
  original-Excel import command.
- Added a Verification ownership gate proving that the retired import surface
  is absent while governed Excel backup, verification and guarded restore
  remain available.
- Runtime Full Data Verification passed 301/301 with zero failures.

## v44.4.1 - Measured Materials Responsiveness

- Added a viewport-only Fast Materials view for the measured 54-column
  DataGrid cold-jump bottleneck.
- Preserved canonical SQLite auto-save, filtering, selection, editing,
  keyboard, clipboard and separately persisted fast-view column layout.
- Kept the native WPF DataGrid as a Tools-toggle fallback.
- Added the fast-view/default/fallback Verification contract; Full Data
  Verification passed 300/300 in Visual Studio runtime testing.
- Retained alternating row colors and aligned the owner-drawn headers with the
  existing WPF grids.
- Clean-VM direct install, explicit SQLite restore, portable runtime and Full
  Data Verification passed.

## v44.3.1 - Backup, Recovery and Update Evidence Clarity

- Classified integrity-valid schema-current zero-Material backups as explicit
  restore-ready healthy empty profiles, distinct from full-data evidence.
- Added a Recovery Center compatibility glossary and explicit empty-profile
  restore warning.
- Added separate read-only transaction, health acknowledgement, application
  rollback snapshot and SQLite backup evidence boundaries.
- Preserved default-No recovery, no automatic SQLite restore and evidence
  retention.

## v44.2.0 - Daily-use UI State and MaterialID Clarity

- Added machine-local last-MaterialID and safe keyed column-order persistence.
- Added one presentation-only selected-row flag and explicit MaterialID labels
  across Materials, Material Detail and Reports.
- Limited checkbox mutation to the rendered checkbox bounds without changing
  text editing or the canonical Materials data model.
- Preserved native virtualization/startup after rejecting two performance
  experiments; recorded the older horizontal first-page delay for v44.4.

## v44.1.2 - Verification Profiles and Diagnostic Honesty

- Added explicit Application Readiness and Full Data Verification profiles with
  per-check PASS, FAIL and NOT APPLICABLE status and exact profile counts.
- Kept unexpected clean-profile failures fail-closed while mapping only known
  zero-data dependencies to not applicable.
- Added a verified post-restore SQLite evidence backup so recovery gates pass
  immediately after explicit restore and restart without a manual backup step.
- Retained pre-restore backups, rollback, default-No file mutation and the
  prohibition on automatic SQLite restore.

## v43.8.8 - Remote Update Production Consolidation

- Consolidates the VM-accepted v43.8 updater, recovery and SQLite restore fixes under the first production version above all test candidates.
- Enforces streaming byte limits and SHA-256 for chunked update downloads.
- Adds remote backup, staging and rollback around update ZIP/feed activation while keeping `latest.json` last.

## v43.7.0 - Installer and Portable Deployment

- Added per-user/no-admin Setup EXE and portable ZIP generation from the existing production-signed governed package.
- Added exact deployment-plan bytes/SHA-256 verification and stable/versioned `/downloads` routing.
- Added default-No Application Release FTPS publishing with isolated backup/staging and stable download activation last.
- Kept SQLite, backups, credentials, update evidence and website deployment state outside installer, uninstall and application-release publishing.
- Removed an obsolete 176-row production-material fallback from clean-profile startup and excluded the historical data-bearing website template from distributable output.
- Added deployment-time rejection of database/spreadsheet/legacy JSON payloads, website snapshots and private material seed markers; corrected governed inventory is 10 files.
- Changed new-database FTPS host/user defaults to empty, removed the owner-specific legacy credential fallback and added the private FTPS username to deployment payload rejection.
- Embedded the splash/header PNG as a WPF pack resource so installed single-file builds render branding independently of working directory; governed inventory is now nine files.
- Removed three unreferenced SVG development diagrams from distributable output; final governed inventory is six files.
- Deferred Authenticode for private testing; clean-VM, Verification Center, live publish and stable browser-download acceptance passed.

## v43.6.0 - Update and Deployment Diagnostics

- Added read-only durable transaction history to System Diagnostics using the existing v1 request/state contract.
- Added startup detection for `Prepared`, `SnapshotReady`, `Installed`, `RollingBack` and `RollbackFailed` with default-No application-file recovery.
- Extended the external helper to restart a `Prepared` update or restore the last-known-good governed-file snapshot for later incomplete phases.
- Retained all transaction evidence and backups; SQLite is never automatically restored and website/report/FTPS engines are unchanged.
- Added isolated interrupted-phase recovery tests and a Verification Center release gate; Visual Studio Debug runtime acceptance passed 294/294 with read-only history correctly reporting one Committed and zero incomplete transactions.

## v43.5.1 - Guarded Application Update

- Added manual default-No Apply after complete signed-package readiness approval.
- Reverified and extracted only governed files into a contained same-volume transaction, saving Materials and creating a verified SQLite backup before shutdown.
- Added external old-PID wait, last-known-good snapshot, candidate launch, exact version/schema startup health acknowledgement and automatic application-file rollback/relaunch on failure.
- Removed a loose WPF runtime icon URI found during portable testing; the executable icon remains embedded and the ICO is the eleventh governed package file.
- Runtime accepted a signed v43.5.1 to v43.5.2 portable update: durable state `Committed`, health reported schema v29 and Verification passed 293/293.

## v43.5.0 - Transactional Updater Engine

- Added a separate external updater executable and shared durable transaction-state engine.
- Added contained staging/rollback boundaries, last-known-good governed-file snapshots and atomic per-file replacement.
- Added complete rollback after injected partial installation or failed health acknowledgement; traversal is blocked before mutation.
- Added the updater as the tenth governed file in production-signed packages and made publish assets deterministic across repeated publish runs.
- Kept live Apply/process orchestration disabled; SQLite is never silently replaced by the application-file engine.
- Runtime accepted the signed ten-file package and Overall Verification PASS; same-version v43.5.0 was correctly blocked.

## v43.4.1 - Governed Signed Release Packaging

- Added a user-scoped non-exportable Windows CNG ECDSA P-256 production release key and embedded only its fingerprint-pinned public trust root.
- Added an exact nine-file signed update packager and clean-worktree canonical Release command.
- Added an authoritative console probe using the real application verifier; production-signed packages pass while modified payloads and wrong keys fail closed.
- Removed single-file `Assembly.Location` fallbacks so canonical publish completes without IL3000 warnings.
- Runtime accepted manifest, inventory, hashes, trusted signature and SQLite schema checks; same-version v43.4.1 was correctly blocked and Verification was Overall PASS.

## v43.4.0 - Signed Update Readiness Foundation

- Added read-only inspection for versioned application update ZIP packages.
- Added strict ZIP path, complete inventory, byte-length, SHA-256, ECDSA signature, upgrade-version and SQLite-schema policy checks.
- Added fail-closed production trust behavior: packages remain blocked until a governed release public key is embedded.
- Added isolated Verification fixtures that accept a signed package and reject tampering, downgrade, traversal and missing production trust.
- Removed the obsolete Restore Excel Defaults entry from the Tools menu; SQLite recovery remains in Backup and Recovery Center.
- Runtime accepted startup, Update Readiness visibility and Overall Verification PASS on 2026-07-22.

## v42.12.0 - Incremental FTPS Publishing

- Added full published route, byte and SHA-256 state to completed Test and Production deployment manifests.
- Added Restore-aware delta baseline discovery isolated by Test/Production mode.
- Kept complete local allowlist validation while skipping remote backup, staging and activation for unchanged live-size-matched artifacts.
- Added safe full-publish fallback for legacy/malformed state, route-set changes and newer Production Restore recovery events.
- Added mandatory failed-manifest invalidation after rollback so a lost final FTP response cannot create a false delta baseline.
- Added successful no-change publishing with no remote mutation.
- Added planned, unchanged, changed, baseline and transferred-byte diagnostics to Test and Production results.
- Updated the live Production confirmation to distinguish complete package size from delta transfer size and disclose first-run full fallback before the default-No approval.
- Preserved backwards-compatible restore for legacy full backups and new changed-file-only delta backups.
- Runtime accepted the Test delta path: 856/862 artifacts skipped, transferred bytes reduced by 97.1%, and measured remote staging plus activation reduced from 192.1s to 0.8s (about 240x for those phases).
- Runtime accepted the Production delta path: 855/861 artifacts skipped, bytes reduced by 97.1%, and measured remote staging plus activation reduced from 98.9s to 0.8s (about 124x); the live Production index returned HTTP 200 with v42.12 and report-route markers.

## v42.11.1 - Host-Compatible FTPS Staging

- Added four-worker bounded parallel local validation of every exact publish-plan artifact before live FTPS mutation.
- Accepted one runtime-proven remote FTPS backup/staging session after five-, three- and two-session trials all produced concurrent upload aborts; the two-session failure persisted after expanding the FileZilla Server passive range from 101 to 5,001 ports and raising server threads to eight.
- Added three reconnect-and-retry attempts per staged artifact and retry-capable control-manifest operations for transient transport closure.
- Kept a complete-transfer barrier that prevents activation after any staging failure.
- Kept activation and rollback sequential, deterministic and entry-index-last.
- Added local worker count, remote session count, staging-time and sequential activation-time diagnostics to publish results.
- Made post-completion FTPS disconnect best-effort so a closed transport cannot falsely trigger rollback after successful deployment.
- Added reconnect-safe idempotent activation and deletion retries that recognize operations completed before a response was lost.
- Moved deep remote-directory creation out of the long sequential control preflight and into each retry-protected worker transfer.
- Kept remote parent-directory creation inside each retry-protected single-session transfer.
- Added publish-phase diagnostics to distinguish staging, manifest and activation transport failures while preserving rollback reporting.

## v42.11.0 - Guarded Public Report FTPS Deployment

- Connected `Publish Website` to the confirmed Generate Production prerequisite so the complete public package is rebuilt whenever canonical inputs or selection changed.
- Reloaded and rehashed the exact catalog-derived publish plan immediately before FTPS publication.
- Added timestamped remote original backups and complete private staging with per-file size verification before activation.
- Activated the full public website/report allowlist in deterministic order with root `/index.html` last.
- Added rollback that restores replaced files and removes newly introduced files, with explicit incomplete-rollback diagnostics.
- Added two-stage operator confirmation, live phase progress and an offline Verification gate that never contacts Production.
- Added `Publish Website Test`, which automatically rebuilds Preview and publishes it below isolated `/preview/` routes with `/index-test.html` activated last.
- Added a dedicated test-plan allowlist that rejects every Production entry route while reusing the same backup, staging, verification and rollback engine.
- Renamed the live action to `Publish Website Production` so the two deployment targets are explicit in the UI.
- Added a completion-marked deployment manifest to every new guarded backup with ordered routes, prior existence, byte length and SHA-256 integrity.
- Added `Restore Last Production Backup`, excluding Website Test and legacy/incomplete backups from selection.
- Added a pre-restore live recovery snapshot, verified restore staging, removal of deployment-added targets, root-index-last restoration and automatic recovery rollback.

## v42.10.0 - Production Publish Readiness

- Extended Generate Production to create an exact catalog-driven `website-publish-plan.json` after the complete data-fresh public report package is staged.
- Added byte length and SHA-256 integrity metadata for every planned production artifact.
- Excluded Preview, backup and unrelated routes while retaining catalog-owned report manifests/assets and shared branding.
- Ordered the root production `/index.html` last so a future FTPS activation cannot expose an incomplete report tree.
- Standardized all public website HTML buttons on explicit `/index.html` targets for local-file and hosted-route parity.
- Added Production publish-plan diagnostics and Verification without changing or invoking the existing FTPS uploader.

## v42.9.2 - Public Report Data Freshness

- Added a deterministic SHA-256 fingerprint over the public MaterialID selection, report-relevant canonical SQLite sources and the exact Verified Material Summary/report projection consumed by the renderers.
- Persisted the accepted revision as `source-fingerprint.json` without exposing raw measurement or operational values.
- Made Preview, Production and Build Public Report Package automatically rebuild all six report types when canonical inputs change or the prior fingerprint is missing.
- Preserved the fast validation-only path when the canonical data revision remains unchanged.
- Included the fingerprint in local website staging, package diagnostics and Verification while keeping FTPS report upload deferred.

## v42.9.1 - Automatic Website Report Prerequisites

- Made Generate Preview and Generate Production automatically ensure the complete public report package before website staging.
- Reused the manual package action's missing-or-presentation-stale detection, canonical report builders, reusable WebView2 batch printer and bounded artifact validation.
- Preserved fast validation-only behavior when every required report artifact already exists.
- Added website progress and export-log diagnostics for automatically rebuilt report types and catalog counts.
- Added Verification coverage for the shared async prerequisite flow while keeping FTPS report upload deferred.

## v42.9.0 - Public Website Report Portal

- Added catalog-driven local staging of all accepted public report HTML/PDF/metadata/assets into website exports.
- Added Preview `reports/index-test.html` and stable Production `reports/index.html` portal routes from one shared renderer.
- Added contextual opted-in MaterialID, comparison and manufacturer report links while keeping private MaterialIDs link-free.
- Replaced MaterialID-only public directory labels with full material names while retaining MaterialID as secondary traceability metadata.
- Added one shared `@media screen` dark theme across all six public report types and the portal while preserving light canonical PDF output.
- Increased Material Engineering radar grid, axis, label and comparison-line contrast in the dark screen theme without changing the light PDF theme.
- Made the one-click package automatically rebuild report types whose existing HTML predates the current shared presentation contract.
- Added complete artifact/dead-link validation, website manifest diagnostics and Preview/Production parity Verification.
- Kept the explicit FTPS publication file list unchanged; report upload remains deferred.

## v42.8.3 - Public Report PDF Layout Parity

- Added explicit print-only desktop grid overrides to Comparison, Manufacturer and Material Summary canonical HTML.
- Printed those wide portfolio reports in A4 landscape while retaining portrait output for per-MaterialID reports.
- Prevented responsive mobile rules from stacking PDF cards and charts or clipping wide engineering tables.
- Added Verification coverage for canonical print markers and report-specific page orientation.

## v42.8.2 - Public Report Bounded Multitasking

- Added four-worker bounded parallel validation across the public HTML/PDF/metadata artifact catalog.
- Validated both existence and non-zero file length using immutable report routes without concurrent SQLite, model or WPF access.
- Replaced the fixed per-PDF 350 ms delay with bounded document/font/image readiness polling and a short layout settle.
- Kept canonical WebView2 PDF printing sequential and STA-safe while making genuine multitasking visible in the package log.

## v42.8.1 - Public Report Batch Performance

- Reused one hidden WebView2 print host across the complete one-click missing-report PDF sequence.
- Removed repeated WebView2/window initialization while preserving sequential STA-safe canonical HTML-to-PDF printing.
- Added total package and per-report-type elapsed-time diagnostics to the Reports log.
- Preserved isolated printing for individual report buttons and made no report-data, route, website or FTPS changes.

## v42.8.0 - Public Engineering Report Package

- Added a canonical public portfolio index, manifest and JSON report catalog over all six accepted public report types.
- Added strict on-disk HTML/PDF/metadata completeness checks for every public MaterialID, comparison family and manufacturer route.
- Made the package action automatically invoke only the missing canonical report-type builders, including from an empty preview folder.
- Added dataset, comparison, manufacturer and MaterialID report directories without copying or recalculating individual reports.
- Preserved the portfolio root when Material Engineering previews are rebuilt by moving their standalone batch index to `materials.html`.
- Added typed catalog allowlist, safe-relative-route checks and an aggregate v42.8 Verification gate.
- Kept FTPS publication and website navigation integration deferred.

## v42.7.0 - Public Material Summary Report

- Added the stable `reports/material-summary/` canonical HTML/PDF preview route over public-approved MaterialIDs.
- Preserved accepted REPORT-110 coverage cards, native module coverage, material/manufacturer distributions and the full six-score material ledger.
- Added cross-links to existing public Material Engineering, Printing Recommendation and Test Session routes.
- Added a dedicated typed allowlist plus route, membership, parity and exclusion Verification gates.
- Kept FTPS report publication deferred.

## v42.6.0 - Public Printing Recommendation Report

- Added full per-MaterialID public REPORT-150 recommendation HTML/PDF previews.
- Preserved applications, strengths, limitations, trade-offs, workflow checks, guidance and six-axis profiles.
- Restricted alternatives to opted-in public MaterialIDs and kept exact printing settings explicitly `Not recorded`.
- Added Verification parity/settings-honesty gates without FTPS integration.

## v42.5.0 - Public Test Session Report

- Added stable per-MaterialID public Test Session HTML/PDF preview routes.
- Preserved REPORT-140 result-quality, validation, method/equipment and missing-provenance depth.
- Added a default-off SQLite `Public test details` approval for raw inputs and reviewed test notes.
- Excluded batch/lot, operational fields and unapproved details from the public projection.
- Added aggregate-only and approved-detail Verification Center probes without FTPS integration.
- Updated application identity to v42.5.0 PUBLIC-TEST-SESSION-REPORT.

## v42.4.0 - Public Manufacturer Report

- Established internal-to-public content parity as the standing report contract: preserve engineering depth and remove only explicitly non-public fields.
- Audited Material Engineering, Comparison and Manufacturer parity; restored Comparison coverage cards and materials/evidence context and added a combined Verification gate.
- Added stable public manufacturer portfolio routes and a combined local preview index.
- Restricted every portfolio, aggregate, chart and category position to opted-in MaterialIDs.
- Added a dedicated public manufacturer allowlist and safe-link contract without Supplier URL fallback.
- Added overall/consistency charts, category position and product-level engineering context.
- Expanded the public presentation to retain REPORT-130 coverage cards, public global rank, MSRP/video availability and full six-axis product profiles.
- Added Verification Center checks and kept FTPS report upload disabled.
- Updated application identity to v42.4.0 PUBLIC-MANUFACTURER-REPORT.

## v42.3.0 - Public Comparison Report

- Added stable public Material Family comparison preset routes under `reports/comparisons/`.
- Required explicit `Public reports` opt-in for every MaterialID included in a public comparison.
- Added a dedicated 18-field comparison allowlist and sensitive-field verification.
- Added local canonical HTML/PDF comparison preview generation without FTPS integration.
- Preserved the accepted REPORT-120 Overall, Tensile, Impact and Stiffness comparison chart suite in the public renderer.
- Preserved the accepted internal REPORT-120 engine and existing public Material Engineering Report.
- Updated application identity to v42.3.0 PUBLIC-COMPARISON-REPORT.

## v42.2.1 - Public Engineering Report Content Expansion

- Runtime acceptance confirmed the expanded canonical HTML/PDF report, complete radar labels and all-PASS Verification Center.

- Expanded the public Material Engineering Report from a compact safety foundation to substantive governed engineering content.
- Added Verified Material Summary averages, variation/CV, sample confidence and stiffness results plus score bars, six-axis selected/material/manufacturer radar, full metric positions, decision guidance, stronger alternatives, deterministic review, strengths, limitations, trade-offs, applications and peer context.
- Expanded the structural public allowlist from 21 to 38 top-level fields without exposing raw specimen rows or operational/internal data; internal engine/database diagnostics are omitted.
- Added the canonical `3dp-iceland-labs-logo-pdf.jpg` asset to public HTML and its print-matched PDF.
- Added Verification checks for rich content, JPEG branding and the v42.2.1 release gate.
- Fixed public radar labels and axis lines under Icelandic locale by emitting invariant SVG coordinates, and expanded the viewport so left-side labels remain complete, with a dedicated Verification guard.
- Updated application identity to v42.2.1 PUBLIC-REPORT-CONTENT.

## v42.2.0 - Canonical Public Material Selection

- Added a default-off `Public reports` checkbox to Materials for explicit per-MaterialID publication selection.
- Added additive SQLite `PublishPublicReports` storage while retaining backwards-compatible JSON loading; SQLite owns publication intent.
- Added stable Material Engineering HTML/PDF fields only for opted-in materials.
- Added public report actions to the shared Preview/Production website links renderer without changing the existing engineering chart population.
- Kept FTPS publication unchanged and excluded report packages until the complete public report portfolio is accepted.
- Added Verification checks for UI/mapping persistence, selected-versus-unselected link behavior, renderer integration and the v42.2 release gate.
- Corrected the shared Materials first-click handler so native checkbox columns toggle immediately and auto-save normally.
- Changed public preview generation from the current row to every active opted-in MaterialID, with one combined multi-material preview index.
- Updated application identity to v42.2.0 PUBLIC-MATERIAL-SELECTION.

## v42.1.0 - Public Report Publishing Foundation

- Added a local-only public Material Engineering Report preview workflow for the selected canonical MaterialID.
- Added stable static routing at `public-report-preview/reports/materials/{MaterialID}/` with canonical `index.html`, PDF printed from that HTML, public metadata, manifest and assets.
- Added a structural 21-field public allowlist. The public renderer never receives purchasing, operational stock, credentials, device paths, raw specimen rows or internal notes.
- Added a local preview index and an explicit Reports-tab `Build Public Report Preview` action; this build does not upload or mutate the production website.
- Added public methodology/whitepaper links, home-built equipment limitations, canonical MSRP and existing Verified Material Summary/governed score outputs.
- Added Verification checks for stable MaterialID routing, artifact links, allowlist enforcement, sensitive-field exclusion, methodology context, UI availability and the aggregate v42.1 release gate.
- Corrected public-link safety validation so `https://` URLs are not misclassified as Windows drive paths; failed checks now identify the exact forbidden token or device-path condition.
- Replaced generic sensitive-word matching with checks for actual serialized internal field names, operational HTML sections and device paths, allowing the report to explain that sensitive data is excluded without failing its own safety gate.
- Corrected the earlier measurement-tab release gate so a healthy low-priority warm-up still in progress is reported as PASS; an actual warm-up exception remains a Verification failure.
- Updated application identity to v42.1.0 PUBLIC-REPORT-PUBLISHING.

## v41.8.2 - Deferred Measurement Tab Warm-up

- Added low-priority first-use warm-up for the Tensile, Impact and Stiffness workspace visual trees after the Materials view has rendered.
- Realizes each measurement DataGrid separately on the WPF UI thread while restoring the user's current workspace selection before rendering can present an intermediate tab.
- Preserved the improved initial Materials startup path; measurement warm-up runs only after higher-priority startup and UI work.
- Added per-tab startup timings, Verification coverage and an aggregate v41.8.2 release gate.
- Updated application identity to v41.8.2 MEASUREMENT-TAB-WARMUP.

## v41.8.1 - Startup Refresh Coalescing

- Fixed the measured startup bottleneck where bulk loading 200 canonical Materials queued approximately 201 identical downstream UI refresh callbacks.
- Suppressed per-row collection refresh scheduling during bulk replacement and replaced it with one coalesced Background-priority refresh.
- Preserved Materials filters, Inventory choices/summary, measurement identity synchronization and deferred engineering intelligence through the same existing refresh operations.
- Added timing and Verification coverage for the consolidated native Material collection refresh.
- Updated application identity to v41.8.1 STARTUP-REFRESH-COALESCING.

## v41.8.0 - Startup Performance Instrumentation

- Added timestamped startup phase measurements from application startup through splash rendering, MainWindow construction, first usable Materials rendering and deferred engineering intelligence.
- Added individual timings for canonical Materials, measurement workspaces and secondary Manufacturers, Inventory, Experimental, Purchasing, Website, AI and Video modules.
- Added a Startup Performance section to System Diagnostics, including process/instrumentation timestamps and guidance for separate Debug, cold Release and warm Release comparisons.
- Added Verification Center coverage and an aggregate v41.8.0 release gate for the instrumentation contract.
- Preserved the existing startup order, SQLite ownership, UI-thread binding and all data workflows; this measurement build does not introduce concurrency or lazy initialization yet.
- Updated application identity to v41.8.0 STARTUP-INSTRUMENTATION.

## v41.7.8 - Combined Engineering Report Package

- Added `Export Engineering Package` alongside the single-report export action.
- The combined export writes all six accepted engineering reports into one timestamped package without changing the currently selected report in the UI.
- Each numbered report subfolder contains its own canonical `report.html`, PDF printed from that HTML, text preview, metadata, manifest and shared assets.
- Added a package-level `index.html` with direct HTML/PDF/metadata links, plus a package manifest and JSON metadata file.
- Preserved each report's accepted `Selected Material Only` or `All Visible Materials` scope contract instead of merging their data or calculations.
- Added unique package-folder collision handling so repeated exports never overwrite an earlier package.
- Added Verification Center checks for the six-report definition set, index links, manifest, metadata, export control and the aggregate v41.7.8 release gate.
- Updated application identity to v41.7.8 ENGINEERING-REPORT-PACKAGE.

## v41.7.7 - Report Portfolio: Printing Recommendation

- Added a distinct `REPORT-150` Printing Recommendation Report instead of the generic material-report fallback.
- `Selected Material Only` now produces governed application guidance, engineering strengths, limitations, trade-offs, decision guidance, print-workflow checks and stronger same-family alternatives.
- `All Visible Materials` produces a recommendation ledger over the exact current Materials-tab search/filter scope.
- Preserved canonical MaterialID and MSRP through the shared ranking projection so report rows and alternatives do not rely on display-name matching.
- Added explicit settings honesty: the report never invents nozzle/bed temperature, speed, cooling, drying or enclosure values and directs users to manufacturer/printer validation.
- Kept Video Planner, YouTube and content-planning hooks out of the report contract.
- Added `REPORT-150` Verification Center identity/scope checks and the aggregate v41.7.7 release gate.
- Updated application identity to v41.7.7 REPORT-PORTFOLIO-PRINTING-RECOMMENDATION.

## v41.7.6 - Report Portfolio: Test Session

- Added a distinct `REPORT-140` Test Session Report instead of the generic material-report fallback.
- `Selected Material Only` now produces detailed MaterialID-linked tensile, impact and stiffness traceability with specimen counts, averages, standard deviations, CV, confidence/completeness, validation state, raw native inputs and test notes.
- `All Visible Materials` produces a test-record coverage ledger over the exact current Materials-tab search/filter scope.
- Added governed method/equipment context from native Settings Manager constants without recalculating results in the report layer.
- Added an explicit traceability boundary: dedicated SessionID, test timestamp, operator, printer/slicer profile and environmental fields are marked `Not recorded` because they do not yet exist in the canonical SQLite test schema.
- Added `REPORT-140` Verification Center identity/scope checks and the aggregate v41.7.6 release gate.
- Updated application identity to v41.7.6 REPORT-PORTFOLIO-TEST-SESSION.

## v41.7.5 - Report Portfolio: Manufacturer

- Added a distinct `REPORT-130` Manufacturer Report instead of the generic material-report fallback.
- `Selected Material Only` now uses the selected material to identify its manufacturer, then expands to that manufacturer's complete active canonical portfolio.
- `All Visible Materials` reports the exact current Materials-tab filtered scope and supports one or multiple manufacturers without replacing the filter set.
- Added manufacturer portfolio coverage, product-line and material-type breadth, verified-result and complete-profile counts, MSRP/video availability, average engineering profile and strongest material/axis context.
- Added global manufacturer positioning and category position by base material from existing governed engineering scores, without recalculating measurements in the report layer.
- Added product-level engineering context with canonical MaterialID, test coverage, evidence coverage, MSRP, product links, video links and honest `n/a` values.
- Selected-scope reports now identify the source material explicitly and highlight it in the expanded manufacturer product table.
- Corrected the selected-source MaterialID lookup so the selected product marker and row highlight are emitted in exported HTML/PDF.
- Renamed the ambiguous Manufacturer Report `Evidence` column to `Engineering axes`; values such as 5/5 describe available tensile, impact, stiffness, consistency and layer-adhesion axes rather than measurement counts.
- Added `REPORT-130` Verification Center identity/scope checks and the aggregate v41.7.5 release gate.
- Updated application identity to v41.7.5 REPORT-PORTFOLIO-MANUFACTURER.

## v41.7.4 - Concise Report Package Naming

- Simplified exported report folder names to `report-name-yyyyMMdd-HHmmss`.
- Removed duplicated `3dpiceland`, report key, `pdf` and repeated report-title segments.
- Example: `comparison-report-20260721-231416` instead of `3dpiceland-comparison-pdf-20260721-231416-comparison-report`.
- Added a Verification Center naming-contract check and aggregate v41.7.4 release gate.
- Updated application identity to v41.7.4 REPORT-PACKAGE-NAMING.

## v41.7.3 - Report Portfolio: Comparison

- Added distinct `REPORT-120` Comparison Report content instead of the generic material-report fallback.
- `Selected Material Only` now treats the chosen material as a highlighted comparison anchor and selects up to five visible peers, preferring the same base material before closest overall-score distance.
- `All Visible Materials` compares the exact canonical Materials-tab filtered scope and preserves unscored materials with honest `n/a` values.
- Added engineering-axis leaders, overall/tensile/impact/stiffness charts, test-coverage and evidence-axis context, canonical MSRP USD/kg and a full side-by-side comparison table.
- Added explicit scope/methodology language stating that score deltas are comparative context, not statistical confidence or proof of fitness.
- Added Verification Center checks for selected-anchor behavior, peer selection, all-visible behavior, distinct REPORT-120 identity and the aggregate v41.7.3 release gate.
- Updated application identity to v41.7.3 REPORT-PORTFOLIO-COMPARISON.

## v41.7.2 - Canonical Material Projection

- Removed the application-wide `_materialsView` field and the hidden legacy Materials import-cache tab.
- Made the native SQLite-backed Materials collection and canonical MaterialID set the only runtime material universe.
- Migrated analytics, rankings, category rankings, awards, Video Planner, recommendations, Dashboard Insights, YouTube Research, AI collections/sessions, report scope and website export to the canonical visible/active material projections.
- Removed legacy fallback counts and selection paths; active, archived and visible totals now come from the native Materials view.
- Rebuilt all secondary material filter lists from active native records after startup and material collection changes.
- Deferred secondary filters and intelligence consumers until after the main window is visible, preventing canonical refresh work from extending the splash-screen startup phase.
- Kept imported workbook tables bounded to ingestion and transition synchronization; they no longer own runtime scope, identity or counts.
- Added Verification Center invariants for unique active/visible MaterialIDs, visible-subset parity and removal of the legacy tab, plus the aggregate v41.7.2 release gate.
- Updated application identity to v41.7.2 CANONICAL-MATERIAL-PROJECTION.

## v41.7.1 - Report Portfolio: Material Summary

- Switched report scope from the stale legacy material projection to the filtered native Materials view backed by canonical SQLite MaterialIDs.
- `All Visible Materials` now follows the search and filters currently applied on the Materials tab, while the report total records all active native materials.
- Added distinct `REPORT-110` Material Summary content for identity, test coverage, engineering-axis coverage and high-level verified results.
- Added complete, partial and no-verified-evidence coverage states, a recorded Materials-tab filter/search scope, selected-material identity details and methodology/whitepaper source links.
- Replaced internal `verified evidence` wording with plain verified-test-result language and added safe clickable video-review links to selected identity and the scoped material table.
- Corrected REPORT-110 coverage so fully/partially tested and tensile/impact/stiffness counts come from native Verified Material Summary modules rather than legacy score availability.
- Added a native `MaterialResults` scoring overload so report scores and coverage share the same native measurement summary, plus Verification parity checks against native Materials test flags.
- Clarified that the text preview shows only the first 10 materials while the exported report includes the full report scope.
- Replaced the ambiguous split package/PDF actions with `Export Current Report`, which always writes canonical HTML, PDF, text, metadata, manifest and shared assets.
- Added Verification Center checks for canonical native scope, Material Summary identity and the aggregate v41.7.1 release gate.
- Updated application identity to v41.7.1 REPORT-PORTFOLIO-SUMMARY.

## v41.6.0 - Internal Repeatability Calibration

- Added one canonical `ConsistencyCalibrationService` for the 3DPIceland internal comparative repeatability scale.
- Preserved the established consistency formula: `100 - average tensile/impact CV% - incomplete-sample penalty`.
- Standardized score labels: 90 excellent, 85 very good, 80 good, 70 moderate, 60 low and below 60 very low repeatability.
- Moved summary-level CV review to 30% and the explicit high-variation boundary to 40%.
- Replaced the conflicting 4/8/13/20 whitepaper graph and advisor thresholds with the internal score scale.
- Updated app reliability cards, Engineering Advisor, report handoffs, website tooltips, Methodology portal and whitepaper to share the same interpretation.
- Fixed Selected Material Engineering Reports so the chosen material's matching Verified Material Summary reaches repeatability and outlier analysis instead of reporting it as unavailable.
- Reconciled report repeatability labels with the existing canonical consistency profile so incomplete-sample penalties and ranking scores cannot produce a second conflicting score in the same report.
- Replaced the obsolete v36 report header with the current platform version for traceability.
- Removed Video Planner hook text from manufacturer-facing Material Engineering Reports because recommended applications and decision guidance already provide the governed usage interpretation.
- Split the Engineering radar legend into selected material, named material-family average and named manufacturer average with distinct line styles.
- Renamed the misleading `AI Engineering Review` heading to `Data-driven Engineering Review` and disclosed that the prose is generated locally by deterministic rules without an external AI or LLM.
- Documented impact-pointer temperature/fastener sensitivity, the tensile 7–8 N low-force floor and stiffness 10–15 degree repeat variation.
- Added pre-test equipment checks and explicit wording that the scale is not an industry standard or accredited accuracy statement.
- Added Verification Center probes for the observed 7.8% -> 92.2 and 19.4% -> 80.6 mappings plus an aggregate v41.6 release gate.
- Updated application identity to v41.6.0 INTERNAL-REPEATABILITY-CALIBRATION.

## v41.5.0 - Governed Intelligence Handoffs

- Added `EngineeringIntelligenceHandoffService` to compose existing advisor, repeatability, context, peer-position and alternative outputs without recalculation.
- Added the governed source statement to canonical Material Engineering Report HTML; PDF continues to print from that same HTML.
- Added a whitepaper section documenting report and Video Planner calculation boundaries.
- Recommendation-created Video Planner ideas now carry canonical MaterialID, the existing engineering score axes and the governed context into the persistent queue.
- Added backwards-compatible `MaterialId` storage to `VideoIdeaQueue`.
- Extended Material Engineering Report payload verification and Verification Center with v41.5 handoff gates.
- Fixed Selected Material Only reports to follow the material currently displayed in Material Detail instead of a stale selection retained by another materials grid.
- Added the selected material name beside the report scope selector and refresh the selected-material preview when the displayed material changes.
- Replaced the obsolete PNG report branding with the approved `3dp-iceland-labs-logo-pdf.jpg` asset in canonical HTML and PDF output.
- Updated application identity to v41.5.0 GOVERNED-INTELLIGENCE-HANDOFFS.

## v41.4.0 - Manufacturer & Category Positioning

- Added manufacturer and category peer positioning to Recommendation Detail.
- Added the same peer positioning to the purple Selected Material Intelligence card so it follows the active MaterialID independently of the global leader selection.
- Added rank, comparable material count and group-average comparison for both contexts.
- Scoped positioning to unique MaterialIDs in the active filtered recommendation dataset.
- Reused existing `EngineeringScoreProfile.OverallScore` values without recalculating engineering measurements or score axes.
- Added explicit unavailable states for missing manufacturer, category or overall-score evidence.
- Added the same governed positioning context to the reusable ChatGPT prompt.
- Added Verification Center probes and an aggregate v41.4 release gate.
- Updated application identity to v41.4.0 MANUFACTURER-CATEGORY-POSITIONING.

## v41.3.0 - Price, Inventory & Manufacturer Context

- Added a cross-context intelligence section to Recommendation Detail.
- Added canonical MSRP availability sourced from the existing Materials pricing field.
- Added stock status, linked spool count, remaining weight and storage context sourced from `InventoryEngineService` results.
- Added manufacturer country, engineering focus and strengths sourced from active SQLite manufacturer records.
- Added the same governed context to the reusable ChatGPT prompt.
- Added Verification Center source-boundary, deterministic interpretation, UI and aggregate v41.3 release gates.
- Fixed canonical MSRP resolution so an empty native Materials MSRP remains unavailable instead of falling back to landed cost or a stale legacy projection.
- Replaced the internal-facing `Canonical MSRP` UI wording with the clearer `Public MSRP reference` label.
- Updated application identity to v41.3.0 ENGINEERING-CONTEXT-INTELLIGENCE.

## v41.2.0 - Consistency & Outlier Intelligence

- Added `EngineeringConsistencyService` as a deterministic interpretation layer over Verified Material Summary CV and sample-count outputs.
- Added repeatability status, average/highest CV, measurement-set coverage and adequate-sample coverage to Recommendation Detail.
- Added a dedicated Selected Material Intelligence card that follows the active MaterialID even when that material is not present in a global Top 3 recommendation list.
- Fixed refresh precedence so the currently displayed Material Detail remains canonical and cannot be overwritten by a stale selection retained in another materials grid.
- Relabelled performance and application lists as global rankings so their scope is no longer confused with the selected Material Detail record.
- Added summary-level variation review flags for tensile and impact orientations using the documented CV interpretation bands.
- Kept specimen-level outlier decisions explicit and honest: high CV triggers review but never removes a value or claims an individual outlier without traceable raw-sample and failure-note evidence.
- Added consistency/outlier context to the reusable ChatGPT prompt while preserving existing recommendation scores and native engineering calculations.
- Added Verification Center contracts for the Verified Material Summary boundary, deterministic CV interpretation, high-variation review, limited evidence, selected-material binding, UI coverage and the aggregate v41.2 release gate.
- Updated application identity to v41.2.0 CONSISTENCY-OUTLIER-INTELLIGENCE.

## Operational validation - Production FTPS Publishing (2026-07-21)

- Completed the previously pending live operational validation of explicit FTPS publishing against the production web server.
- Confirmed TLS certificate validation with a production Let's Encrypt certificate for `www.iskort.is` and encrypted explicit FTPS on port 21.
- Confirmed passive-mode transfer, timestamped remote backup creation and successful replacement of the live website package.
- Confirmed the deployed `manufacturers/index.html` compatibility redirect opens the canonical `index.html#manufacturers` portal route.
- No application code, release identity, database schema or engineering calculations changed; this entry records production validation of the existing v40.18.1 publishing workflow.

## v41.1.0 - Comparable Alternatives & Hidden Gems

- Added comparable-alternative discovery inside each active filtered recommendation group using the existing recommendation scores and EngineeringScoreProfile axes.
- Added canonical MSRP USD/kg context from native material records, with the established landed-cost compatibility fallback.
- Added value hidden gems when an alternative retains comparable recommendation performance at a materially lower price per kilogram.
- Added specialist alternatives that disclose the strongest axis gain and the clearest trade-off against the selected material.
- Extended Recommendation Detail with an alternatives table containing type, material, score, MSRP, reason, gain and trade-off.
- Removed the obsolete hard-coded Yasin Playlist Discovery prototype from Recommendation Detail; the live data-driven Playlist Discovery under YouTube Research remains canonical.
- Corrected startup hydration so price-aware Recommendation, Video Planner and YouTube Research surfaces refresh after native SQLite material pricing has loaded, without requiring a filter change.
- Added the same coalesced refresh after native material pricing edits and undo operations.
- Added the same deterministic alternative context to the reusable ChatGPT prompt.
- Added Verification Center contracts for context isolation, value discovery, specialist trade-offs, UI availability, startup pricing hydration and the aggregate v41.1 gate.
- Updated application identity to v41.1.0 COMPARABLE-ALTERNATIVES-HIDDEN-GEMS.

## v41.0.1 - Advisor Locale Verification Fix

- Corrected the advisor comparison verification to validate structured numeric deltas instead of culture-formatted display text.
- Exposed comparison score delta and clearest axis lead/trade-off as deterministic advisor output fields for verification and future consumers.
- Preserved localized UI formatting, including Icelandic decimal commas, without weakening the numeric contract.
- Updated application identity to v41.0.1 ADVISOR-LOCALE-VERIFICATION-FIX.

## v41.0.0 - Explainable Engineering Advisor

- Added a deterministic Engineering Advisor service that consumes existing engineering score profiles without recalculating native measurements or normalized score axes.
- Added evidence summaries, strongest and weakest available axes, explicit missing-evidence caveats and an evidence-coverage indicator that is not presented as statistical confidence.
- Added comparison explanations against the closest ranked alternative, including recommendation-score delta and the clearest axis lead or trade-off.
- Extended Recommendation Detail and the reusable ChatGPT prompt with the governed advisor context while keeping any future API integration optional and non-canonical.
- Added Verification Center checks for deterministic evidence, comparison behavior, missing-data honesty, UI availability and a v41 advisor release gate.
- Updated application identity to v41.0.0 EXPLAINABLE-ENGINEERING-ADVISOR.

## v40.20.1 - Pricing Filter Synchronization Fix

- Corrected the Pricing & Value mirror controls to publish through the canonical `input` event used by the Filament Database filter engine.
- Added the same click-to-toggle interaction to Pricing multi-select controls, allowing several values to remain selected without Ctrl/Cmd.
- Preserved bidirectional state synchronization so filters selected on either portal tab remain visible and active on the other.
- Added Verification Center coverage for canonical input propagation and multi-select toggle behavior.
- Replaced the v40.20.0-specific release-identity predicate with metadata alignment across BuildInfo, assembly version and informational version, so governed patch releases validate without weakening identity checks.
- Updated application identity to v40.20.1 PRICING-FILTER-SYNC-FIX.

## v40.20.0 - Platform Integration & Release Readiness

- Added deterministic Website Preview/Production renderer-parity verification using the same canonical SQLite template, data path and portal transform.
- Added release-contract validation for all five website routes, build identity, mode-aware manufacturer redirects and Preview/Production safety markers.
- Added a complete export-package contract covering the main HTML, manufacturer redirect and methodology whitepaper.
- Added the methodology whitepaper path to Preview and Production export manifests.
- Added a single v40 local integration release gate spanning Engineering, Experimental, Website, Reporting, workspace order and release identity.
- Removed obsolete always-PASS verification statements and stale v34.3.0 release wording.
- Corrected the Pricing visual-parity contract after the compact lower filter row gained its combined CSS class.
- Corrected Preview/Production parity normalization to remove the explicit generated header wherever it appears after governed website markers, instead of assuming it is the first line.
- Added actionable parity diagnostics with the first differing character and output lengths if the renderer contract fails again.
- Resolved all 12 nullable-analysis sites reported twice by the WPF build pipeline; Debug and Release now complete with 0 warnings and 0 errors.
- Kept live FTPS deployment validation explicitly outside the local PASS gate while passive ports remain an external network dependency.
- Updated application identity to v40.20.0 PLATFORM-RELEASE-READINESS.

## v40.19.1 - Pricing & Value Portal Tab

- Consolidated the conflicting v36–v44 roadmap lists into one strategic Master Roadmap, reconciled the two v39 definitions, recorded features delivered ahead of their original milestone and retired the duplicate roadmap narrative.
- Added a dedicated `#pricing` website tab beside Filament Database.
- Moved Pricing & Value Explorer, Performance vs Price and Value Rankings out of the bottom of the database page and into the focused pricing surface.
- Added matching pricing-tab filters synchronized bidirectionally with the canonical Filament Database filter state.
- Reused the Filament Database filter card, grid, controls, helper text and reset styling for visual continuity between tabs.
- Aligned both filter cards to the same eight-column desktop layout: Chart mode through Product line on top, Sort/Search at lower left, and MSRP range with Pricing availability bottom-aligned at lower right; Pricing now mirrors Chart mode and Sort mode as well.
- Replaced verbose per-filter explanations with one concise multi-select instruction and removed redundant MSRP and availability helper text.
- Displayed the multi-select instruction once beneath Base material and increased all multi-select heights by approximately 20 percent.
- Reorganized the compact lower filter row with Reset above Search, Sort between Search and MSRP, and narrower proportional controls.
- Increased the multi-select filter height by a further 25 percent for easier scanning and selection.
- Reordered the desktop workspace for daily use: Material Detail now stays beside Materials, while Manufacturers, Purchase Orders, Inventory and Experimental Testing follow Website Export.
- Removed the obsolete "About the methodology" summary from the bottom of Filament Database now that the governed Methodology tab is canonical.
- Preserved existing pricing data, element identities, calculations, interactive charts and Preview/Production rendering path.
- Added Verification Center coverage for pricing-section placement, hash navigation and synchronized filter controls.
- Updated application identity to v40.19.1 PRICING-VALUE-PORTAL-TAB.

## v40.19.0 - Experimental Website Analytics

- Replaced the basic Experimental Lab website table renderer with a governed Experimental Website payload and renderer service.
- Added responsive charts for parameter vs tensile/layer adhesion, impact, stiffness, combined performance score and baseline-normalized comparison.
- Added series selection, dashboard completion/baseline/quality summaries, CV context and accessible result tables.
- Preserved native calculation ownership: browser JavaScript visualizes persisted Experimental Results and ExperimentalAnalyticsService output without engineering formulas.
- Added Verification Center gates for canonical identities, baseline safety, finite values, ranking parity, chart payload coverage and a deterministic two-run chart contract probe.
- Updated application identity to v40.19.0 EXPERIMENTAL-WEBSITE-ANALYTICS.

## v40.18.1 - Explicit FTPS Publishing Fix

- Corrected the deployment protocol from SFTP/SSH to FTP with required explicit TLS on port 21.
- Uses passive data connections and refuses to fall back to unencrypted FTP.
- Validates the server TLS certificate through the Windows trust chain.
- Replaced SSH.NET with .NET 9-compatible FluentFTP 54.2.0 and updated third-party notices.
- Preserved Windows Credential Manager password protection, production-file checks, timestamped remote backups, staged uploads, size validation and rollback handling.
- Updated application identity to v40.18.1 EXPLICIT-FTPS-PUBLISHING-FIX.

## v40.18.0 - Secure SFTP Website Publishing

- Added Test Connection and Publish Website actions to Website Export for `[private-ftps-identity-removed]@www.iskort.is:22`.
- Added first-use SSH host-key fingerprint approval and strict fingerprint matching on later connections.
- Stores the SFTP password in Windows Credential Manager only after a successful verified connection; credentials never enter SQLite, Git or workflow-preferences JSON.
- Publishing requires the generated Production `index.html`, `manufacturers/index.html` and methodology whitepaper PDF.
- Copies existing remote files into a timestamped `/backups/website_*` folder before replacement.
- Uploads and size-validates all files under unique temporary names before changing live files.
- Attempts automatic rollback from the remote backup if live replacement fails.
- Added SSH.NET 2025.1.0 with third-party MIT license documentation.
- Updated application identity to v40.18.0 SFTP-WEBSITE-PUBLISHING.

## v40.17.4.4 - Website Export Folder Persistence

- Website Export now saves the selected website root folder in the existing local workflow preferences.
- The last valid folder is restored automatically when the application starts again.
- Folder selection is persisted immediately instead of relying only on a clean application shutdown.
- Missing or unavailable saved folders are ignored safely, preserving the existing database-folder fallback.
- Updated application identity to v40.17.4.4 WEBSITE-EXPORT-FOLDER-PERSISTENCE.

## v40.17.4.3 - Manufacturer Relative Redirect Fix

- Changed the Manufacturers Preview redirect to `../index-test.html#manufacturers`, so local preview opens the newly generated main preview rather than the currently deployed website.
- Changed the Manufacturers Production redirect to `../index.html#manufacturers`, keeping deployment independent of domain and installation path.
- Retained `https://iskort.is/3dp/index.html#manufacturers` as canonical metadata only.
- Extended export validation to verify both mode-specific redirect targets and the canonical URL.
- Updated application identity to v40.17.4.3 MANUFACTURER-RELATIVE-REDIRECT-FIX.

## v40.17.4.2 - Manufacturer Redirect Export Cleanup

- Removed the separate Manufacturers Preview and Manufacturers Production actions from Website Export.
- Retired the separate manufacturers-page export workflow; the canonical Manufacturers section remains inside the main website.
- Main Preview now creates `manufacturers/index-test.html` as a redirect to `https://iskort.is/3dp/index.html#manufacturers`.
- Main Production now creates `manufacturers/index.html` with the same redirect and backs up an existing file before replacement.
- Added meta-refresh, JavaScript redirect, canonical-link and clickable fallback coverage.
- Added export validation, manifest, diagnostics and logging visibility for the redirect companion file.
- Updated application identity to v40.17.4.2 MANUFACTURER-REDIRECT-EXPORT-CLEANUP.

## v40.17.4.1 - Manufacturer Terminology Verification Fix

- Fixed a false Verification Center failure introduced when the v40.17.4 form added `manufacturer-cta-row` and `manufacturer-cta-primary` class names.
- Changed the terminology gate to detect only the exact obsolete `manufacturer-cta` class token.
- Added a positive assertion that the current manufacturer submission CTA remains present after terminology cleanup.
- Preserved the v40.17.4 form, email handoff, SQLite data, calculations and website output unchanged.
- Updated application identity to v40.17.4.1 MANUFACTURER-TERMINOLOGY-VERIFICATION-FIX.

## v40.17.4 - Manufacturer Material Submission Workflow

- Added a structured material-testing submission form to the canonical Manufacturers portal.
- Captures company, contact, material, product-line, colour, spool, quantity, product-page, datasheet and testing-goal details.
- Requires explicit acknowledgement that testing and publication are independent and data-driven.
- Generates a browser-side `3DPI-YYYYMMDD-XXXXXXXX` reference ID for each enquiry.
- Prepares an encoded email to `iskort@iskort.is` without uploading or storing form data on the server.
- Added Copy Submission Details as a fallback when the visitor has no configured local email application.
- Added responsive layout, native browser validation, accessible status feedback and clear privacy/delivery guidance.
- Added Verification Center gates for form fields, email handoff, copy fallback, absence of a server API and Preview/Production renderer parity.
- Preserved SQLite as Single Source of Truth and made no changes to material results, calculations, reports or whitepaper generation.
- Updated application identity to v40.17.4 MANUFACTURER-MATERIAL-SUBMISSION-WORKFLOW.

## Repository layout and generated-output cleanup

- Consolidated the nested `App/.gitignore` rules into the canonical repository-root `.gitignore`.
- Moved line-ending and binary-file attributes from `App/.gitattributes` to a repository-root `.gitattributes` so they apply consistently to source and documentation.
- Cleared accumulated local output from `App/.vs`, `App/FilamentDbApp/bin` and `App/FilamentDbApp/obj`; active Visual Studio tooling may immediately recreate small ignored cache files.
- Retained the documentation SVG assets pending a future whitepaper/export asset review.
- No application source, SQLite schema, calculations or publication behavior changed.

## Repository hygiene - generated-file protection

- Added a root `.gitignore` for Visual Studio state, .NET build/test/publish output, local SQLite data, environment overrides, logs, backups and local release archives.
- Removed the already tracked `.vs` workspace cache from version control without deleting the local developer copy.
- Prevents local executable builds and machine-specific files from being included in future commits by default.
- No application source, SQLite schema, calculations or publication behavior changed.

## Repository licensing update - GPL-3.0-only

- Relicensed the original 3DPIceland Engineering Platform source code from MIT to GNU General Public License v3.0 only (`GPL-3.0-only`).
- Moved the canonical full license text to the repository-root `LICENSE` file so GitHub and source distributions can identify it consistently.
- Added explicit project license metadata to the .NET project file.
- Added the GPL identity, no-warranty notice and license-file location to the application's About dialog.
- Included `LICENSE` and `THIRD-PARTY-NOTICES.md` in build output for redistributable packages.
- Added a third-party dependency license inventory; bundled and restored dependencies retain their own licenses and notices.
- Updated the README and package-structure documentation to distinguish the project license from third-party component licenses.
- No application behavior, SQLite schema, calculation, report, whitepaper or website-output changes.

## v40.17.3 - Manufacturer Outreach & Submission Portal

- Aligned the participating-manufacturers heading with the full Manufacturers portal width.
- Replaced descriptive capability tiles with live Verified Material Summary coverage for tensile, impact, stiffness and layer adhesion, plus canonical platform visibility counts.
- Corrected manufacturer `Tested` counts so product/review URLs can no longer make an untested material appear tested.
- Reframed the top of the Manufacturers website around independent testing and manufacturer participation.
- Added a four-step material submission workflow and a clear email CTA for manufacturer enquiries.
- Added methodology and Engineering Whitepaper links directly beside the submission action.
- Added live material and manufacturer scope, plus the verified 150+ platform-check baseline.
- Added platform capability cards for tensile, impact, stiffness, layer adhesion, manufacturer comparisons, reports, website visibility and relevant YouTube exposure.
- Added a dedicated participation-benefits section, including independent exposure, cross-brand comparability, rankings, long-term discoverability and no paid-placement requirement.
- Preserved the SQLite-backed manufacturer directory and existing engineering intelligence below the new outreach content.
- Updated application identity to v40.17.3 MANUFACTURER-OUTREACH-SUBMISSION-PORTAL.

## v40.17.2 - Manufacturer Best Value Display Detail

- Replaced the opaque Best Value ratio-only line with user-facing pricing context.
- Best Value now displays MSRP USD/kg, Engineering Score and Value Score together.
- The ranking calculation and canonical SQLite MSRP source remain unchanged.
- No changes to SQLite schema, Material Summary, Reports or Whitepaper.

## v40.17.2 - Manufacturer Best Value Pricing Source Fix

- Fixed Manufacturer Engineering Intelligence so **Best Value** reads canonical SQLite `MsrpUsdPerKg` by `MaterialID`.
- Added `LandedCostUsdPerKg` and projected DataRow column aliases only as backwards-compatible fallbacks.
- Aligned the manufacturer value calculation with the public Website Pricing & Value definition: overall engineering score divided by MSRP USD/kg.
- No schema, measurement, report, whitepaper, or material calculation changes.

## v40.17.0 - Manufacturer Engineering Intelligence

- Added verified manufacturer engineering intelligence to the native website Manufacturers tab.
- Each manufacturer now exposes strongest tensile, impact and stiffness materials, best layer adhesion, best overall profile and best value when pricing is available.
- Added complete/partial engineering coverage, average overall score, Top 3 materials and material-family coverage.
- All values are generated from SQLite-backed materials, verified Material Summary results and the canonical EngineeringScoreProfile.
- Added Verification Center coverage for the manufacturer intelligence renderer.

## v40.16.2 - Manufacturer Selection Action Fix

- Duplicate, Archive/Restore and Delete now resolve the active manufacturer from SelectedItem, CurrentItem, CurrentCell or SelectedCells.
- Manufacturer actions now work after selecting any editable cell, matching the grid's CellOrRowHeader selection mode.
- Added clear status feedback when no manufacturer is selected.
- Archive/Restore refresh is deferred until the active DataGrid edit transaction is complete.
- No changes to SQLite schema, website payload, calculations, reports or whitepaper generation.

## v40.16.1 - Manufacturer Website Source Sync Fix

- Manufacturers portal now consumes the native SQLite-backed material collection instead of the potentially stale legacy Materials DataTable.
- Material totals and manufacturer groupings now update immediately after native material additions.
- Active SQLite manufacturer profiles are included even when they do not yet have linked materials.
- Preserved the canonical website DATA pipeline, legacy standalone manufacturers export, and all reporting/whitepaper workflows.

## v40.16.0 - Native Manufacturers Website

- Replaced the placeholder For Manufacturers portal page with a native Manufacturers tab in the canonical single-file website export.
- Generates manufacturer cards from active SQLite manufacturer profiles and canonical material rows.
- Adds live material counts, tested coverage, material-family counts, product-line tags, manufacturer metadata, profile content, website links and review links.
- Preserves the separate legacy manufacturers export for backwards compatibility while making the main website portal the preferred publication surface.
- Added Verification Center gates for the native manufacturers portal and SQLite profile binding.
- No changes to measurement calculations, Material Summary, reporting or database schema.

## v40.15.3 - Manufacturer Edit Transaction Safety

- Removed the Manufacturers grid `CellEditEnding` refresh that attempted to refresh the active `ICollectionView` while the DataGrid was still committing its edit transaction.
- Prevents `InvalidOperationException` when moving directly from one editable manufacturer cell to another.
- Preserves direct cell editing, PropertyChanged auto-save, search filtering, archive/restore, duplicate and delete workflows.
- No SQLite schema or website payload changes.

## v40.15.2 - Manufacturer Grid Editability Fix

- Explicitly enables editing on the Manufacturers DataGrid.
- Uses CellOrRowHeader selection and the proven first-click editor workflow.
- Adds BeginningEdit and PreparingCellForEdit integration for consistent direct cell editing.
- Preserves SQLite auto-save, CRUD and website export behavior.

## v40.15.1 - Manufacturer Filter Build Fix

- Fixed the MainWindow compile error caused by the new manufacturer view filter method sharing the generated XAML field name `ManufacturerFilter`.
- Renamed the native Manufacturers tab predicate to `ManufacturerProfileFilter`.
- Preserved the legacy hidden Materials import-cache ComboBox named `ManufacturerFilter` and all existing filtering behavior.
- No SQLite schema, manufacturer data model, website payload or export workflow changes.

## v40.15.0 - Manufacturer Knowledge Platform

- Expanded the native SQLite Manufacturers entity into a full knowledge profile.
- Added the Manufacturers WPF manager with CRUD, archive/restore, search, filtering and auto-save.
- Enriched manufacturer website payloads with native profile content while preserving material-derived counts and links.
- Increased SQLite schema governance to version 21.
- Preserved existing website preview/production export compatibility.

## v40.14.5 - Whitepaper Logo Rendering Fix
- Replaced the PDF-specific logo asset with the newly supplied 801 x 482 baseline JPEG.
- Removed the previously generated/corrupted PDF logo image from the whitepaper asset path.
- Preserved the existing `3dp-iceland-labs-logo-pdf.jpg` asset contract so the cover, running header and verification pipeline continue to use the same canonical path.
- Confirmed the replacement JPEG matches the native PDF renderer's fixed 801 x 482 image dimensions and RGB JPEG embedding path.
- No SQLite schema, calculations, Material Summary, Website payload, report model or whitepaper layout changes.
- Updated application identity to v40.14.5 WHITEPAPER-LOGO-RENDERING-FIX.

## v40.14.4 - Engineering Whitepaper Professional Edition
- Converted the whitepaper to a white/light-gray print-ready engineering handbook theme.
- Fixed body text entering the running header by introducing a reserved header zone and tighter pagination threshold.
- Integrated the newly supplied 3DPIceland Labs logo on the cover and all standard pages.
- Added professional cover, contents, typography, spacing, callouts, engineering table, vector architecture diagram and explanatory confidence graph.
- Added reusable SVG source figures under `Assets/Documentation/`.
- Preserved the canonical SQLite -> native calculations -> verified Material Summary -> publication architecture.
- Updated application identity to v40.14.4 ENGINEERING-WHITEPAPER-PROFESSIONAL-EDITION.

## v40.14.3 – Engineering Whitepaper First Edition

- Replaced the short proof-of-concept whitepaper content with a full engineering-methodology first edition.
- Added 16 controlled chapters covering scope, philosophy, printing, specimens, tensile/layer adhesion, impact, stiffness, statistics, confidence, data architecture, interpretation, limitations, QA, future work, references and revision history.
- Added detailed equations and all current native constants.
- Added explicit equipment procedures, failure-mode guidance, outlier rules and operational checklists.
- Rebuilt the native PDF layout engine with paragraph wrapping, automatic continuation pages, chapter styling, formula/note callouts, page totals and revision footers.
- Updated application identity to v40.14.3 ENGINEERING-WHITEPAPER-FIRST-EDITION.

## v40.14.2 – Manufacturers Export Build Fix

- Fixed CS0103 in `MainWindow.xaml.cs` by removing an invalid `whitepaperPath` reference from the manufacturers-only export completion log.
- The main website export still generates and lists the Engineering Whitepaper normally.
- No functional methodology or documentation changes.

## v40.14.2 – Documentation Engine Build Fix

- Fixed CS0246 in `DocumentationEngineService.cs`.
- Added the missing `System.IO` namespace required by `Stream` and `MemoryStream`.
- No functional changes to the Documentation Engine or whitepaper output.

﻿
## v40.14.0 – Documentation Engine & Engineering Whitepaper
- Added native documentation model and PDF whitepaper generator.
- Added manual whitepaper export and automatic website-side PDF publication.
- Linked Methodology Portal to the generated methodology v1.0 PDF.
- Added documentation integrity and whitepaper verification gates.
## v40.13.0 – Methodology Portal

- Replaced the Methodology portal placeholder with Level 2 Engineering documentation.
- Added tensile, impact and stiffness procedures, formulas, constants and video links.
- Added printing standard, statistics/confidence, limitations, FAQ and v40.14.0 whitepaper handoff.
- Added embedded methodology resource and Verification Center gates.

## v40.12.2 – Pricing & Value Terminology Cleanup

- Completed website-only tensile terminology mapping in Performance vs Price and Value Rankings.
- Updated metric selectors, chart labels, axis text and tooltips to use Tensile Strength and Layer Adhesion Strength.
- Preserved canonical WPF, SQLite and calculation field names.
- Added Website pricing terminology mapping verification.

## v40.12.1 – Website Terminology & Navigation Cleanup

- Removed the redundant manufacturers CTA from the main database header.
- Added website-only tensile terminology mapping for chart title, legend and tooltips.
- Renamed flat tensile display to Tensile Strength and upright tensile display to Layer Adhesion Strength.
- Updated Layer Adhesion Ranking wording while preserving canonical native field names.
- Added Website terminology mapping verification.

## v40.12.0 – Native Website Navigation Foundation
- Added one-file portal navigation around the canonical website export.
- Preserved the full existing Filament Database as the default page.
- Moved published experimental output into an Experimental Lab page.
- Added Manufacturers and Methodology foundation pages.
- Added responsive sticky navigation, direct hash links and browser history behavior.
- Added three portal verification gates.

## v40.9.4 – Experimental CV Pipeline Fix
- Confirmed ResultsService correctly returns coefficient of variation as a ratio (`1.0 = 100%`).
- Fixed Experimental measurement editors to convert that ratio to percentage points before display and downstream aggregation.
- Experimental Measurement Editor, Results Table and Dashboard now share one CV unit: percentage points.
- Example: raw ratio `1.226` now displays as `122.60%`, and correctly triggers the 15% high-variation threshold.
- No tensile, impact, stiffness, average or standard-deviation formulas were changed.

## v40.9.3 – Experimental Dashboard Canonical CV Fix
- Dashboard CV quality checks now consume the same `ExperimentalSeriesResultRow` values displayed by the Results Table.
- Corrected CV unit interpretation to percentage points, restoring the 15.00% threshold.
- Removed raw measurement CV interpretation from the Dashboard quality path.

## v40.9.1 – Experimental Dashboard CV Threshold Fix
- Fixed dashboard high-variation detection by comparing canonical CV ratios against `0.15` (15%) instead of `15`.
- Preserved native CV calculation and all existing Experimental Dashboard behavior.

## v40.8.0 – Experimental Charts & Visualization

- Added five live Experimental chart surfaces for tensile, impact, stiffness, combined score and baseline comparison.
- Added Results Table/Charts subviews without replacing the existing table.
- Reused native ResultsService outputs and ExperimentalAnalyticsService scores; no formulas or storage duplicated.
- Added baseline and best-result highlighting plus Verification Center coverage.

## v40.7.1 – Experimental Impact Flat Delta Fix

- Fixed the Results grid binding for Impact Flat Δ Baseline.
- Added a dedicated `ImpactFlatDeltaDisplay` property to remove the ambiguous/stale binding path.
- Added Verification Center coverage for the deterministic Impact Flat baseline delta display.
- No storage, native calculation, measurement-entry, or analytics-weight changes.


## v40.7.0 – Experimental Analytics Engine
- Added canonical ExperimentalAnalyticsService.
- Added best-result detection, weighted ranking and Recommended Run.
- Added analytics summary cards plus Rank and Overall Score Results columns.
- Added analytics verification gates.
﻿
## v40.6.1 – Experimental Series Context Reset Fix
- Made Experimental Series switching an atomic context transition.
- Clears stale Run selection, measurement editors and Results before loading the selected Series.
- Added a version guard against out-of-order deferred WPF callbacks.
- Empty Series now remain fully empty; returning to populated Series immediately rebinds the first Run.
- No SQLite schema or calculation changes.

## v40.5.9 – Experimental Measurement Verification Gate

Added exact row-shape, uniqueness, RunID isolation, input-limit and native calculation-alignment verification for Experimental measurements.


## v40.5.8 – Experimental Validation Build Fix

- Fixed CS0019 in `IsValidMeasurementCellText`.
- The DataGrid lookup now uses a shared `DependencyObject` reference instead of applying `??` directly between `DataGridCell` and `TextBox`.
- Experimental input limits from v40.5.7 remain unchanged.

## v40.5.2 – Experimental Input Visibility & Rebind Fix

- Replaced shared filtered measurement CollectionViews with fixed per-RunID editor row lists.
- Tensile and Impact Upright/Flat rows remain visible throughout editing and tab changes.
- Run selection now binds all four editors deterministically to the selected RunID.
- Deferred calculations capture the edited row's RunID and commit the DataGrid edit before calculation and persistence.
- Preserves the v40.5.0 specialized editors and native ResultsService calculation paths.


## v40.5.0 – Experimental Measurement Editor Redesign
- Replaced the generic experimental measurement grid with dedicated Tensile, Impact, Stiffness and Layer Adhesion tabs.
- Clarified Stiffness entry as Revolutions plus Degrees for one specimen.
- Retained 10-sample statistical capacity for tensile, impact and layer adhesion.
- Removed in-transaction DataGrid refresh that caused Impact entry crashes.
- Added Verification Center coverage for the redesign and edit-transaction safety.
## v40.4.1 – Experimental Native Measurement Context

- Replaced generic five-result entry with canonical raw measurement sessions.
- Added 10-sample Tensile Upright/Flat, Impact Upright/Flat and Layer Adhesion entry.
- Added one-specimen Stiffness entry using revolutions and degrees.
- Reused ResultsService and native Settings values for MPa, kJ/m², statistics, CV and confidence.
- Upgraded ExperimentalMeasurements storage to schema version 18.

## v40.4.0 – Experimental Measurement Entry

- Added canonical RunID-linked measurement storage for Tensile, Impact, Stiffness and Layer Adhesion.
- Added five-sample entry, automatic count and average, persistence and verification gates.
- Preserved separation from normal MaterialID measurement rows.

## v40.3.1 – Experimental Deferred Run Refresh Fix

- Fixed intermittent `InvalidOperationException` at `MaterialExperimentsGrid_PreviewMouseLeftButtonDown`.
- Child-run view refresh is now conditional and deferred until the current WPF input/edit transaction is complete.
- Preserved v40.3.0 Test Series & Runs functionality and schema version 16.

## v40.3.0 – Experimental Test Series & Runs

- Added parent/child Experimental Test Series and Run architecture.
- Added SQLite-backed ExperimentalRuns with canonical RunID and SeriesID.
- Added multi-run CRUD UI, baseline selection and verification gates.
- Preserved MaterialID as the canonical material link and isolated experimental runs from native measurement rows.

## v40.2.10 – Experimental Active Notification Fix
- Added property-change notification for Experimental Active and Updated UTC fields.
- Checkbox state now redraws immediately without requiring Find/filter refresh.
- Added Experimental active notification verification gate.

## v40.2.9 – Experimental Row Context Fix

- Removed `MaterialExperimentsGrid` from the legacy workflow-grid click handler.
- Added a dedicated experimental cell handler that remembers the current record without forcing invalid row selection.
- Duplicate and Delete now use the current cell record and a stable last-clicked record fallback.
- Active toggles on the first click and persists directly to SQLite.
- Material, Experiment, Baseline, Value, Unit and Notes remain editable through normal WPF DataGrid editing.

### What to Test
1. Click any cell in an experimental record, then Duplicate.
2. Click any cell in an experimental record, then Delete.
3. Toggle Active on and off with one click.
4. Edit all dropdown and text columns.
5. Test Clear Filters and restart the app to verify persistence.
6. Run Verification Center and confirm Overall PASS.

## v40.2.8 – Experimental Editing Restore

- Restored editable Experimental cells by using `SelectionUnit=CellOrRowHeader`.
- Preserved safe Delete row resolution through current-cell fallback.
- Updated Verification Center expectations for the editable selection model.

## v40.2.7 – Experimental Build Fix

- Fixed CS0165 in Verification Center by declaring the Experimental DataGrid reference before evaluating editability checks.
- No runtime workflow, SQLite schema, or data-model behavior changed.

## v40.2.7 – Experimental Build Fix

- Changed Experimental Testing grid to full-row selection so WPF row selection and editable cells use a compatible selection model.
- Delete now resolves either SelectedItem or CurrentCell.Item and gives clear feedback when no record is selected.
- Clear Filters suppresses duplicate change events and defers collection-view refresh until active DataGrid edits are committed.
- Added Verification Center gate for experimental row-selection and filter safety.
- SQLite schema and canonical MaterialID links are unchanged.

## v40.2.5 – Experimental ComboBox Edit Fix

- Fixed `InvalidOperationException` when selecting Material, Experiment or Baseline in the Experimental Testing grid.
- ComboBox column ItemsSource collections are now initialized once and remain stable during edit transactions.
- `CellEditEnding` no longer calls `RefreshExperimentalChoices()` or refreshes the active `ListCollectionView`.
- Display labels are updated only for the edited row before explicit SQLite persistence.
- Added `Experimental ComboBox edit safety` Verification Center gate.

## v40.2.4 – Experimental Post-Add UI Fix
- Fixed the remaining Add Experiment crash caused by delayed DataGrid SelectedItem/ScrollIntoView operations.
- Removed automatic post-add focus behavior from Add and Duplicate.
- Added a dedicated Verification Center gate for the safe post-add UI path.

## v40.2.3 – Experimental Collection Reentrancy Fix

- Removed SQLite save/UI refresh re-entry from `ObservableCollection.CollectionChanged`.
- Add and Duplicate now mutate the collection, persist explicitly, and update the DataGrid in separate dispatcher phases.
- Add no longer calls `RefreshExperimentalChoices()` or `BeginEdit()` on the same stack as the collection mutation.
- Material/experiment display labels are assigned directly to the new record.
- Regression scope: no SQLite schema or canonical MaterialID changes.

### What to test
1. Open Experimental Testing and click Add Experiment repeatedly.
2. Confirm no InvalidOperationException occurs.
3. Select Material and Experiment, enter Value and Notes, then leave the cell.
4. Duplicate and Delete a record.
5. Restart and confirm persisted values.
6. Run Verification Center and confirm Overall PASS.

## v40.2.2 – Experimental Add Crash Fix
- Fixed `InvalidOperationException` when clicking Add Experiment.
- Added safe editable-cell selection before automatic edit mode.
- Added Experimental add workflow safety verification.

## v40.2.2 – Experimental Add Crash Fix

- Fixed blocked editors in the Experimental Material Manager.
- Experimental rows now use direct editable WPF DataGrid behavior instead of the legacy native workflow click handler.
- Added Verification Center coverage for grid editability.
- No schema or canonical MaterialID changes.

## v40.2.0 – Experimental Material Manager
- Added SQLite-backed experimental CRUD UI with MaterialID and baseline linking, filters, duplication, deletion, timestamps and Verification Center gates.

# Changelog

## v39.1.3 – Materials Workflow Column Layout

- Reordered Materials for the daily website/video/testing workflow.
- Hid Diameter from the visible grid while preserving the stored field.
- Added workflow layout verification coverage.


## v39.1.2 – Purchase to Material Storage Sync
- Added Storage Location to purchase-line-to-material synchronization.
- Preserved existing Material location when the source purchase line is blank.
- Extended Verification Center coverage.

# v39.1.0 – Daily Workflow Live Status

## Primary objective
Remove daily workflow friction caused by stale counts, unclear filtered-result status, cramped startup layout, and low-contrast measurement entry cells.

## Changes
- Material counts now refresh from the current SQLite-backed native collection and active filtered view.
- Materials header shows active, archived, visible, and total counts where relevant.
- Selecting a filter that matches no materials now visibly reports `0 visible` instead of appearing to fall back to all rows.
- Header and footer workflow counts are refreshed together after material filter changes.
- Tensile and Impact sample cells now use dark text so values below 10 remain readable on yellow backgrounds.
- Default window size increased to 1700 × 960 while existing saved window preferences remain respected.
- Verification Center gains live-count and entry-contrast workflow checks.

## What to test
1. Start the application with no existing window preference and confirm the larger default workspace.
2. Confirm the header count matches the SQLite material count.
3. Filter by manufacturer and verify the Materials count shows visible and total rows.
4. Select `Not Tested` when every material is tested and confirm the grid becomes empty and shows `0 visible`.
5. Clear filters and confirm all rows return immediately.
6. Enter a Tensile value below 10 and confirm the value is readable on the yellow background.
7. Repeat the low-value contrast test in Impact.
8. Run Verification Center and confirm the new workflow checks pass.

---

# v38.5.0 – Purchasing Intelligence

## Primary objective
Use the existing SQLite-backed purchasing and inventory data to provide decision-support analysis without adding new persisted fields or changing the purchasing schema.

## Changes
- Added Purchasing Intelligence Report to the existing report selector.
- Added total-spend, average-order, shipping-share, top-supplier and supplier-concentration indicators.
- Added supplier, monthly-spend and category-spend tables.
- Added material-level landed unit price history in ISK.
- Added transparent rule-based recommendations for low stock, missing landed costs, concentrated supplier spend, historical price spread and unlinked inventory.
- Added a dedicated Verification Center check.

## Regression scope
No SQLite schema, Purchase Order editing, landed-cost allocation, inventory persistence, website export, or engineering calculation behavior was intentionally changed.
# v38.4.2.3 – Purchasing Report Executive Dashboards

- Upgraded Inventory, Purchase and Supplier Reports with executive summary dashboards.
- Inventory Report now highlights estimated value, remaining kg, total/opened/unopened spools and supplier count.
- Purchase Report now highlights total spend, shipping, VAT, average order and largest order.
- Supplier Report now highlights top supplier, top-supplier spend, supplier count, total spend and average order.
- Existing detailed tables, canonical HTML, PDF export, currency parsing and SQLite-backed calculations are preserved.

# v38.4.2.2 – Purchasing Report Currency Parsing Fix

- Fixed culture-dependent parsing in purchasing reports.
- Decimal-point exchange rates such as 149.70 are no longer interpreted as 14,970 under Icelandic culture.
- Supplier and Purchase report ISK totals now use normalized decimal values.
- No database schema or allocation-engine changes.

# v38.4.2.1 – Purchasing Reports Build Fix

- Fixed CS9006 in `PurchasingReportService.HtmlDocument`.
- Replaced the problematic interpolated raw string with a standard interpolated verbatim string.
- No purchasing-report behavior or data model changes.

# v38.4.2 – Purchasing Reports

- Added Inventory Report.
- Added Purchase Report.
- Added Supplier Report.
- Added Low Stock Report.
- Added Inventory Verification Report.
- Integrated all reports with canonical HTML package and PDF export.
- Added five Verification Center checks.

## v38.4.1.7 – LANDED-COST-PERSISTENCE-FIX

- Persisted all calculated purchase-line cost fields in SQLite.
- Restored allocated shipping, tax, customs, fees, landed line/unit/kg values and allocation status after restart.
- SQLite schema advanced to v14 with backward-compatible column migration.
- Successful Calculate Landed Costs results now survive application restart.

## v38.4.1.6 – CURRENCY-RATE-LIVE-SYNC

- Purchase Order exchange rates synchronize immediately when Purchasing currency settings are edited.
- Orders no longer require re-selecting the currency to receive the updated ISK rate.
- Matching Purchase Orders are saved and refreshed after the Settings Manager edit transaction completes.
- Preserves v38.4.1.5 currency dropdown stability and all cost allocation behavior.

## v38.4.1.5 – CURRENCY-DROPDOWN-FIRST-LOAD-FIX

- Fixed an intermittent `InvalidOperationException` when a Purchase Order currency selection triggered a DataGrid refresh before the edit transaction had completed.
- Deferred Purchase Orders grid refresh until WPF reports that neither AddNew nor EditItem is active.
- Preserved automatic ISK exchange-rate fill and all v38.4.1.4 purchasing currency settings behavior.


## v38.4.1.4 – PURCHASE-CURRENCY-AUTOFILL

- Purchase Order currency dropdown sourced from Settings Manager.
- Automatic ISK exchange-rate fill on currency selection.
- Added configurable Purchasing currency rates and backward-compatible settings enrichment.


## v38.4.1.3 – COST-ALLOCATION-VALIDATION-FIX

- Enforced strict validation for manually selected By weight allocation.
- Blocked all cost and landed-cost calculations when an included line has missing weight.
- Added visible Cost Allocation Validation feedback and a Verification Center regression test.
## v38.4.1.1 – STARTUP-PREFERENCES-CRASH-FIX


## v38.4.1.2 – INVENTORY-COST-COLUMN-LOAD-FIX

- Fixed startup failure caused by Inventory spool SQL payload omitting `CustomsAmount`, `OtherFeesAmount`, and `LandedCostAmount` while the record mapper attempted to read them.
- Preserved v38.4.1 cost allocation and v38.4.1.1 preference safety behavior.

- Guarded window preference capture against invalid startup geometry.
- Added non-blocking handling for JSON serialization `ArgumentException`.
- Prevented preference saving from masking the original startup exception.
- Preserved all v38.4.1 Cost Allocation functionality.

## v38.4.0 – PURCHASING-PLATFORM-FOUNDATION

- Established the four-platform architecture: Materials, Purchasing & Inventory, Engineering, and Publishing.
- Added `InventoryCategory` to Purchase Order Lines with Filament, Printer, Equipment, Spare Parts, Consumables and Other.
- Mixed-category supplier orders can now be recorded exactly as purchased.
- Only Filament lines create Material and Inventory Spool records; non-filament lines remain safely recorded for future category modules.
- Added schema v12 foundations for Suppliers and Purchase Documents.
- Added ADR-001 through ADR-007, official domain/data-flow documents, platform roadmaps and a milestone record.
- Added Verification Center coverage for category integrity and invalid non-filament material links.
- Landed-cost calculations remain intentionally deferred.

## v38.3.3 – INVENTORY-DELETE-FIX

- Fixed Inventory delete crash caused by WPF `NewItemPlaceholder` being cast to `InventorySpoolRecord`.
- Inventory deletion now persists immediately and refreshes material quantities and summary data.

## v38.3.2 – RECEIVING-AUTOMATION

- Combined missing-Material creation and received-spool generation into one receiving action.
- Active Purchase Order edits are committed before processing.
- Newly created Materials are linked and persisted before Inventory Spools are generated.
- Storage location is copied to physical Inventory Spools, not the shared Material definition.
- Repeated execution remains duplicate-safe.
- No schema or landed-cost changes.

## v38.3.1 – PURCHASE-WORKFLOW-RECEIVING

- Added purchase lifecycle and receiving reconciliation.
- Purchase items no longer require an existing Material at order-entry time.
- Added Expected/Received quantities, receiving condition, storage location, material creation/linking, and received-spool generation.
- Optional documents are copied outside SQLite into the configured storage folder.
- Schema advanced to v11.

## v38.2.11 – INVENTORY-EDIT-COMMIT-FIX

- Fixed Inventory DataGrid crash when committing Purchase Price or other spool edits.
- Deferred filter/sort refresh until the WPF edit transaction completes.
- Added guarded collection-view refresh for active AddNew/EditItem states.
- Preserved all v38.2.10 Inventory Polish features.


## v38.2.10 – INVENTORY-POLISH-WORKFLOW

- Added Inventory search, filters and clear-filter workflow.
- Added alphabetical material display sorting and visible row count.
- Added status and low-stock color coding.
- Added Average Cost/kg summary and calculated Cost/kg column.
- Added specific missing-field validation and improved Add/Duplicate/Delete focus workflow.
- SQLite schema and multi-spool persistence architecture remain unchanged.

## v38.2.9 – INVENTORY-VERIFICATION-FIX

### Build Summary

- Corrected Verification Center for the multi-spool data model.
- Inventory Engine verification now compares calculated rows with active spool rows, not with every active material.
- Detects orphaned spool rows whose MaterialID no longer belongs to an active material.
- Row-level inventory data warnings remain visible but are non-blocking for the platform build gate.
- No database schema, persistence, UI, or calculation rules changed.

### What to Test

1. Build and confirm the header shows `v38.2.9 INVENTORY-VERIFICATION-FIX`.
2. Run Verification Center with the current inventory data.
3. Confirm Inventory Engine reports the active spool-row count and zero orphaned rows.
4. Confirm Inventory Validation is PASS even when a row has a review warning.
5. Confirm the warning remains visible in the Inventory grid Validation column.
6. Confirm Overall Verification is PASS when all structural tests pass.
7. Recheck Add Spool, persistence, remaining weight, and estimated value calculations.

## v38.2.8 – FIRST-SPOOL-DEFAULTS-FIX

- First spool inherits spool and purchase defaults from its selected material.
- Subsequent Add Spool rows remain blank; Duplicate is unchanged.
- No schema or calculation changes.

## v38.2.7 – INVENTORY-MATERIAL-CHOICE-FIX

- Refreshes Inventory material choices after Material Manager changes.
- Sorts the material dropdown alphabetically.
- Ensures Add Spool creates and reveals a row for the currently selected material.


## v38.2.6 – INVENTORY-PERSISTENCE-FIX
- Fixed destructive material-table replacement that activated `ON DELETE CASCADE` and removed multi-spool inventory rows.
- Native material saves now use SQLite UPSERT and preserve child spool records.
- Fixed live Materials inventory quantity refresh by targeting the correct `NativeMaterialsGrid`.
## v38.2.3 – INVENTORY-QUANTITY-VALUE-FIX

- Corrected Quantity scaling in Estimated Inventory Value.
- Defined Spool Weight and Remaining Weight as per-spool values.
- Quantity now multiplies total capacity, total remaining weight and estimated value.
- Updated Materials grid headers to display `g / spool`.
- Added regression test instructions for one, two and three spool scenarios.

## v38.2.2 – INVENTORY-VALUE-STATE-FIX
- Fixed stale/proportional Estimated Value remaining after switching a spool to Unopened.
- Unopened now restores full-capacity remaining weight and full purchase value by rule.
- Opened with full remaining capacity correctly produces full estimated value.
- Refresh Inventory now recalculates after edit bindings fully commit.


## v38.2.1 – INVENTORY-LIVE-REFRESH
- Fixed Inventory summary data only refreshing after application restart.
- Added post-commit Inventory recalculation to the coalesced Material Manager edit/auto-save flow.
- Added Inventory refresh after material collection changes and manual saves.
- Preserved SQLite schema, inventory formulas and all downstream platform behavior.

# v38.2.0 – INVENTORY-ENGINE

- Added native InventoryEngineService.
- Added Inventory Summary workspace with live inventory totals.
- Added spool status, remaining weight, percentage and estimated-value calculations.
- Added row-level inventory validation and Verification Center coverage.
- Preserved purchasing schema and deferred Cost Engine calculations to v38.3.


## v38.1.0 – PURCHASING-FOUNDATION
- Added SQLite schema v8 purchasing and inventory fields.
- Added editable Purchasing & Inventory columns to Material Manager.
- Added supplier, order, batch, storage, status, quantity and remaining-weight foundation.
- Added purchase price, currency, shipping and VAT inputs; calculations intentionally deferred.
- Extended native persistence, detail views and Excel import aliases.

## v37.9.0 – WORKFLOW-COMPLETE Workflow Optimization Completion

- Completed the v37 Workflow Optimization milestone.
- Enabled explicit row and column virtualization with recycling on the four primary editable grids.
- Added pixel scrolling, viewport caching and deferred scrollbar-thumb scrolling for smoother navigation through full material lists.
- Removed remaining visible legacy development-version labels from page descriptions.
- Updated release identity, roadmap and project status; no database, calculation or export logic changed.

## v37.2.4.2 – UI-005B Build Identity Synchronization
- Fixed stale assembly informational metadata that caused the main header and splash screen to show v37.2.2.
- Centralized visible release identity through BuildInfo and synchronized assembly, file, product and documentation versions.
- Preserved all v37.2.4.1 non-blocking success feedback behavior.


## v37.1.5.2 – QOL-001A End-of-Text Caret Fix

- Fixed mouse caret placement in the blank area after text.
- Clicking to the right of the final character now places the caret at the true end of the value.
- Preserved precise in-text mouse editing and keyboard Select All behavior.

## v37.2.2 – WORKFLOW-003B Bulk Update Engine

- Replaced Fill Current Column Down with filter-aware Bulk Update.
- Added Remaining Visible, Current Filtered and All Rows scopes.
- Added affected-row preview and explicit overwrite warning.
- Preserved v37.2.1 single-cell workflow behavior.

## v37.2.1 – WORKFLOW-003A Workflow Restoration + Single Cell Productivity

- Restored the proven v37.0.7 first-click TextBox and ComboBox editing path.
- Kept the v37.2.0 single-cell clipboard and context-menu productivity tools.
- Kept multi-selection removed.
- No data, calculation, report, or export changes.

## v37.1.9 – WORKFLOW-002I Reliable Single-Cell Copy/Paste Fix

- Ctrl+C now copies CurrentCell directly.
- Ctrl+V pastes the first clipboard cell into CurrentCell.
- No dependency on multi-cell selection.

## v37.1.8 – WORKFLOW-002G Persistent Multi-Cell Selection Fix

- Preserved native drag/Shift/Ctrl multi-cell selection after mouse-up.
- Delayed first-click editing until a stationary plain mouse-up.
- Prevented edit activation from collapsing a selected range.
- Restored usable SelectedCells state for Ctrl+C, Ctrl+V and Ctrl+D.

## v37.1.6 – WORKFLOW-002F Multi-Cell Selection & Clipboard Command Fix

- Added native DataGrid Copy/Paste command bindings.
- Added Shift-click rectangular selection and Ctrl-click additive selection.
- Made clipboard copy persistent for external applications.
- Preserved navigation and stability fixes.

## v37.1.5 – WORKFLOW-002E Workflow Clipboard Shortcut Routing Fix

- Added routed keyboard handlers with handled-events support for workflow grids.
- Restored Ctrl+C, Ctrl+V and Ctrl+D while cell editors have focus.
- Improved paste anchoring and clipboard error handling.
- Preserved v37.1.4 navigation crash safeguards.

## v37.1.4 – WORKFLOW-002D Startup Row/Cell Selection Compatibility Fix

- Replaced Cell-only selection with CellOrRowHeader on workflow DataGrids.
- Preserved multi-cell workflow tools while restoring compatibility with existing row-selection logic.
- Fixed startup and rapid-click SelectionUnit crashes.

## v37.1.2 – WORKFLOW-002B DataGrid Selection Initialization Crash Fix

- Defined cell-selection mode in XAML before grid population and user interaction.
- Removed runtime `SelectionUnit` mutation that could throw `CannotSelectRowWhenCells` during rapid clicks.
- Preserved all v37.1 workflow features.


## v37.1.1 – WORKFLOW-002A DataGrid Safe Cell Activation Fix
- Prevented `InvalidOperationException` during rapid editable-cell activation.
- Added target validation, deferred activation and one safe retry after transient WPF edit-state conflicts.
- Preserved all v37.1.0 navigation, clipboard, fill-down and smart-width behavior.

## v37.0.7 – WORKFLOW-001H Native Captured-Popup Outside-Click Fix
- Replaced global `InputManager.PreProcessInput` handling with `PreviewMouseDownOutsideCapturedElement`.
- Outside clicks close an open workflow ComboBox and remain unhandled for normal WPF routing.
- Preserved full MainWindow source and removed no application features.

## v37.0.6.1 – WORKFLOW-001G-A Native Outside-Click Routing Fix

- Removed the synthetic Win32 `SendInput` click replay introduced in v37.0.5.
- An outside click now closes the open workflow ComboBox and releases mouse capture without marking or recreating the click.
- Preserves the user's original WPF input route for grid cells, filters, buttons, tabs, title bar and close button.
- Keeps the v37.0.4 grid/tab workflow behavior while removing the v37.0.5 regression.

## v37.0.5 – WORKFLOW-001F Universal ComboBox Outside-Click Release
- Replaced target-specific ComboBox outside-click fixes with one global input recovery mechanism.
- Filters, buttons, tabs, grids and the window close button now receive the first click after an open workflow dropdown is dismissed.
- Preserved normal dropdown selection and Escape cancellation behavior.

## v37.0.4 – WORKFLOW-001E ComboBox Tab Navigation Release
- Fixed tab headers being blocked while a workflow Currency dropdown was open.
- Clicking a main or nested tab now dismisses the dropdown without changing its value and navigates with the same click.

## v37.0.3 – WORKFLOW-001D ComboBox Outside-Click Release

- Added click-through recovery when a workflow ComboBox closes without a selection.
- Outside clicks now activate the underlying editable DataGrid cell instead of being consumed by the WPF popup.
- Preserved normal selection commit and Escape cancellation behavior.

## v37.0.2.1 – WORKFLOW-001C-A DataGridCellsPresenter Build Fix

- Added the missing `System.Windows.Controls.Primitives` namespace import required by `DataGridCellsPresenter`.
- Resolves the two CS0246 build errors introduced in v37.0.2.
- No runtime workflow behavior changes.

## v37.0.2 – WORKFLOW-001C Cross-Row ComboBox First-Click Fix

- Captures the original target item and column before committing the previous ComboBox editor.
- Handles the mouse event to prevent WPF from consuming the first click only for row selection.
- Reopens editing on the requested target cell through the Dispatcher after the previous edit state has closed.

## v37.0.1 – WORKFLOW-001B ComboBox Edit-State Fix
- Fixed a stale DataGrid ComboBox edit state that could swallow clicks after editing Currency.
- The previous cell and row are now committed before another cell is activated.
- Open workflow-grid dropdowns are closed cleanly before focus moves.


## v37.0.0.1 – WORKFLOW-001A WorkflowPreferences Build Fix

- Added the missing `System.IO` namespace import to `WorkflowPreferencesService.cs`.
- Restores compilation for `Path`, `Directory`, `File`, and `IOException`.
- No runtime workflow behavior or database logic changed.

## v37.0.0 – WORKFLOW-001 Daily Workflow Foundation

- Began the v37 Workflow Optimization phase.
- Added persistent window size, position, and maximized state.
- Added persistent native DataGrid column widths.
- Added first-click editing and immediate ComboBox opening in daily native grids.
- No database schema, calculation, website, or report payload changes.

## v36.2.4.2 – STABILITY-004B Website Export Count Synchronization

- Main website export now resolves the exact native export row set once and uses it for the DATA block, validation, summary, manifest, status text, and data-quality counts.
- Fixed stale UI/cache counts (for example 176) being reported while 200 native materials were actually exported.
- UI cache count remains visible only as an informational diagnostic and is clearly labelled.
- No calculation, database schema, scoring, or filtering logic changed.

## v36.2.4.1 – STABILITY-004A SafeFileOperations Build Fix

- Fixed CS0246 in `SafeFileOperations.cs`.
- Added the missing `using System.IO;` directive so `IOException`, `Path`, `Directory`, and `File` resolve explicitly.
- No runtime behaviour, database schema, calculations, or export payloads changed.

## v36.2.4 – STABILITY-004 Platform Hardening
- Added atomic hardened writes for website/manufacturer/report/log/diagnostics exports.
- Added friendly file-lock, OneDrive, unavailable path, and permission diagnostics.
- Expanded System Diagnostics with process memory and automatic website routing paths.
- Completed the planned v36.2 stability milestone hardening pass.

## v36.2.3 – Full Manufacturer List Export

- Removed the legacy `.Take(10)` cap from the Manufacturers Website Export list.
- All active manufacturers are now rendered in descending material-count order.
- Kept existing archive filtering, native counts, responsive layout, and unrelated Top 10 report/dashboard lists unchanged.

## v36.2.1 – STABILITY-003A

- Fixed manufacturers HTML where embedded data refreshed but visible totals and manufacturer list stayed hard-coded.
- Visible summary now rebuilds from active native rows.

## v36.0 – STABILITY-001 – Stability & Data Integrity

- Centralized live material-count refreshes.
- Fixed stale header/footer/dashboard/report totals.
- Fixed `Not Tested` zero-result behavior.
- Removed duplicate report logo.

# v34.5.2 WEB-PRICE-001
- Fixed stale website pricing caused by legacy PRICE_DATA template overlay.
- Native DATA pricing is now authoritative on every export.

## v34.5.1 – PRICE-002A Pricing Verification Severity Fix

- Changed pricing completeness from a blocking requirement to an optional coverage check.
- Added missing-pricing material names/MaterialIDs and coverage percentage to verification details.
- Kept invalid currencies, zero/negative values, missing weight on priced rows, and normalization errors as blocking failures.
- Centralized generated diagnostics version labels through BuildInfo.


## v34.5.0 – PRICE-002 Pricing Validation & Normalization

- Added USD/kg pricing normalization, optional price checked date, SQLite/Excel persistence, website payload pricing fields, and Verification Center pricing gates.
## v34.4.3 – PRICE-001C Centralized UI Version Display

- Added a shared `BuildInfo` source for application release labels.
- Main header and splash screen no longer contain hardcoded version text.
- Numeric UI version now comes from assembly informational metadata.
- Updated project version metadata to v34.4.3.
- No changes to pricing calculations, persistence, website export, or reporting behavior.

## v34.3.0 - BRAND-001 App Identity & Animated Splash Screen

- Adopted the new minimalist 3D printer / hidden “3” symbol as the permanent Windows application icon.
- Added a production multi-resolution ICO for Windows shell, taskbar, shortcuts and EXE branding.
- Added a WPF startup splash screen with animated blue extrusion trace and startup status text.
- Updated the application header to use the compact new symbol.
- Preserved the full 3DPIceland Labs wordmark for reports and document branding.
- No database schema, calculation, website-export or report-rendering logic changed.

## v34.2.6 - RELEASE-003B Header Version Fix

- Fixed visible application header version text.
- Header now matches the current release line instead of showing v34.2.2 RELEASE-002.
- Preserves RELEASE-003/003A website export and verification fixes.
- No calculation, website export, reporting, storage, or workflow changes.


## v34.2.6 - RELEASE-003B Header Version Fix

- Fixed Reporting Platform verification regression after native website export candidate fix.
- Partial/new materials without complete mechanical measurements are accepted as renderable report shells.
- Website export fix for newly added materials preserved.

# v34.0 LTS-001 - Long-Term Stability Release

- Stability baseline for daily use.
- No new feature scope.
- Preserves Engineering, Website and Reporting workflows.
- Adds stability docs, known limitations, usage-mode plan and regression audit.
- Previous verification baseline: v33.5 PASS, 70 / 70.


## v33.4.2 - REPORT-400B Intelligence Output Wiring Fix

- Added Engineering Intelligence section to selected Material Detail and Material Engineering reports.
- Added automatic Engineering Summary, Best/Weakest Feature badges and engineering highlight.
- Added Recommended Applications based on verified engineering score profiles.
- Added Rankings and Percentiles table for overall/tensile/impact/stiffness/consistency/layer adhesion.
- Preserved canonical HTML -> WebView2 PDF workflow so HTML and PDF match.
- No raw measurement consumption or engineering calculation changes.


## v33.3.1 - REPORT-302A Chart Output Wiring Fix

- Fixed the REPORT-302 chart output wiring issue where verification and CSS existed but chart sections were not inserted into the exported canonical HTML body.
- Material Detail Report now writes the engineering chart suite into `report.html`.
- Material Engineering Report now writes the engineering chart suite into `report.html`.
- HTML and PDF continue to share the same canonical HTML through WebView2 PrintToPdf.
- No calculation, storage, import/export, or raw measurement access rules changed.

## v33.3 - REPORT-302 Interactive Engineering Charts

- Added canonical HTML engineering chart visuals for report exports.
- Added SVG radar chart for selected material vs material/manufacturer average context.
- Added material-vs-average and manufacturer-vs-average comparison tables.
- Charts render in the same HTML report package and therefore appear in PDF through WebView2 PrintToPdf.
- Added Verification Center gates for report chart renderer, engineering chart payload, chart asset validation, and interactive report readiness.
- Preserved SQLite/MaterialID/verified Material Summary source-of-truth rules.

## v33.2 - DOCS-002 Strategic Master Roadmap

- Rebuilt `Docs/Roadmaps/MASTER_ROADMAP.md` as a strategic roadmap instead of a changelog/build-history duplicate.
- Added permanent Documentation Governance Rule defining separate roles for `CHANGELOG.md`, `BUILD_HISTORY.md`, `MASTER_ROADMAP.md`, `PROJECT_STATUS.md`, and `ARCHITECTURE.md`.
- Added platform progress, completed strategic milestones, current Reporting Platform focus, next planned releases, long-term platform vision, and architecture evolution timeline.
- Added v33.3-v34.x near-term roadmap for interactive report charts, product image library, report themes, comparison reports, manufacturer reports, test session reports, and batch export.
- Preserved runtime behavior, report package workflow, HTML Print Engine, Engineering Platform rules, and raw measurement blocking.

## v33.1 - REPORT-301 Report Package Polish

- Added polished report package folder workflow on top of the HTML Print Engine.
- Export Report Package now writes a dedicated package folder with `report.html`, `report.txt`, `manifest.txt`, `report-metadata.json`, and `assets/`.
- Export PDF now writes the same package folder plus `report.pdf` printed from canonical HTML.
- Added report metadata JSON for report key, title, material counts, canonical HTML path, and optional PDF path.
- Added Verification Center gates for report package folder standard, report package metadata, and report package naming.
- HTML remains the canonical report layout; PDF visual parity path preserved.
- No engineering calculations or raw measurement access changed.

## v33.0.1 - REPORT-300A HTML Print Engine Build Fix

- Fixed WebView2 print settings API usage for the installed WebView2 SDK.
- Replaced unsupported `PaperWidth` / `PaperHeight` with compatible page size settings.
- Preserved HTML Print Engine architecture: PDF export remains printed from canonical HTML.
- No engineering calculations, storage, import/export data flow, or raw measurement rules changed.

## v33.0 - REPORT-300 HTML Print Engine

- Replaced the user-facing PDF export path with a WebView2 HTML print engine.
- Canonical HTML is now printed directly to PDF instead of manually recreating the layout in a separate PDF renderer.
- Report package continues to include PDF, companion HTML, and manifest.
- No engineering calculations, storage, import/export data workflows, or raw measurement access rules changed.

## v32.1 - REPORT-201 Report Asset Pipeline

- Added `ReportAssetPipelineService` for shared HTML/PDF report asset verification.
- Added Verification Center gates for report asset pipeline, report asset coverage, and report asset manifest readiness.
- Preserved unified report rendering: HTML remains canonical and PDF export is preserved.
- Preserved Engineering Platform calculation rules and raw measurement blocking.

# 3DPIceland FilamentDB - Full Changelog

This changelog is maintained as the project-level build history. It is intentionally broader than the latest release notes and should preserve the major feature history across the application, Engineering Platform, Website Platform, Reporting Platform, and documentation system.

Maintenance rule: every build must add one new top entry here and keep the detailed build note under `Docs/BUILD_NOTES_<version>.md`.

## v32.0.3 - DOCS-001 Full Changelog Reconstruction

- Rebuilt `Docs/CHANGELOG.md` as a full project-history changelog instead of a partial recent-build list.
- Added backfilled historical entries for the major v19-v32 workstreams using the existing documentation set in this package.
- Added clear platform milestones for Reporting Platform, Website Platform, Engineering Platform, native input migration, reporting/PDF, YouTube research, and website export work.
- Added a documentation maintenance rule: every build must update CHANGELOG, BUILD_HISTORY, RELEASES, PROJECT_STATUS, ROADMAP / MASTER_ROADMAP, and the current build notes.
- No calculation, storage, import/export, website generation, reporting pipeline, or native input behavior intentionally changed.

## v32.0.2 - REPORT-200B Roadmap Documentation Sync

- Updated MASTER_ROADMAP and roadmap documents so the project no longer stops conceptually at v29.
- Documented completed v30 Reporting Platform foundation work, v31 production report work, and v32 unified rendering work.
- Preserved runtime behavior and Engineering Platform rules.

## v32.0.1 - REPORT-200A Unified Report Rendering Build Fix

- Fixed C# build error caused by newline inside a string in the unified rendering update.
- Preserved the unified report rendering architecture and canonical HTML report package workflow.

## v32.0 - REPORT-200 Unified Report Rendering Engine

- Added UnifiedReportRenderingService.
- Made HTML report package the canonical/master report layout.
- PDF export now writes a companion HTML source and manifest from the same report foundation.
- Added shared logo/image asset handling for HTML/PDF workflow.

## v31.1.2 - REPORT-101B PDF Layout Integrity Fix

- Fixed PDF overlap/layout corruption in the native PDF renderer.
- Improved page-flow spacing so report body no longer starts inside header/card content.
- Refreshed logo and application icon assets with white background handling.

## v31.1.1 - REPORT-101A PDF Visual Parity + Icon Fix

- Improved PDF output to better match the HTML report style.
- Embedded 3DPIceland Labs branding assets in report outputs.
- Updated application/taskbar icon asset handling.

## v31.1 - REPORT-101 Branded PDF + App Icon Refresh

- Added branded PDF renderer styling using the supplied 3DPIceland Labs logo.
- Refreshed app/taskbar icon from the provided logo.
- Added Verification Center gates for branded PDF renderer, report logo asset, and application icon asset.

## v31.0 - REPORT-100 Material Engineering Report

- Added MaterialEngineeringReportService.
- Delivered the first production report: Material Engineering Report.
- Report output includes material identity, engineering summary, metric sections, and peer context from verified report models.
- Added Verification Center gates for material engineering report payload and render readiness.

## v30.5 - REPORT-006 Report Export UI

- Added ReportExportUiService.
- Made native report templates visible in Reports / PDF Export.
- Added template selection, preview/export readiness, and Verification Center gates.

## v30.4 - REPORT-005 Native Report Templates

- Added ReportTemplateService.
- Added template payloads for Material Summary, Engineering, Comparison, Manufacturer, Test Session, and Printing Recommendation reports.
- Added template payload validation and render readiness gates.

## v30.3 - REPORT-004 Certificate Generator

- Added ReportCertificateGeneratorService downstream of PDF renderer.
- Added certificate payload validation and certificate issue readiness gates.
- Confirmed certificate generation consumes verified report models and PDF payload metadata only.

## v30.2 - REPORT-003 Native PDF Renderer

- Added ReportPdfRendererService downstream of ReportGeneratorService.
- Added PDF-ready document/payload models and PDF renderer verification gates.
- Preserved verified Material Summary as the Reporting Platform engineering data source.

## v30.1 - REPORT-002 Native Report Generator

- Added ReportGeneratorService and native report model generation.
- Added report model and payload verification gates.
- Confirmed Reporting Platform consumes verified Material Summary output only.

## v30.0 - REPORT-001 Native Reporting Data Pipeline

- Started Version 30 Reporting Platform.
- Added ReportingDataPipelineService as the first reporting subsystem.
- Reporting pipeline consumes verified Material Summary outputs only and blocks raw measurement consumption.
- Added Reporting Platform gates to Verification Center.

## v29.5.1 - DOC-002 Project Milestone & Master Roadmap

- Added v29 milestone documentation, MASTER_ROADMAP, and platform evolution notes.
- Documented Website Platform completion and v30 Reporting Platform foundation path.

## v29.5 - DOC-001 Platform Architecture Documentation

- Added dedicated Architecture documentation set.
- Formalized platform ownership, service map, data flow, dependency rules, and downstream consumption rules.

## v29.4 - WEB-005 Website Verification Suite

- Added WebsiteVerificationService and Website publish-readiness gate.
- Verification validates HTML, DATA, JSON serialization, required sections, MaterialID integrity, duplicate checks, and publish readiness.

## v29.3 - WEB-004 Native HTML Renderer

- Added WebsiteHtmlRendererService ownership for template DATA injection and render validation.
- Moved website HTML render validation into the Website Platform.

## v29.2 - WEB-003 Native Radar Generator

- Added WebsiteRadarGeneratorService.
- Added radar payload validation for selected rows, material average groups, reinforcement groups, and normalization readiness.

## v29.1 / v29.1.1 - WEB-002 Native Chart Generator + Verification UI Visibility Fix

- Added WebsiteChartGeneratorService for chart payload generation.
- Added chart payload coverage gates.
- Follow-up hotfix improved Verification Center visibility/readability for the Website Platform gates.

## v29.0 - WEB-001 Native Website Data Pipeline

- Opened Version 29 Website Platform.
- Website DATA generation now consumes verified Material Summary outputs.
- Added Website pipeline source verification gates and preserved existing website export workflow.

## v28.x - Engineering Platform Consolidation and Native Calculation Verification

- Consolidated Native Calculation Engine work from v27 into a platform-level Engineering Platform.
- Strengthened Material Summary Engine as the verified downstream output for website and reporting consumers.
- Added platform verification expectations and standardized diagnostics/reporting workflow.
- Established architecture rule that downstream systems consume verified summary outputs instead of raw tensile/impact/stiffness rows.

## v27.8.3.2.1 - Duplicate Helper Cleanup

- Cleaned duplicate-helper workflow and preserved native MaterialID/data integrity.

## v27.8.3.2 - Native Tensile Calculation Migration

- Migrated tensile calculation ownership into the native ResultsService verification path.

## v27.8.3.1 - Help Diagnostics Center

- Added/expanded Help diagnostics and Verification Center surfaces.

## v27.8.3 - Native Results Engine

- Added native Results Engine foundation for Material Summary and verified calculations.

## v27.8.2.4 - Smart SQLite Backup Triggers

- Added smarter backup trigger behavior around SQLite persistence.

## v27.8.2.3 - Automatic SQLite Backup Rotation

- Added SQLite backup rotation workflow.

## v27.8.2.2 - Autosave Dirty Flag Cleanup

- Cleaned autosave dirty-state behavior.

## v27.8.2.1 - Autosave Status Bar

- Added visible autosave/status feedback.

## v27.8.2 - Native Rating Engine

- Added native rating/scoring engine services.

## v27.8.1.1 - Material Detail Filter Commit Hotfix

- Fixed Material Detail filter commit workflow.

## v27.8.1 - Native Statistics Engine

- Added native statistics service foundation.

## v27.8.0 - Calculation Engine Audit

- Audited calculation ownership before migration to native services.

## v27.7.11 - Architecture Cleanup

- Cleaned architecture boundaries and documentation.

## v27.7.10 - Project Cleanup Validation

- Added cleanup validation and regression checks.

## v27.7.9 - Historical Documentation Audit

- Audited historical documentation and release notes.

## v27.7.6 - Input Tab Workflow Cleanup

- Cleaned native input tab workflow.

## v27.7.4 - Material Manager Toolbar Cleanup

- Simplified material manager toolbar behavior.

## v27.7.3 - Native Excel Export Backup

- Added safer Excel export backup workflow.

## v27.7 - Material Manager Source of Truth

- Documented and enforced Material Manager source-of-truth behavior.

## v27.6.2 - Native Input Undo

- Added undo support for native input workflows.

## v27.6 - Native Stiffness Measurements

- Added native stiffness measurement input/management.

## v27.5.5 - Native Tensile Palette

- Improved native tensile measurement palette/visual handling.

## v27.5.4 - Input Value Limits and Palette

- Added input limits and palette improvements for measurement entry.

## v27.5.1 - Native Impact Excel Import Fix

- Fixed impact import behavior from Excel/native import path.

## v27.4.6 - Native Input Grid Navigation

- Improved native input grid keyboard/navigation workflow.

## v27.4.5 - Native Input MaterialID Sync

- Improved MaterialID synchronization for native inputs.

## v27.4.2 - Native Tensile Measurements

- Added native tensile measurement workflows.

## v27.4 - Native Tensile Measurements

- Started native tensile measurement entry/visibility work.

## v27.3.6 - Native Computed Fields Engine

- Added native computed-field behavior matching Excel-derived computed fields.

## v27.3.5 - Native Material Database Prep

- Prepared native material database structure for deeper migration.

## v27.3.4 - Safe Editing Validation

- Added safe editing validation for native material workflows.

## v27.3.3 - Native Material Manager Archive Export State

- Improved archive/export state handling in native Material Manager.

## v27.3.2 - Native Material Manager YouTube URL

- Added/cleaned YouTube URL handling in Material Manager.

## v27.3.1 - Native Material Manager Sync Validation

- Added sync validation for native Material Manager.

## v27.3 - Native Material Management

- Started native material management platform work.

## v27.2.1 - Settings Value-Only Editing

- Locked settings grid editing to value-only where appropriate.

## v27.2 - Native Settings Grid Editor

- Added native Settings Manager grid editor.

## v25.6.5 - Full Documentation Audit

- Audited accumulated documentation and build notes across the project history.
- Improved release-package documentation consistency.

## v25.6.2 - Playlist Discovery Polish

- Polished playlist discovery workflow.

## v25.6.1 - Playlist Discovery Build Fix

- Fixed playlist discovery build issue.

## v25.6 - Playlist Discovery

- Added playlist discovery support for YouTube/video planning.

## v25.5.1 - YouTube Research Scrolling Fix

- Fixed scrolling/layout issue in YouTube research surfaces.

## v25.5 - Channel Gap Analysis

- Added channel gap analysis workflow.

## v25.4 - Content Calendar Planner

- Added content calendar planning workflow.

## v25.3.3 - Comparison Discovery Layout Cleanup

- Cleaned comparison discovery layout.

## v23.4 - Visual Analytics / Runner-Up Aggregation Fix

- Improved material detail/report analytics and runner-up aggregation behavior.

## v23.1.4 - Selected Material Report Polish

- Polished selected-material report content and layout.

## v22.7 - Report PDF Content

- Expanded native PDF report content.

## v22.5 - Native PDF Export

- Added native PDF export foundation.

## v22.4 - Report Type Layouts

- Separated report type layouts and fixed report layout duplication.

## v22.3 / v22.3.1 - Material Report Layout + Preview Block Cleanup

- Improved material report layout and removed redundant preview block.

## v22.2 - Material Report Generator

- Added material report generator foundation.

## v22.1 - Report Preview Templates

- Added report preview templates.

## v22.0 - Report Export Foundation

- Started reporting/export foundation work.

## v21.5 - Export Validation Logging Layout Fixes

- Improved export validation logging and fixed cramped export-log layout.

## v21.4 - Website Manufacturer Export

- Added/expanded manufacturer website export workflow.

## v21.3 - Website Safe Publish

- Added safe publish workflow for website export.

## v21.2 - Website External Template

- Added external website template support.

## v21.1 - Website Template Export

- Added website template export workflow.

## v21.0 - Website Export Preview

- Added website export preview workflow.

## v20.5 - Ranking Polish

- Polished ranking dashboard output.

## v20.4 - Filtered Rankings

- Added/expanded filtered ranking views.

## v20.3 - Awards Winners

- Added awards/winners ranking views.

## v20.2 - Category Rankings

- Added category ranking views.

## v20.0 - Workspace Layout Redesign

- Redesigned workspace layout so the material list and detail area are more usable by default.

## v19.7 - Storage Queue Persistence

- Improved storage queue persistence.

## v19.3 Step 2 - Recommendation Workflow Step 2

- Expanded recommendation workflow implementation.

## v19.3 - Recommendation Workflow

- Added recommendation workflow foundation.

## v0.x - v18.x - Foundation, Database Viewer, Dashboards, Import/Export, and Early Analytics

- Built the WPF Filament Database application foundation, SQLite-backed material database, Excel import/export path, and early dashboard/reporting surfaces.
- Added material identity cards, engineering dashboard concepts, comparison workbench foundations, recommendation engine, video planner, and website export groundwork.
- These early builds are summarized here from the available package documentation; fine-grained release notes should be reconstructed later from archived ZIPs if needed.

## v33.5 - REPORT-500 AI Engineering Review

- Added AI-style Engineering Review output to canonical HTML/PDF reports.
- Added Executive Summary, Strengths, Weaknesses, Engineering trade-offs, Decision guidance, and Better alternatives.
- Preserved verified Material Summary consumption and blocked raw measurement access.


## v34.1 - USAGE-001 Daily Use Readiness Pack

- Daily-use baseline after v34.0 LTS.
- Added daily workflow checklist.
- Added bug/feedback capture log.
- Added usage baseline documentation.
- Added regression audit for usage-mode readiness.
- No engineering calculations changed.
- No website/report workflow changes intended.

## v34.2 - USAGE-002 Real-World Feedback Loop

- Added real-world feedback-loop documentation for the usage-mode period.
- Added usage review cadence.
- Added verification gates for feedback loop and review cadence capture.
- Preserved v34 LTS feature freeze and daily-use baseline.
- No calculation or workflow changes intended.


## v34.2.1 - RELEASE-001 Shared Database Working Copy Fix

- Fixed Release vs Visual Studio edit mismatch caused by executable-folder JSON working copies.
- Native working-copy files now live beside the configured SQLite database in the storage folder.
- Added diagnostics visibility for executable folder and native working-copy paths.
- No calculation or website/report export workflow changes.

## v34.2.3 - RELEASE-002A Path Diagnostics Build Fix

- Added final release acceptance diagnostics for database path, executable path, storage folder and native working-copy paths.
- Added Verification Center checks confirming shared storage-folder working-copy readiness.
- Added Release Acceptance Diagnostics section to exported verification reports.
- Documented single-instance editing rule for daily Release use.
- No calculation, import/export or report workflow changes.

## v34.3.1 – BRAND-001A Icon & Splash Visibility Fix

- Fixed splash visibility timing so startup work cannot consume the display interval before the window renders.
- Set a minimum 2.2-second visible splash duration plus Ready/fade transition.
- Updated executable version metadata to 34.3.1 to help Windows refresh the application resource.

## v34.4 – PRICE-001 Material Pricing & Currency Conversion
- Added MSRP and Landed Cost source amount/currency fields.
- Added automatic USD normalization for USD, ISK, EUR, and GBP.
- Added editable USD-baseline exchange rates to Settings Manager.
- Added SQLite migration and persistence for pricing data.
## v34.4.1 – PRICE-001A Pricing Build Fix
- Fixed compiler error CS0103 caused by an undefined `row` reference in tensile synchronization.
- Removed the redundant pricing-calculation call; pricing remains calculated in the native material computed-fields pipeline.
- Updated assembly version metadata to v34.4.1.

## v34.4.2 – PRICE-001B Currency Dropdowns
- Replaced free-text MSRP Currency editing with an in-cell dropdown.
- Replaced free-text Landed Currency editing with an in-cell dropdown.
- Restricted both lists to USD, ISK, EUR, and GBP.
- Existing stored values and USD conversion behavior remain unchanged.
- Updated assembly version metadata to v34.4.2.

## v34.4.4 – PRICE-001D Excel Pricing Export
- Added MSRP Amount, MSRP Currency, MSRP USD, Landed Cost Amount, Landed Cost Currency, and Landed Cost USD to `00 Materials` in native Excel exports.
- No changes to pricing calculation or persistence behavior.


## v36.0.1 – STABILITY-001A
- Fixed Dashboard Insights inventory and coverage statistics remaining tied to stale imported workbook rows.

## v36.0.2 – UI-001
- Removed misplaced AI collection buttons from Website Export and clarified the selected-collection status reset command.

## v36.1.0 – STABILITY-002
- Fixed Material Detail tested/mechanical status synchronization with native measurement tabs.
- Refreshed selected material details and Dashboard Insights after Tensile, Impact, and Stiffness edits.

## v36.2.0 – STABILITY-003
- Migrated Manufacturers Website Export totals/data to active native Material Manager rows.
- Excluded archived materials from active report and manufacturer counts.
- Coalesced duplicate Material Manager edit refresh/save events to improve long-session stability.

## v36.2.2 – STABILITY-003B
- Fixed malformed Manufacturers overview stats caused by ambiguous regex replacement strings.
- Export now rebuilds the complete stats block and repairs previously corrupted templates.

## v36.3.0 – WEB-ROUTING-001 Automatic Website Template Routing
- Removed ambiguous shared manual HTML template selection from the visible Website Export workflow.
- Main exports now automatically use the root `index.html`.
- Manufacturers exports now automatically use `manufacturers/index.html`.
- Added bundled main-template fallback and clearer Website root folder UI wording.

## v37.1.0 – WORKFLOW-002 Data Entry Navigation & Smart Column Widths
- Added Enter, Tab, and Shift+Tab navigation across editable workflow cells.
- Added automatic ComboBox opening and TextBox selection during keyboard navigation.
- Added rectangular Ctrl+C/Ctrl+V clipboard operations compatible with Excel.
- Added Ctrl+D fill-down for selected cell ranges.
- Added bounded first-run smart column widths while preserving saved user widths.

## v37.2.0 – WORKFLOW-003 Single-Cell Productivity Tools
- Removed experimental multi-cell selection and range clipboard behavior.
- Kept reliable current-cell Ctrl+C/Ctrl+V.
- Added double-click copy and right-click Copy Value.
- Added Paste Special → Value Only.
- Added automatic copying for Material Manager identity fields.
- Added confirmed Fill Current Column Down without multi-selection.


## v37.2.3 – WORKFLOW-003C Bulk Update Safety Refinement
- Removed All materials / All rows from Bulk Update.
- Remaining visible rows below is now the default scope.
- Current filtered materials / rows remains available as the only alternate scope.

## v37.2.4 – WORKFLOW-003D Material Selection Persistence Fix
- Preserved the last valid Material Manager selection when focus moves from the grid to action buttons.
- Duplicate, Delete, Archive and Unarchive now resolve the material from selected row, current cell, or the last valid selection.
- Updated the remembered selection after duplication and cleared it safely after deletion.

## v37.1.1 – DATA-ENTRY-001A
- Removed the standalone Tech Notes panel.
- Improved Material Manager search responsiveness with deferred filtering after typing pauses.

## v37.1.5 – DATA-ENTRY-005
- Completed the data-entry quality-of-life keyboard and focus pass.
## v37.1.5.1 – QOL-001 Mouse Editing Fix
- Restored precise mouse caret placement in editable DataGrid text fields.
- Preserved Select All for keyboard navigation and deliberate focus actions.
## v37.2.0 – UI-001 Interface Consistency Foundation
- Added a shared visual baseline for buttons, inputs, tabs, DataGrid headers, GroupBox panels and status-bar items.
- Standardized tooltip presentation and timing.
- Added a permanent UI consistency checklist for future interface builds.
- Refreshed outdated Materials-page guidance and initial status wording.


## v37.2.2 – UI-003 Tooltip Consistency Pass
- Removed redundant tooltips from self-explanatory controls.
- Standardized concise tooltips for destructive, state-changing and technically ambiguous actions.
- Corrected the Manual Backup tooltip to describe the actual SQLite backup operation.

## v37.2.3 – UI-004 Dialog and Page Header Consistency
- Removed obsolete feature-version labels from individual page headers.
- Centralized visible build identity in the main application header.
- Removed the internal column count from header summaries.
- Standardized selected destructive and replacement confirmation dialogs with clearer consequences and safe No defaults.

## v37.2.4 – UI-005 Status Messages & Final Visual Polish
- Standardized core status messages and compact export results.
- Refined the header status strip and footer status labels.
- Completed the v37.2 UI polish milestone without changing data or calculation behavior.


## v37.2.5 – PKG-001 Lean Package and Documentation Consolidation

- Replaced per-version build-note files with one current `BUILD_NOTES.md`.
- Removed historical verification and implementation snapshot files from the regular release package.
- Preserved durable history in CHANGELOG, BUILD_HISTORY, and PROJECT_HISTORY.
- Added a canonical package structure and cleanup policy.
- Removed duplicate App/README.md while preserving all buildable source and required assets.

## v38.2.4 – MULTI-SPOOL-INVENTORY
- Added relational `InventorySpoolItems` SQLite table (schema v9).
- Added editable spool-record grid with Add, Duplicate and Delete actions.
- Added many-spools-to-one-material relationship.
- Inventory engine now calculates from independent spool records.
- Added automatic migration of existing material-level inventory values.
- Preserved existing material, engineering, website and reporting pipelines.

## v38.2.5 – INVENTORY-SPOOL-SYNC-FIX
- Corrected assembly/header version after v38.2.4 packaging mismatch.
- Made Materials Inventory Qty a read-only aggregate from InventorySpoolItems.
- Added immediate quantity synchronization after Add, Duplicate, Delete and spool-grid edits.
- Changed Add Spool to create a blank independent record instead of reusing material-level legacy values.
- Preserved Duplicate as the only explicit spool-copy action.

## v38.3.0 – Purchase Order Foundation

- Added relational PurchaseOrders and PurchaseOrderLines persistence.
- Added Purchase Orders UI and invoice attachment path.
- Added domestic VAT, deferred import VAT and tax-exempt workflows.
- Added controlled generation of linked inventory spools from purchase-line quantity.
- Upgraded SQLite schema to v10.
## v38.3.4 – INVENTORY-EDITABLE-FILTER-FIX
- Fixed Inventory Find and filters so they directly filter Editable spool records.
- Added a dedicated ListCollectionView for the editable spool grid.
- Kept Calculated Inventory aligned with the same filter state.
- Expanded editable-row search coverage and removed the WPF new-item placeholder row.


## v38.4.1 – COST-ALLOCATION-FOUNDATION
- Added mixed-order landed-cost allocation.
- Automatic shipping allocation uses weight only when every included line has known weight; otherwise it falls back to line value.
- Added line-level cost inclusion, manual shipping allocation, calculated landed line/unit/kg values, and inventory spool cost transfer.
- Upgraded SQLite schema to v13.

## v39.1.1 – PURCHASE-TO-MATERIAL-PRICING-SYNC
- Synced purchase-order pricing and metadata into linked material records.
- Defined MSRP Amount as the same invoice unit price as Purchase Price for the established database workflow.
- Added automatic resync after landed-cost calculation.
- Added verification coverage.

## v40.1.0 – Experimental Definition Foundation
- Added canonical ExperimentDefinitions and MaterialExperiments tables.
- Seeded ten generic experiment types.
- Added Verification Center checks for catalog readiness and MaterialID integrity.


## v40.5.3 – Experimental Layer Adhesion Deduplication
- Removed the duplicate Experimental Layer Adhesion editor and row type.
- Defined Tensile Upright as the canonical experimental layer-adhesion measurement.
- Preserved native sample counts, formulas, persistence and canonical analytics.

## v40.5.4 – Experimental Run Selection Rebind Fix
- Fixed stale Experimental Measurement Editor contents after selecting a different Run.
- Run-row clicks now activate the new RunID and rebind the current editor immediately.
- Removed the need to change measurement tabs to refresh inputs.
- No SQLite schema or calculation changes.

## v40.5.5 – Experimental Keyboard Navigation
- Added Experimental Tensile, Impact and Stiffness grids to the shared measurement keyboard-navigation workflow.
- Right/Left arrows now commit and move between editable input fields.
- Enter, Tab and Shift+Tab now work consistently with the normal measurement grids.
- Preserved per-Run data separation, calculations and SQLite schema.

## v40.5.6 – Experimental Single-Click Editor Fix
- Removed the deferred `CommitEdit` calls from Experimental measurement `CellEditEnding`.
- Prevents the calculation callback from closing the next input cell after it has been activated.
- Restores reliable first-click editing for consecutive Tensile, Impact and Stiffness inputs.
- Preserves per-Run data, calculations, auto-save and keyboard navigation.

## v40.5.7 – Experimental Input Limits & Validation
- Added native-parity range guards to Experimental measurement editors.
- Tensile is limited to 0–505 N; Impact to 0–100%; Stiffness to 0–10 revolutions and 0–359 degrees.
- Applied validation to typed input, pasted input and the persisted measurement model.
- Preserved per-Run calculations, editor navigation and SQLite schema.

## v40.6.0 – Experimental Results Engine
- Added a native Results tab for comparing all Runs in a selected Test Series.
- Added averages, CV values, baseline markers and Δ% for Tensile Upright/Flat, Impact Upright/Flat and Stiffness.
- Added numeric Run ordering and high/low result summaries.
- Results refresh after measurement edits, baseline changes, Run CRUD and Series selection.
- Added Verification Center coverage without changing SQLite schema or native formulas.

## v40.8.1 – Experimental Charts Layout Optimization
- Capped Experimental Series and Runs grids at 210 px.
- Added explicit internal vertical scrolling to both grids.
- Changed the measurement/results row to consume remaining window height with a 320 px minimum.
- Preserved all v40.8.0 charts and v40.7.1 analytics behavior.

## v40.8.2 – Experimental Chart Header Spacing
- Separated Experimental chart titles, Y-axis units and legends.
- Added a dedicated legend row below line-chart titles.
- Increased chart plot top margins to prevent header overlap.
- Preserved all chart data, analytics and live-refresh behavior.

## v40.9.0
- Added Experimental Engineering Dashboard.
- Added run completeness, missing-result, baseline and CV quality indicators.
- Added best tensile, impact, stiffness and overall recommendation cards.
- Added Verification Center dashboard check.
## v40.9.2 – Experimental Dashboard CV Transparency
- Added visible Highest CV, source Run/metric and 15% threshold to the Dashboard.
- Engineering status now reports the exact highest CV source when High variation is triggered.
- Preserved canonical CV calculations and all existing Experimental functionality.


## v40.9.5 – Bundled Website Master Template
- Replaced the bundled website template with the latest approved user-supplied production HTML.
- Made **Use Bundled** point to the synchronized master template instead of an older fallback.
- Added Verification Center coverage for the v36 Pricing & Value master-template identity.
- Preserved all current website charts, filters, pricing and value functionality.

## v40.10.0 – Native Website Template Database
- Added versioned SQLite website-template storage and active-template export routing.
- Added HTML import, activation/rollback and active-template export controls.
- Added database-template verification, hashing and first-run seed migration.

## v40.11.0 – Experimental Website Data Pipeline
- Added persistent per-series website publication control in SQLite schema v20.
- Added native experimental results and analytics rendering to main Website Preview and Production exports.
- Website visibility can be removed without deleting Test Series, Runs or Measurements.
- Added publication, payload-integrity and HTML-renderer verification gates.
## v42.13.0 - Material Printing Settings Foundation

- Added additive SQLite-backed nozzle, bed, speed, cooling, drying, enclosure and printer/slicer profile fields per canonical MaterialID.
- Added Materials editing, Material Detail grouping and Excel import/export round-trip while keeping public report allowlists unchanged.
- Added schema/range/round-trip/internal-only Verification Center gates.
- Fixed the initial XAML startup crash caused by empty `sys:String` ComboBox entries.
- Debounced heavy Materials refresh/autosave work so arrow and Tab navigation activate the next editor immediately.
- Runtime accepted with Verification PASS, restart persistence and responsive column navigation.
## v43.8.0 - Remote Signed Update Delivery

- Added governed HTTPS update feed discovery manually and one minute after usable startup.
- Authenticates the embedded production-signed manifest before bounded download, then re-verifies exact ZIP bytes, SHA-256, inventory, signature, version and schema.
- Added Default-No guarded apply and isolated FTPS update ZIP/feed publishing with versioned package activation before `latest.json`.
- Fixed clean-profile Verification Center assumptions for unconfigured FTPS and absent optional website templates.
- Made SQLite restore use SQLite-native backup copying so an in-use database is never replaced through Windows file operations.
- Hardened interrupted updates with separate pre-install snapshot failure handling, bounded file-lock retry, byte-identical recovery skips, durable path errors and execution of the verified staged updater helper.
- Runtime accepted after committed VM updates, successful restored-data restart and Verification PASS 296/296.
- Fixed a v44.7.7 Stage 5I candidate regression where editing a Fast Materials checkbox or text cell could repeatedly show the
  `Reload Materials Prototype` unapplied-change prompt.
- Owner runtime testing accepted the corrected Materials edit, persistence, validation, recalculation and recovery-export lifecycle;
  Full Data Verification passed 330/330.
- Added the v44.7.7 Stage 5J candidate, retiring residual Materials workflow-grid binding, selection, copy and refresh callers while
  retaining the collapsed legacy XAML only for the final deletion checkpoint.
- Fixed Stage 5J startup selection so the saved canonical MaterialID is visibly selected after the Fast Materials surface is created.
- Corrected that fix to defer a selection-only handoff until Fast Materials is loaded, avoiding a blank pre-layout surface that required
  `Reload current Materials filters/data`.
- Fixed blank Fast Materials tab return by making saved selection one-shot and refreshing the measured viewport at Render priority.
- Owner runtime testing accepted Stage 5J startup selection, tab return and canonical sync; Full Data Verification passed 331/331.
- Stage 5K deleted the final collapsed Materials DataGrid XAML and requires Fast Materials as the sole
  grid host.
- Owner runtime testing accepted final Materials legacy XAML deletion and all retained Fast workflows; Full Data Verification passed
  332/332 and v44.7.7 is complete.
## v45.1 - Canonical Manufacturer Selection

- Replaced free-text Fast Materials Manufacturer editing with a canonical
  dropdown sourced from active SQLite Manufacturer profiles.
- Preserved exact current legacy/unmapped Manufacturer values without silent
  remapping.
- Added nullable schema-v32 `ManufacturerId`; existing rows remain unlinked
  until an explicit catalog selection is made.
- Added previewed, default-No exact-name binding for unique catalog matches;
  ambiguous and unmatched legacy values remain unlinked.
- Added a counted `Unlinked manufacturers (n)` Materials filter for explicit
  one-by-one assignment; the count refreshes without fuzzy remapping.
- Canonical Manufacturer selection now commits `ManufacturerId` when the chosen
  catalog name equals the existing legacy text.
- Hides the unlinked filter and exact-binding action when the count reaches zero;
  both return if a supported migration/import/recovery path introduces one.
- Linked catalog rename updates Material snapshots and all existing downstream
  projections; referenced hard delete is blocked and archive remains safe.
- Governed typed Excel recovery includes the nullable ID while public allowlists
  and output shapes remain unchanged.
- Blocked catalog rename and hard delete while a Manufacturer name is referenced
  by canonical Materials; archive remains non-destructive.
- Extended disposable CRUD acceptance across unmapped and canonical
  Manufacturer save/restart persistence.
- Passed disposable CRUD and Full Data Verification 345/345 with equal
  baseline/final business-state hashes and an unchanged source seed.
- Kept Manufacturer SKU, thumbnail metadata, reports, website, public allowlists,
  Excel and governed recovery contracts unchanged.
- Owner runtime accepted zero unlinked Materials, conditional recovery controls
  and Full Data Verification 345/345.

## v71.0.10 — Flexural Foundation and FAST Input Preview

Unaccepted local candidate, canonical v71.0.9 unchanged. Schema47 normalized series/
specimens and centralized geometry-based metric validation/statistics; five horizontal
FAST groups reuse accepted editor; explicit positions and peak/max ownership. Added
Help and guarded CRUD/Verification. Owner input/Help acceptance and bounded input
parity remain pending. Material Details, radar fixed5,000MPa, website, analysis/reports
and methodology/whitepaper remain recorded future scope. No publication/promotion.
See FLEXURAL_FOUNDATION_ACCEPTANCE.md for exact test steps and gate evidence.

Flexural preview followup: add Flexural to bottom measurement counts, with valid-zero/missing/history/development semantics. Add double-click diagnostic launcher; detect early exit and confirm disposable main window. Owner input acceptance still pending.

Flexural extended preview 2026-12-06: provisional method1.1 independent Ref/Max/Break, per-specimen max stress/strain, conditional readonly break fields, schema48 compatible migration, statistics/rates, public DATA allowlist and methodology/whitepaper schematic. Legacy1.0 preserved. See FLEXURAL_EXTENDED_ACCEPTANCE.md; owner input acceptance pending, no live publication.

71.0.16 verification update: Debug/Release zero warnings/errors; targeted contracts PASS; Full Verification498/498 PASS; guarded CRUD/restart/exact recovery and launcher/Help gates PASS. Owner runtime acceptance remains pending. See Docs/FLEXURAL_AUTOMATIC_STATUS_ACCEPTANCE.md.

71.0.17 software evidence: Debug/Release zero warnings/errors; terminal/observed-maximum/provenance/migration contracts and accepted20mm XLSX exact recovery PASS. Guarded CRUD and full verification evidence retained under .private/flexural-end/evidence; owner runtime acceptance pending. See Docs/FLEXURAL_TERMINAL_MEASUREMENT_ACCEPTANCE.md.

71.0.18 software verification update: Debug/Release zero warnings/errors; pure shared-settings/copy/provenance and nominal20mm XLSX recovery PASS; Full Data Verification500/500 PASS. Guarded CRUD final result retained under .private/flexural-shared-end/evidence; owner runtime acceptance pending. See Docs/FLEXURAL_SHARED_TERMINAL_ACCEPTANCE.md.

71.0.19 confirmed-maximum strength: Debug/Release zero warnings/errors; current1.1 Strength beyond3.5, independentMaximum/Stress@3.5 and mixed cohorts PASS; Full Data Verification500/500 and guarded Peak checkbox/persistence/restart/exact recovery PASS. Owner runtime pending. CanonicalRelease71.0.9 unchanged. See Docs/FLEXURAL_CONFIRMED_MAXIMUM_ACCEPTANCE.md.

### 71.0.26 — Flexural header tooltip correction (preview)
Repair actual header popup opening after moving from table body. Body cells remain tooltip-free. No input, calculation, schema or data change; owner visual acceptance pending.

###71.0.29 — Flexural preview presentation refinement
Owner-requested straight specimen guide segments, hidden internal MaterialID display, Samples wording in tooltips, and removed fixture configuration selectors. Compatibility is automatic; no engineering calculation or approval-policy change. NormalRelease71.0.27/live unchanged; preview visual acceptance pending.

###71.0.30 — Preview section ordering
Engineering Comparison moved directly below Overall combined strength rating at owner request. Presentation-only; no calculation/input/approval change. NormalRelease27/live unchanged.

###71.0.32 — Preview presentation without publication warnings
Owner requests final-site appearance in Generate Preview. Visiblewarningbanner/statusdecoration retired; hiddenPreview/provenance, snapshotconsent, Productionrenderer/publicartifactguards unchanged. Release32 delivery pendinggates; no liveupload.

32 acceptedanddelivered2026-12-07: ownervisualapprovalreceived; priorauto-reviewblockresolved.54exacttestedfilespromotedtonormalRelease32, predecessor31backedup.508/508+Smoke/exactrecoveryPASS; UIwarningsremoved, hiddenpreview/publicguardsunchanged. No ownerDB/live/Testupload. RestartappandGeneratePreviewagain. Evidence .private/flexural-preview-clean/evidence/promotion.json.

## 71.0.33 — Materials seven-test completion (2026-12-07)
Owner-requested rule: Fully tested requires Tensile, Stiffness, Heat, Izod, Charpy, Torsion and Flexural. Legacy Impact and Flexible do not contribute. Shared calculations and Materials row status use one required-test counter; historical evidence counts and scoring remain independent. All 128 required subsets and 512 native optional-flag combinations are covered by existing Full Verification. No editable control, input interaction or automation authorization changes; existing smoke owns safe disposable runtime acceptance. Debug/Release builds and Help coverage PASS. Runtime verification and normal Release delivery are recorded in .private/seven-test-coverage/evidence.

## v71.0.34 — Flexible completion (2026-12-07)
In Flexible = Yes selects the Flexible completion rule: valid saved Shore A or D plus compression force results give Fully tested; either alone is Partially tested; neither is Not tested. Other materials retain the seven-test rule. Existing validity projections own eligibility; inactive sessions, invalid readings and unreached compression targets do not qualify. Materials and website/report completion share the rule. Reused generated portals refresh manufacturer completion counts. No editor or publication authorization change; existing Full Verification and disposable smoke own deterministic acceptance.

## Accepted — Base materials website reference (2026-12-09)
Native Base materials page before Manufacturers: full polymer names, saved public printing/drying/catalog guidance, sourced material/storage background and independent per-filament mean/min–max/count. Flexible condition and Flexural comparison-key isolation preserved. CSP-safe SVG intervals show the gold mean on each row's min–max scale; equal values show one marker and No spread. Help and deterministic acceptance updated; no new WPF input or expanded scenario authorization. Debug/Release, Help/docs and Full Verification 509/509 PASS; final Range builds have zero warnings/errors. Owner accepted the page and correction; native FTPS, exact HTTPS/CSP/PDF and live browser verification PASS. The homepage overview was also updated through the active native SQLite template. See BASE_MATERIALS_WEBSITE_ACCEPTANCE.md.

## Shrinkage preview — 2026-12-11

Five-length80mm shrinkage measurement, shared FAST, statistics, fixed0–5% radar, completion/membership/footer and website aggregates. Schema55 and guarded CRUD/Full Verification extended; canonical seed retained for migration coverage. Owner keyboard/visual/Help acceptance pending. See Docs/SHRINKAGE_ACCEPTANCE.md.

## Shrinkage Material Detail follow-up — 2026-12-11

Owner input accepted. General structured results, dedicated Mechanical/Charts cards and missing Torsion/Flexural Compare results implemented. Debug/Release0 warnings/errors; Full Verification515/515 and guarded CRUD exact business-state recovery PASS. Read-only Help/AutomationId/tester contracts updated; no input, schema, stored readings or publication authority change. Owner output visual acceptance pending. Details:Docs/SHRINKAGE_ACCEPTANCE.md.

## Shrinkage radar reference correction — 2026-12-11

Owner changed the fixed radar endpoint to2mm shortening (2.5% on80mm), with0mm=100points. A79mm mean now scores50;78mm scores0. Shared app/metric/website/report policy and displayed references/tests updated. Raw lengths, percentages, SD/CV, confidence and completion unchanged. Existing guarded CRUD/Full Verification owns acceptance; no new controls, scenario, schema, seed or publication authority. See Docs/SHRINKAGE_ACCEPTANCE.md.

## Shrinkage source acceptance — 2026-12-11

Owner accepted FAST input, Material Detail/Compare results and0–2mm radar and authorized commit/push. Debug/Release and Full Verification515/515, guarded CRUD/restart with exact recovery and website contracts passed. Pre-existing Torsion/Flexural source dependencies are included so Git checkout builds. This is source closure only; normal Release promotion, owner data/seed, live website/FTPS and distribution remain separate. See Docs/SHRINKAGE_ACCEPTANCE.md.
