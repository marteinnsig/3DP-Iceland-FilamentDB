# Workspace scrolling · 2026-12-18

**71.0.35-WORKSPACE-SCROLL-PREVIEW** extends the
[first Materials preview](MATERIALS_SCROLL_ACCEPTANCE.md). The owner confirmed
the improvement on Materials and requested the same interaction on other tabs.
Owner accepted the scrolling changes and requested local Release on 2026-12-18.
All 54 files matched the retained candidate. Five files changed. The previous
54 files are backed up in `.private/workspace-scroll-20261218/previous-release-20261218`.
Individual checklist results were not reported. The owner database,
seed and public distribution remain unchanged.

## Tables and editing

FAST and DataGrid both run on WPF. The shared FAST view paints the visible
rows and columns itself. It now follows both scrollbars for all 18 instances.
These include Materials, nine measurement views, Settings Manager, Base
Materials and six Flexible views including the hidden saved-relaxation view.
No hidden tab was enabled. The drawing cache holds at most 2,048 short strings
per surface and releases its drawings on unload. Borders, focus, computed
colors and validation are drawn live.

The separate HighPerformanceDataGrid style has 19 usages. Six serve as
collapsed sources for the existing Flexible FAST views. The other 13 use
ordinary WPF controls in Manufacturers, Experimental Testing, Flexible
Comparable Results, Purchase Orders, Inventory and Usage. Scrolling is live,
with recycling and pixel offsets retained. Cache length is four items on
either side of the viewport. The other 19 XAML grids already had no explicit
deferral and their styles remain unchanged.

The reference path is Tensile Measurements. Cell activation creates the shared
editor, focus callbacks verify ownership, arrows and Tab close and navigate,
and Escape cancels. A layout event alone leaves the editor open. A scroll
attempts one commit through the tab's existing callback. A retained rejected
editor pins the viewport until the user corrects or cancels the value.
Validation that restores a prior value continues to do so. Ordinary DataGrid
BeginningEdit, PreparingCellForEdit, routed keyboard handling, CellEditEnding,
recalculation and ItemsSource ownership are unchanged.

For measurement filters, an unchanged set of sources keeps the current
viewport. An edit defers the latest refresh through the next editor activation.
The refresh runs at ApplicationIdle after ContextIdle navigation when no editor
is active. Direct navigation and explicit parent transitions can still reveal
selection. Heat Deflection keeps object identity for the same MaterialID on a
storage reload. It validates a typed date before mutating a row, avoiding a
recursive reload while the scroll is committing. Test status, units, formulas,
database schema, save commands and sample limits are unchanged by this step.
This build includes pre-existing measurement-limit edits in the workspace.

## Measured UI-thread work

Detached .NET 9.0.23 WPF comparisons used synthetic data, fixed culture, an
optimized build, tiered compilation disabled and a fixed random seed of 42.
Each pass used 20 warm-up offsets and 60 timed offsets per motion. Jumps
alternated between the top and bottom 40% of the range. Short steps advanced
37 device-independent pixels. The timer included layout, rendering callbacks
and dispatch through idle. These are UI-thread measurements under local load.
They exclude database writes, physical mouse timing and desktop composition.
Ranges below are the two observed medians rounded to one decimal place.

The matched comparison used the actual 15 Usage ledger column definitions,
their widths and the same strings and binding properties in both renderers.
The DataGrid used the workspace style. The comparison FAST view was synthetic.
Usage stays on DataGrid. Layout was 1,420 × 800 with height 25 for each row
and 32 for headers. Each run used DataGrid, FAST, FAST, DataGrid in that order.
The initial comparison used a full page on either side. Both comparisons used
live scroll commands so the figures describe work per jump independent of
whether a thumb normally waits for release.

