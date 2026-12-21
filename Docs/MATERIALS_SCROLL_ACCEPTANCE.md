# Materials live scrolling · 2026-12-18

**Stage 1 of the owner-approved sequence.** Separate `71.0.35-MATERIALS-SCROLL-PREVIEW`
candidate. The owner confirmed smoother scrolling and requested the
[workspace extension](WORKSPACE_SCROLL_ACCEPTANCE.md). The measurements and
original instructions below describe this first preview. The combined runtime was accepted on 2026-12-18. Individual
Help results were not reported. The installer,
updates, public site and owner database remain outside this preview.

## What changed

Only the Materials factory opts into live scrollbar movement and bounded reuse
of text drawings. Both axes follow a drag. Width, height, pixels per DIP, font,
color, culture and text distinguish the entries. Long text above 256 characters
bypasses the cache. The per-view cache evicts the oldest entry at 2,048 items.
Selection, borders, editor placement, validation and checkboxes remain live.
The view still draws only the viewport. The scroll timer now includes the work
of closing an editor during a scroll event.

Materials and Tensile share the owner-drawn editor layer. Their input route
uses cell activation, deferred focus, routed key handling, CloseEditor and the
existing canonical apply callback. WPF DataGrid BeginningEdit, PreparingCellForEdit,
CellEditEnding and ItemsSource rebinding are outside this path. The shared change
scan now obtains a row index directly. Explicit same-value catalog confirmations,
raw precision, validation, cancellation and save timing remain intact. The
post-edit filter refresh and validation preserve position when row membership
is unchanged. Intentional selection reveal and direct navigation remain enabled.
The 450 ms timer still performs canonical work on the UI thread.

The existing 59-column registry, saved layouts, AutomationIds and
`materials.controls-fields` Help destination are retained. The tester now
requires the mandatory scrolling result in Verification. It checks live
Materials and deferred Tensile plus detached editor, selection and filter
behavior. No extra scenario, production rights, owner access, schema change or
seed refresh. Retirement of snapshot controls and other unused code is step 2.

## Repeatable comparison

Detached .NET 9.0.23 WPF harness using the current grid source and synthetic
rows, 59 columns, 1500 × 800 layout, seed 42, tiered compilation disabled.
The harness alternated jumps between the upper and lower 40% of the scroll
range. Each pass used 20 warm-up jumps followed by 60 measured jumps.
The comparison used the same current surface with the Materials option off,
on and off again. Timings include WPF layout and dispatch through idle.

| Rows | Off · median | Live + cache · median | Off again · median | Live · p95 | Allocations per jump, off → live |
|---:|---:|---:|---:|---:|---:|
| 275 | 17.154 ms | 5.608 ms | 18.731 ms | 6.827 ms | 3612 → 707 KiB |
| 1,000 | 17.603 ms | 6.146 ms | 17.340 ms | 9.224 ms | 3612 → 728 KiB |

At both sizes the 1460 × 735 grid crop matched pixel for pixel at 96 DPI
at the top, an intermediate offset and the bottom. Another 15 comparison
crops matched at horizontal offsets 0, 401.25 and 1770 across a scale
sequence of 100%, 125%, 150%, 200% and back to 100%. Passive refresh at the
bottom retained both position and the first selected material. A separate
2,400-row trial reached the 2,048-entry limit, followed 135 vertical commands
with selection intact, and rendered an edit and its reversal correctly.
A 90-step scroll with a pending edit took 1.409 s. The simulated filter and
validation refresh at 459 ms preserved the viewport, exactly one edit reached
the callback and re-entry kept the new editor. The harness used synthetic
services and no database writes. It measures neither physical pointer-to-display
latency nor the cost of real SQLite persistence. Owner observation is still needed.

## Checks and handoff

Isolated Debug and Release solution builds passed with zero warnings and errors.
The NuGet audit covered all four projects including transitive packages.
Help coverage passed for 814 XAML candidates. Release documentation checks
passed with known historical warnings. Scoped whitespace checks passed.
An existing unrelated trailing blank line in WorkflowPreferencesService.cs
remains outside this change. Preview bytes include the workspace's existing
unreleased measurement-limit changes. No acceptance is inferred for them.

The 54 retained files matched the isolated Release output. Candidate and
private evidence are under `.private/materials-scroll-20261218`. On the first
build, smoke profile `20261218002812-cff828c4` passed 516/516 Full Data
Verification checks with zero failures or N/A, exact business-state recovery
and unchanged seed.

The first CRUD run `20261218003020-5b7923c1` passed the 516 checks before
the disposable Torsion fixture attempted to submit 20–50 N·m under an existing
10 N·m ceiling. The app rejected the fixture, the tester timed out, and this
failed disposable copy did not recover its baseline. The profile, evidence
and prior candidate were retained. The canonical seed stayed unchanged.

