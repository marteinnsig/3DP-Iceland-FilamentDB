# Combined mouse and keyboard input — preview71.0.24/schema54

Roadmap2q corrects the owner-reported23 regression: Tab works, but a mouse click only
selects blue and does not allow immediate typing. Both paths must work in the same
session. Software and owner acceptance pending; no performance result assumed.
The bare85-column/45editable table, data, calculations and schema54 remain unchanged.
Canonical71.0.9/normal Release unchanged. No extra UI or publication is authorized.

Use the supplied VERIFICATION / DISPOSABLE preview and designated synthetic fixtures.
The ordinary owner app may remain open. Test below only in disposable data.

| Where | Action | Expected result | Do not click |
|---|---|---|---|
| Preview > Navigate > Measurements & Testing > Tensile Measurements > fixture numeric input | Physically click once and immediately type a short value; Tab and type next value | Accepted comparison: one-click editor and immediate next-editor typing in one session | Production, FTPS, Update, Restore, Delete |
| Preview > Navigate > Measurements & Testing > Flexural Measurements > fixture Sample1 first force | Physically click once and immediately type10 without another click | Actual editor receives10; blue selection alone is insufficient | Peak without genuine evidence |
| Same row > next force | Press Tab and immediately type32 | Next editor receives32; mouse fix must preserve working Tab behavior | Guarded runtime actions |
| Same session > another editable numeric cell | Physically click once, immediately type a valid value, then Shift+Tab and immediately type correction | Click and backward keyboard entry both work; no focus theft or delayed select-all erases text | Retired controls from old checklists |
| Same session > input cells | Alternate mouse click→type and arrow/Tab→type several times | Both routes stay usable; calculated/status cells skipped by keyboard | Do not double-click to hide a failed one-click contract |
| Same row > numeric cell | Enter designated invalid negative force, commit, then correct or Escape | Validation remains explicit; invalid raw input is not silently saved | Do not bypass validation |
| Same row > full-precision input | Click and leave unchanged, then Tab | No raw rounding, provenance or publication mutation from unchanged editor | Production/live controls |
| Same row > computed columns | Inspect modulus/count/CV and applicable metrics after valid pair commits | Calculations update without losing the editor just entered | Do not treat missing results as zero |
| Preview | Close normally and reopen exact same saved profile/manifest | Correct committed values persist; repeat click plus Tab in the same reopened session | Do not create a fresh profile for restart testing |
| Preview Help window | Search Flexural, read input paragraph | Existing one-click and immediate keyboard-entry promise matches actual runtime | Help search does not authorize guarded actions |

Existing Help text already states the required one-click/immediate typing contract;
no extra prose or control is warranted for this correction. Registry ownership advances
to24 and acceptance evidence must cover physical click and keyboard paths together.

## Evidence and closure

Lead records minimal fix, actual physical-click/live keyboard combined evidence,
Debug/Release, guarded CRUD/restart/exact recovery and Full Verification after completion.
Owner combined mouse/keyboard, perceived responsiveness and Help readability remain
pending.2o.4 source cleanup remains blocked pending replacement runtime acceptance;
no deletion retry/request is part of this correction. No normal Release/push/publication inferred.

Final software evidence: .private/flexural-click-tab/evidence/accepted-crud from20261207060234-9b6b45cd, CRUD/restart/exact business-state recovery PASS;3native clicks/down/up, immediate typing and Tab in same session, open-editor back-click and Sample5 horizontal scroll PASS. Full504/504; Debug/Release0warnings/0errors; combined routed input/harness/Help/docs PASS. Owner runtime acceptance remains pending. Retired source2o.4 remains subject to the recorded approval boundary.