| Rows and motion | DataGrid, one page (ms) | DataGrid, four rows (ms) | FAST, final comparison (ms) |
|---|---:|---:|---:|
| 221, jump | 131.5–138.4 | 34.9–39.3 | 7.0–7.1 |
| 221, short step | 3.8–4.3 | 2.3–3.4 | 7.1 |
| 1,000, jump | 129.4–143.6 | 42.2–51.1 | 9.4–11.0 |
| 1,000, short step | 3.8–4.1 | 2.6–3.8 | 7.6–9.9 |

DataGrid realized 34 rows at the top of the final test versus 62 with the
original cache. The last row was realized at the bottom. Allocations per
1,000-row jump fell from 19,381 to 7,512 KiB on DataGrid. FAST allocated
1,107 KiB. An exploratory zero-cache pass was faster at long jumps. Four
neighbors on each side retain some margin for adjacent navigation. For short
lists or frequent small steps these results favor keeping the standard grid.
Consider FAST for a frequently used long table only after testing that actual
workflow with representative volumes and covering its bindings and edits.

The separate Tensile test used the actual 45 columns, sample brush converter,
20 numeric sample values per synthetic material, horizontal offset 1,000 and
a 1,500 × 800 layout. The same source was measured with drawing reuse off,
on, then off again. The first, intermediate and final pixel crops matched.
Both diagonal sweeps completed 100 commands within the 2,048-entry bound.

| Rows | Off (ms) | On (ms) | Off again (ms) | On p95 (ms) |
|---|---:|---:|---:|---:|
| 221 | 38.632 | 16.452 | 37.870 | 18.272 |
| 1,000 | 37.249 | 16.631 | 37.727 | 20.506 |

**Large-window limitation.** The disposable desktop screenshot showed a
3,856 × 2,128 window with 57 visible Materials rows. A stress test at
3,740 × 1,460 with 221 synthetic Tensile rows and offset zero painted 57 × 42
cells per jump. Median times were 404.895 ms off, 222.114 ms on, 282.288 ms
off again. Allocation fell from about 34,406 to 18,576 KiB per jump. Crops
matched and all 100 diagonal commands completed. The large spread between the
two controls and concurrent UI automation limit the precision of the speedup.
These forced off-screen updates show substantial remaining cost. The smaller
window timings should not be extrapolated to a maximized 4K monitor. Include
both window sizes in owner review. See `tensile-large-window.txt`.

An additional 220-row test drove the WPF ScrollViewer in both directions.
Sixteen movements after one invalid edit produced one validation attempt and
retained offsets 10/250 and the same row. Correcting the value committed once,
allowed movement to 200/1,000 and kept the frozen ID aligned. Two pending
filter requests survived immediate editor re-entry. After cancellation the
view reduced to 20 rows with the selected source intact.

## Evidence and ownership

Private local evidence is under `.private/workspace-scroll-20261218/evidence`.
`ledger-benchmark.txt`, `ledger-four-rows.txt`, `tensile.txt` and
`scroll-offsets.txt` support the results above. `cache-study.txt` contains
the exploratory comparison. The earlier full-page profile
`20261218004951-03e8016d` passed 517/517 and 55 CRUD steps with exact
business-state recovery. A subsequent fractional-page experiment
`20261218005416-97e8a7cd` failed the mandatory cache-unit check before CRUD
setup. WPF reported Item when the style specified Page. The failed profile,
report, candidate and `ledger-final.txt` from that attempt are retained for
diagnosis. No recovery claim is made for that failed run. Explicit four-item
prefetch returned the requested value in en-US and is-IS. The assertion
checks effective WPF properties, including unit, length and virtualization.

Final Debug and Release solution builds succeeded with zero warnings and errors.
The four-project audit found no reported vulnerable packages including transitive
dependencies. Help coverage passed for 814 XAML candidates and 11 custom
registries. Release documentation and scoped whitespace checks passed.
The full-tree whitespace check still flags a pre-existing blank line at the end
of WorkflowPreferencesService.cs. It is outside this change. The retained
54 files match the isolated build. The final application DLL SHA-256 is
`52CD712A6BA60EDACEE5E98AE4F3C8E5F0A3921A1B3BC1387D9151E84A9FA4D7`.
The evidence folder also contains local harness source snapshots for this
source revision. The detached comparisons isolate the table code and stub
unrelated services. They do not drive the owner's running application.

