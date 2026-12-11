# Flexural immediate Tab input — preview71.0.23/schema54

Roadmap2p addresses reported input delay against accepted Tensile behavior. The page
remains one bare table, one row/material and five samples. No new tabs, buttons, options
or data/schema/calculation changes. Software gates PASS; final full CRUD restart/recovery
and owner acceptance remain pending. No arbitrary latency guarantee is claimed.
Canonical71.0.9/normal Release unchanged.

Use the supplied VERIFICATION / DISPOSABLE preview and designated fixture only. The
ordinary owner app may remain open. These edits do not authorize real owner-data changes.

| Where | Action | Expected result | Do not click |
|---|---|---|---|
| Preview > Navigate > Measurements & Testing > Tensile Measurements | On designated fixture click a numeric cell once and type, then Tab and type immediately | Establish accepted one-click/next-editor behavior for comparison | Production, FTPS, Update, Restore, Delete |
| Preview > Navigate > Measurements & Testing > Flexural Measurements > fixture Sample1 first force | Click once, type10; press Tab and immediately type32 | Next editable cell is an active editor immediately; typing enters32 without a blue-cell pause or extra click | Peak without genuine evidence |
| Same row > next numeric cell | Press Shift+Tab and immediately type a correction; commit | Previous editable editor accepts text immediately, correct raw value saved | Guarded runtime actions |
| Same row > numeric inputs | Use Left/Right/Up/Down where applicable and immediately type | Predictable editable destination; calculated/status cells skipped; focus not stolen by save/recalculation | Retired controls from old checklists |
| Same row > Sample1/Sample2 force pairs | Enter valid pairs using Tab without pausing for calculations | Values persist and same-row modulus/count/SD/CV update without blocking next typing | Do not treat missing metrics as zero |
| Same row > numeric input | Enter a designated invalid value such as negative force, commit, then correct or Escape | Invalid input visibly rejected/stays correctable; navigation/save never silently bypasses validation | Do not force-save invalid data |
| Same row | Open and leave a full-precision numeric editor unchanged, then move with Tab | No raw rounding or provenance/publication mutation from unchanged editor | Production/live controls |
| Preview | Close normally, reopen same saved manifest/profile | Correct committed values retained; table-only layout remains | Do not create a fresh profile for restart acceptance |
| Preview Help window | Search Flexural and read input paragraph | Immediate next-editor typing and explicit validation/save timing match runtime | Help search does not authorize guarded actions |

Software verification must trace BeginningEdit/editor preparation, routed keys, commit,
deferred work, recalculation, row refresh and any rebind/focus callbacks through the shared
accepted Tensile path. No timing threshold or successful latency result is assumed until
measured evidence is recorded. Owner perception and actual immediate typing remain required.

## Evidence and closure

Debug/Release PASS with zero warnings/errors; harness PASS. Standalone WPF routed
Tab/Right/Left and rejected input/five text compositions under24 queued Render callbacks
before Idle PASS. Actual Flexural SQLite commit Tab S1 F2→Ref F focused the next editor
before dispatcher work; compositions27 then3 preserved273 and exact JSON restore PASS.
Full Verification504/504 PASS. Full CRUD restart/final exact recovery awaits lead
confirmation/hash; no final recovery PASS is inferred here.

The actual app's implicit TextBox style queued duplicate SelectAll after typing.
MainWindow GotKeyboardFocus now exempts canonical FAST-grid ownership tags (including
Tensile); other fields and shared Tensile defaults remain unchanged. The first actual
profile431c6b66 and failure log are retained; the assertion was not relaxed. Owner keyboard,
perceived latency and Help readability remain pending. Existing2o.4 source-retirement
cleanup remains open after replacement runtime acceptance; automatic-review deletion
block is not bypassed. No normal Release promotion, push or publication inferred.

Final software evidence: profile20261207054134-ed50e136 guarded CRUD/restart/exact business-state recovery PASS; actual immediate Tab input and raw recovery PASS. The dispatcher has the destination editor before the next Input event, and27 then3 remains273. Full504/504; Debug/Release0warnings/0errors. Standalone24Render/5TextInput-before-Idle harness PASS. Failed first real-input profile431c6b66 is retained privately; the main-window implicit SelectAll defect was fixed without relaxing assertions. Owner physical acceptance remains pending;2o.4 source retirement unchanged.
