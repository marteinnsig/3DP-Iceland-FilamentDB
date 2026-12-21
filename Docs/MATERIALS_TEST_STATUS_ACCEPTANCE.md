# Materials → Filters → Test status · 2026-12-21

The owner confirmed that the filters worked and requested the normal local
Windows Release on 2026-12-21. **71.0.35-TEST-STATUS-PREVIEW** is now in
`App\FilamentDbApp\bin\Release\net9.0-windows`. The build label stays unchanged
because the accepted files were copied directly. Five files changed and
all 54 matched the accepted inventory by size and SHA-256.

The retained candidate, verified 54-file predecessor in `previous-release-20261221`
and `evidence/release-promotion-20261221.json` are under
`.private\materials-test-status-20261221`. No owner database, WebView2
profile, website or installer/update distribution was changed. The owner
did not report individual checklist or Help readability results.

The owner requested the full local Release source on GitHub, including
the [workspace scrolling changes](WORKSPACE_SCROLL_ACCEPTANCE.md) and
the measurement limits already present in the tested app. Tensile allows
up to 1000 N, Torsion up to 10 N·m, and Flexural Max D and Break D up to
20 mm. The filter itself does not change these limits.

## Scope

Test status uses the existing Materials checkbox menu. Its first two choices
follow overall Tested Status. Tested includes partially tested materials.
Each of the ten In columns has its own Tested and Not tested choices.
The Flexible pair reflects any linked evidence represented by In Flexible.
Legacy Impact remains independent of overall completion.

Choices within Test status use OR. Search, Category and other filters still
intersect that result. Each option count ignores the selections in its own
menu and counts distinct Material IDs. The Materials manager can include
archived rows. The active visible scope used downstream excludes them.
No measurement calculations, editor, database schema or export rules changed.

Selected keys persist in the existing local workflow preferences. Earlier
preferences with no TestStatuses list load with all statuses visible.
The menu stays open when its options are unchanged. After a measurement
changes, the app updates counts and refreshes filtered views after editor
navigation. The existing Tensile FAST commit path and active-editor guard
still apply. On startup with saved statuses, selection waits for measurement
flags to finish loading.

## Software checks

- Both isolated solution builds completed with zero warnings and errors.
  The NuGet audit reported no vulnerable direct or transitive package.
  All 54 retained files matched the Release build. The application DLL SHA-256
  is `1BB403A82560CE6EA10B676254B2B6DF55B49F7DECF63CAA28783D629EB32656`.
- Smoke profile `20261221170225-84ff460b` passed 31 steps and 518/518 Full
  Data Verification checks. The owned menu showed both missing Tensile and
  missing Flexural checked at once. Clear restored the initial summary.
  The profile's final business state matched its baseline. The source seed
  hash stayed unchanged. The retained menu image is in that run's evidence.
- Guarded CRUD profile `20261221170457-7ca64890` passed all 56 steps and
  518/518 checks with the same candidate. After restart, removing the last
  numeric Izod or Charpy reading changed its pair even with notes or NB
  remaining. Restoring the reading restored membership. The test recovered
  its baseline business state exactly and left the source seed unchanged.
- A separate UI Automation check on the same disposable dataset showed
  10 of 221 rows missing Tensile. Adding missing Heat showed 32 distinct
  rows. The two selections and 32 rows survived a normal close and restart.
  Clear All Filters restored all 221. The first attempt timed out on the
  UI Automation close request. A normal Windows close finished cleanly,
  and a fresh profile passed both launches using that close method.
  See `evidence/restart.json` and `evidence/Check-FilterRestart.ps1`.
  The pre-existing launcher names these temporary profiles flexural-owner.
- The tester now discovers all seven filters and requires a mandatory check
  for all ten pairs, aggregate status, overlapping choices, counts, other
  filters and clearing. Workflow preference tests cover absent and null lists
  and a two-choice round trip. No new tester permissions or seed refresh.
  The shared control and its existing AutomationId prefix remain in use.
- The Help gate passed for 820 controls, including all seven shared menu
  instances, and the release documentation audit passed. The worktree
  whitespace check still flags the pre-existing trailing blank line at the end
  of `WorkflowPreferencesService.cs`. The filter changes add no whitespace errors.
  Unrelated workspace edits were preserved.

## Prófun eiganda án breytinga á mælingum

Prófið notar afrit af prófunargrunni. Fjöldatölurnar hér eiga við það afrit.
Síurnar breyta aðeins staðbundnum stillingum prófunarafritsins.

| Hvar | Aðgerð | Væntanleg niðurstaða | Ekki smella á |
|---|---|---|---|
| Verkefnismappan → `.private\materials-test-status-20261221` | Tvísmelltu á **Resume-OwnerPreview.cmd**. | Hausinn sýnir **TEST-STATUS-PREVIEW** og titilstikan **VERIFICATION / DISPOSABLE**. Hættu ef annað merkið vantar. | Exe-skrána í candidate |
| Aðalgluggi → Navigate → Materials & Setup → Materials → Filters | Veldu **Clear All Filters** og opnaðu **Test status**. | Efst sjást **Tested** og **Not tested**. Fyrir neðan eru tveir valkostir við hverja mælingu. | Delete, Archive, Reset Columns |
| Sama valmynd | Veldu **Tensile – Not tested**. | Valmyndin helst opin. Tíu efni eru með **No** í **In Tensile**. | Mæligildareiti |
| Sama valmynd | Veldu líka **Flexural – Not tested** án þess að halda Ctrl niðri. Ýttu á Esc. | Báðir valkostir sjást undir hnappnum. Öll 221 efnin í þessu afriti vantar Flexural. Ekkert efni tvítelst. | Delete, Archive |
| Materials → Filters → Test status | Taktu hakið af **Flexural – Not tested** og ýttu á Esc. Lokaðu glugganum með X og opnaðu sömu flýtileið aftur. | **Tensile – Not tested** helst valið og tíu efni sjást aftur. | Update, Restore, Recalculate |
| Materials → Filters | Smelltu á **Clear** við Test status. Opnaðu síuna aftur og veldu efsta **Not tested**. Ýttu á Esc og veldu svo **Clear All Filters**. | Fyrst sjást öll efni, svo fimm án heildarprófunar og loks öll aftur. | Delete, Archive |
| Help → Documentation | Leitaðu **inni í 3DPIceland Help** að **Find missing measurements**. Opnaðu **Materials controls and fields** og lestu dæmið. | Textinn útskýrir fjölval, fjölda og muninn á heildarstöðu og einstökum mælingum. | Verification Center, Restore, Update, Production, FTPS |