Final guarded CRUD profile `20261218005734-cb9b030b` passed all 55 steps.
It visited 29 top-level tabs, 29 Navigate destinations and 16 nested tabs.
Full Data Verification passed 517/517 with zero failures or N/A. This
included both mandatory scroll checks, the extended Heat identity check
and navigation checks for editors that retain a rejected entry. Physical
Flexural click and Tab, periodic Materials save, restart and removal all
passed. The final business-state hash matched the baseline and the canonical
seed hash stayed unchanged.

Heat profile `20261218010101-ff15b5c8` timed out in Windows UI Automation
while locating Verification Center before any Heat actions. Its failure report
and disposable profile are retained. The seed hash matched. No business-state
recovery was verified for that interrupted profile. The retry used the same
candidate, timeout, permissions and assertions with a new disposable profile
after the large-window benchmark finished. That profile
`20261218010346-f083e74d` also stopped at the Verification Center lookup,
before any Heat action. Its evidence and failed profile are retained.
The same timeout occurred independently of a concurrent benchmark.

The runner now treats Windows UI Automation provider timeout `0x80131505`
as a retryable lookup only while waiting for Verification Center within the
existing 45-second deadline. The same condition requires the owned process
and window AutomationId. It logs each timeout. The Open command, input,
field edits, exports and data actions are never retried by this change.
Unexpected-window detection, all other exceptions and required assertions
remain in effect. This change is confined to the tester.

The revised tester built in Debug and Release with no warnings or errors.
An isolated test of the extracted lookup with a simulated clock confirmed a
single transient retry, an unchanged query, propagation of unrelated errors
and enforcement of the deadline. The successful real run did not log a retry.
Heat profile `20261218010634-776552c8` passed 36 steps and 517/517 checks on
the exact CRUD-tested application. It created a reading at 88 °C, updated it to
111 °C after restart, cleared it, restarted and confirmed it remained absent.
The business-state hash recovered exactly. The seed and normal Release DLL
remained unchanged.

The existing runner now requires both mandatory scrolling checks. The physical
Flexural test, restart, exact recovery, disposable-profile and owned-process
restrictions remain in force. There is no new UI identifier or authorization.
Help is updated under Start here and the existing per-tab destinations.
Physical pointer feel, focus after editing and Help readability need owner review.

## Prófun eiganda

Notaðu eingöngu gluggann merktan **WORKSPACE-SCROLL-PREVIEW** í hausnum og
**VERIFICATION / DISPOSABLE** í titilstikunni. Hættu ef annað merkið vantar.
Til að opna sama afrit aftur skaltu tvísmella á
`.private\workspace-scroll-20261218\Resume-OwnerPreview.cmd` í verkefnismöppunni.
Ekki ræsa exe-skrána beint. Ef taflan er stutt má minnka gluggann til að fá
skrunstiku. Ef engar raðir eru í prófunarafritinu má sleppa þeirri töflu.

### Skoðun án breytinga á gögnum

Prófaðu í aðalglugga appsins. Dragðu sleðann hægt og hratt, haltu honum í
miðri hreyfingu og farðu til baka. Smelltu svo fyrir neðan hann til að
fletta um síðu og prófaðu Shift með smelli til að hoppa beint á staðinn.
Þar sem neðri skrunstika sést skaltu einnig draga hana til hægri og vinstri.