Only test inputs and assertions changed on the second build. The five Flat
samples are 2, 4, 6, 8 and 10 N·m, with mean 6 and sample SD √10. Rejection
of 10.01 N·m must leave both canonical and saved values unchanged. The same
guarded scenario still checks independent orientations, statistics, geometry,
restart and recovery. No production limit, calculation or seed changed.

On the corrected build the first retry, `20261218003412-9cbace47`, stopped
on a Windows UI Automation timeout waiting for Verification Center. It did
not reach fixture creation. The failed profile was retained with no claim of
baseline recovery. No assertion, timeout or access policy was changed for
the retry. Opening Verification Center currently builds the full profile
separately for the report, status and color. The roadmap records this
duplicate work for review in stage 2. Its contribution to this timeout has
not been isolated.

Guarded CRUD run `20261218003622-6cb0f5d5` passed all 54 steps on the same
corrected candidate. Full Data Verification passed 516/516 with zero failures
or N/A, including the new mandatory Materials check. The runner confirmed
physical Flexural click and Tab, periodic Materials autosave, Torsion limits,
restart persistence and deletion. The final business-state hash matched the
baseline exactly. The seed file hash and the ordinary Release DLL hash remained
unchanged. All 54 retained files matched the isolated build again after testing.

## Prófun eiganda

Prófaðu aðeins í glugga sem sýnir **MATERIALS-SCROLL-PREVIEW** í hausnum og
**VERIFICATION / DISPOSABLE** í titilstikunni. Ef annað merki vantar skaltu sleppa prófun.
Engin þörf er á að opna venjulega Release-forritið.
Ef glugganum hefur verið lokað skaltu opna
`.private\materials-scroll-20261218\Resume-OwnerPreview.cmd` í verkefnismöppunni.
Sú skrá opnar sama prófunarafrit aftur. Ekki ræsa exe-skrána beint.

### Skoðun án breytinga á efnum

| Hvar | Aðgerð | Væntanleg niðurstaða | Ekki smella á |
|---|---|---|---|
| Aðalgluggi → Navigate → Materials & Setup | Veldu **Materials**. | Efnislistinn birtist með dálknum **Material ID**. | Delete, Archive eða Reset Columns |
| Materials → lóðrétt skrunstika hægra megin | Dragðu sleðann hægt niður og upp, svo hratt að botni. Haltu músarhnappinum niðri í miðju dragi. | Raðirnar fylgja sleðanum áður en þú sleppir. **Selected MaterialID** breytist ekki við skrun. | Reiti í töflunni |
| Materials → braut skrunstikunnar | Smelltu fyrir neðan sleðann. Haltu svo Shift niðri og smelltu neðar á brautina. | Fyrri smellurinn flettir um síðu. Seinni smellurinn stekkur að smellistaðnum. | Delete |
| Materials → neðri skrunstika | Dragðu til hægri og svo til baka til vinstri. | Dálkar og fyrirsagnir fylgjast að. Texti og litir birtast rétt. | Dálkahausa og Reset Columns |
| Aðalgluggi → Help → Documentation | Í **3DPIceland Help** skrifarðu **Scrolling the Materials list** í leitarreitinn efst til hægri. Lestu **Materials controls and fields** og lokaðu Help með X. | Leitin finnur læsilega lýsingu á skruninu og vistun. | Verification Center eða uppfærslur |

### Aðeins í prófunarafritinu

| Hvar | Aðgerð | Væntanleg niðurstaða | Ekki smella á |
|---|---|---|---|
| Materials → síur | Ef listinn er síaður, smelltu á **Clear All Filters**. | Öll efni prófunarafritsins eru sýnileg. | Reset Columns |
| Materials → Product Line í fyrri hluta listans | Smelltu einu sinni, skrifaðu X og ýttu á Esc. Smelltu aftur, prófaðu Tab yfir í Marketing Name, Shift+Tab til baka og örvar innan svæðisins. | Innsláttur virkar strax. Esc hættir við X. Fókus fylgir færslunni og helst eftir stutta bið. | Delete, Archive, Add Material eða Duplicate |
| Materials → Color í fyrri hluta listans | Smelltu einu sinni, skrifaðu **Test Blue**, dragðu strax niður og haltu áfram í tvær sekúndur. Slepptu og bíddu. | Listinn fylgir sleðanum og hoppar ekki aftur að breyttri röð. Þegar þú flettir sjálfur til baka sést nýi liturinn. | Restore, Recalculate, Production, FTPS eða Update |

Prófunin á aðeins að breyta afritinu. Ekki flytja gögn úr því í aðalgagnagrunninn.