| Hvar í appinu | Aðgerð | Væntanleg niðurstaða | Ekki smella á |
|---|---|---|---|
| Navigate → Materials & Setup → Materials | Veldu **Clear All Filters** ef þarf og prófaðu báðar stikur. | Raðir og dálkar fylgja hreyfingunni. Valið efni helst valið. | Delete, Archive, Reset Columns |
| Navigate → Measurements & Testing | Opnaðu **Tensile Measurements**. Dragðu stikuna í fullri skjástærð. Tvísmelltu á titilstikuna, minnkaðu gluggann og endurtaktu. Prófaðu líka **Impact Measurements**, **Stiffness Measurements** og **Heat Deflection**. | Heiti og litir fylgja réttum mæligildum. Listinn helst þar sem þú sleppir. Athugaðu sérstaklega hvort skrun hiksti í stærri glugganum. | Reset Columns eða mæligildareiti |
| Navigate → Measurements & Testing | Prófaðu **Flexural Measurements**, **Torsion Measurements**, **Shrinkage Measurements**, **Izod Measurements** og **Charpy Measurements**. | Skrun er sýnilegt meðan þú dregur. Í Flexural haldast fyrstu þrír dálkarnir fastir við lárétta flettingu. | Mæligildareiti |
| Navigate → Measurements & Testing → Flexible Material Testing | Skrunaðu innan lista sem hafa gögn og opnaðu **Comparable Results**. | Innri tafla færist sjálfstætt. Ytri stikan flettir síðunni. | Add Test Session, Delete Test Session, Delete Specimen, Delete Selected Reading |
| Navigate → Materials & Setup → Manufacturers og svo Base Materials | Dragðu skrunstikur í báðum töflunum. | Raðir og fyrirsagnir fylgjast að í hvorri töflu. | Add Manufacturer, Duplicate, Archive / Restore, Delete, Reset Columns |
| Navigate → Configuration → Settings Manager | Skrunaðu án þess að velja reit. | Gildi sjást á meðan þú dregur. Engin stilling breytist. | Value, Save Settings, Reload Saved Settings, Restore Built-in Defaults, Deployment |
| Navigate → Operations | Opnaðu **Purchase Orders**, **Inventory** og **Usage** í röð. Dragðu eftir tiltækum listum. | Hver tafla flettist sjálfstætt. Engin pöntun, birgðafærsla eða notkun er stofnuð. | New Order, Delete Order, Receive / Reconcile, Refresh ECB Reference, Add Spool eða vistunarhnappa |
| Navigate → Measurements & Testing → Experimental Testing | Skrunaðu í töflunum. Veldu **Results → Table** ef gögn eru til. | Listinn færist með sleðanum. | Add Series, Delete eða mæligildareiti |
| Help → Documentation | Leitaðu **inni í 3DPIceland Help** að **Scrolling across workspace tabs** og svo **Scrolling the Materials list**. Lokaðu Help með X. | Leitin sýnir leiðbeiningar um skrun, leiðréttingu og vistun. | Verification Center eða uppfærslur |

### Innsláttur eingöngu í prófunarafritinu

| Hvar í appinu | Aðgerð | Væntanleg niðurstaða | Ekki smella á |
|---|---|---|---|
| Navigate → Measurements & Testing → Tensile Measurements | Smelltu einu sinni á **Upright 1**. Sláðu inn **42** og ýttu á Esc. Smelltu aftur og prófaðu Tab, Shift+Tab og örvarnar. | Innsláttur virkar strax. Esc hættir við. Fókus fylgir reitunum og helst eftir stutta bið. | Reset Columns |
| Navigate → Measurements & Testing → Shrinkage Measurements | Sláðu **-1** í **Length 1 (mm)** og reyndu að skruna. Lestu skilaboðin um jákvæða lengd. Ýttu á Esc og skrunaðu aftur. | Ógilt gildi vistast ekki. Ritillinn helst við rétta röð. Eftir Esc er hægt að fletta áfram. | Aðra mælingareiti meðan villan er virk |
| Navigate → Materials & Setup → Materials | Sláðu **Test Blue** í **Color** í efri hluta listans og dragðu strax niður í tvær sekúndur. | Skrun heldur áfram þegar vistun fer fram. Þegar þú flettir sjálfur upp sést gildið á réttri röð. | Delete, Archive, Reset Columns |

Ekki nota Restore, Recalculate, Update, Production eða FTPS og ekki flytja
prófunargögn í aðalgagnagrunninn.
