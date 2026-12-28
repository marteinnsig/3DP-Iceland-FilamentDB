# Flexural website integration — acceptance and delivery

## Filament averages · 2026-12-28

The owner approved the preview and requested Release promotion and website
publication on 2026-12-28. Filaments replaces All Samples and Sample 1–5 in
the graph. The dropdown uses the same filtered material rows as the rest of
the database. It lists unavailable
products separately at the end and preselects up to five from the largest
compatible group. Explicit choices survive redraws while still visible. Clear
selection leaves the chart empty. Opening a bar's details preserves the comparison.

The app exports one mean per measured stage and filament. Each coordinate
pair uses the same non-excluded valid readings, including real zero. Nominal
coordinates use each specimen's own geometry before averaging. Each plot has
its own count. Final and Fracture remain separate. Guides follow the plotted
positions, require common specimen evidence and never bridge missing stages.
Partial observations remain available in Recorded observations. Summary-only
exports omit both the raw evidence and the mean points.

The existing website Verification checks and `Tools/Test-FlexuralWebsite.cjs`
cover the new mean populations, filter membership, comparison limits, guide
ordering, privacy and reused template behavior. The existing guarded smoke
scenario owns Full Data Verification. No native input, AutomationId, schema,
seed, approval scope, business data or publication change is required.

### Evidence from the local preview

- The validated automatic backup from 2026-12-28 at 03:14:57 remained unchanged.
  All 277 material statuses matched. Of these, 185 had paired readings.
  Independent checks reproduced 1,864 stage averages across both plots,
  including both coordinates and each point's sample count.
- Chrome checked the dropdown, search, five-choice cap, removing and clearing,
  switching plots and regions, keyboard activation, bar details, main Search,
  Base material and Reset filters. Selecting PLA left 131 options. The 390 px
  viewport fit the graph without horizontal scrolling. These were browser
  checks on the local HTML. A physical phone was not tested.
- Three filaments reached their mean maximum before the reference position.
  A regression test checks the ordering of those guides. The keyboard test
  exposed an invalid SVG click call, now fixed for Enter and Space.
- Debug and Release built without warnings or errors. Pure website checks,
  the neighboring chart tests, Help coverage, documentation and package audit
  passed. The exported whitepaper explanation on page 22 was rendered and
  checked. Final preview scripts and data matched the browser-tested output.
- Retained in `.private/flexural-averages-20261228` with the browser checks,
  screenshots and 54 verified candidate files. Application DLL SHA-256
  `90ECC04940C51DEA8ABA9B512CAD23F6F7DD996E8F922EFECBCC22E6EF0BC08B`.
  The preview used an isolated copy and left the active database unchanged.
- Full Data Verification passed 518/518 with zero N/A on that same DLL.
  A disposable diagnostic invoked the native Verification Center report after
  startup using a copy of the tester seed, with updates and publishing blocked.
  The seed hash was unchanged. See `full-verification.txt` and
  `full-verification.json` in the local review folder.
- Windows UI automation timed out on NavigateFlexibleMaterialTestingTab in
  `20261228033148-b52d6f89` and on main-window discovery in
  `20261228033356-f7c569b6` and `20261228033745-73ecf055`. The failure reports
  are retained separately from the direct Verification result. The runner,
  timeouts, owned-process checks and profile permissions were unchanged.
- A standalone run on the final build, `20261228033849-e17d3d8c`, and the
  isolated retry `20261228042753-abb53faa` each passed 23 steps including
  navigation and central Help. Windows UI Automation
  timed out waiting for the Verification Center window. Full smoke, UI report
  export and exact end-of-run business-state recovery remain unconfirmed.

### Owner approval and delivery

- The 54-file accepted build was copied to the normal Windows Release
  directory after saving and verifying the previous files. Five files changed.
  All 54 installed SHA-256 hashes matched the reviewed build. No rebuild,
  installer, portable ZIP or update feed change was needed. Promotion evidence
  is in `delivery/promotion.json` under the local review folder.
- The owner approved the graph. Separate in-app Help readability feedback
  was not recorded. The existing `website.preview` destination owns the
  updated instructions.
- The native Production export used the current 277 active materials, with
  185 measured Flexural materials and 922 specimens. All specimen data
  matched the preceding live site. Compared with the earlier preview backup,
  MAT0217 now includes its completed fifth reading at Reference, Maximum
  and Final. The other 184 sets of means matched the preview exactly.
  The production check independently reproduced all 1,864 stage means and
  their paired sample counts. No preview payloads were present.
- Local validation checked SHA-256 and size for 5,261 allowlisted files
  (300,549,182 bytes), including 875 report entries covering 275 public
  MaterialIDs. The production index SHA-256 is
  `79264F36FE5EBF5C2AC3C1907EDEE845968690A5E4152356C1B7671E47616624`.
  Local evidence is in `delivery/audit.json` and `delivery/website-production.log`.
- The guarded Production publisher backed up and staged the 3,506 changed
  files before activating them with the root index last. Of the 5,261 files,
  1,755 were unchanged. The public [Flexural Behavior Explorer](https://3dpiceland.is/#flexuralBehaviorExplorer)
  was checked twice over HTTPS. The HTML matched after accounting for public
  email protection, the data matched exactly, and all six inline scripts and
  thirteen style blocks matched the delivered CSP. The report catalog,
  methodology PDF and one material report matched their planned SHA-256
  values. See `delivery/live-parity.json` and `delivery/result.json`.
- Live Chrome testing covered the anchor, main filters (277 total, PLA 131,
  Polymaker 10), five-choice cap, clearing, search, keyboard and table
  interaction, both plots and a 390 px viewport. Screenshots and browser logs
  are in `delivery`. The CSP blocked existing inline style attributes in the
  methodology schematic, secondary panel margins and Reference/Peak legend.
  No violation was attributed to the explorer. The same style attributes
  were present in the preceding public HTML. See `delivery/live-csp.json`.

### Read-only owner review

| Where | Action | Expected result | Do not click |
|---|---|---|---|
| Browser → local `preview/index-test.html` → Filament Database | Press Ctrl+F, find **Flexural Behavior Explorer**, then press Esc. | Up to five colored filament names and their averages appear. | No desktop export or publish action is needed. |
| Flexural Behavior Explorer → Filaments | Click **Clear selection** inside the menu. Check five names, then click **Done**. | Each name has one color and a set of averaged points. A sixth choice is disabled. | — |
| Same graph → Plot | Select **Stress–Strain (nominal)**. Tab to a point or tap it, then expand **Average values by filament** and **Recorded observations**. | The tooltip and averages table agree in % and MPa. The second table lists the source readings. | — |
| Filament Database → Search at the top of the page | Enter **Polymaker**, return to the explorer and open **Filaments**. | Only matching names remain. Unavailable pairs cannot be selected. | — |
| Local review folder → `Review-Help.cmd` | Double-click the launcher. Check for **VERIFICATION / DISPOSABLE** in the title bar. | The test application opens an isolated copy of the tester seed. Stop if that label is missing. | The executable inside candidate |
| Test application → Help → Documentation | Search inside **3DPIceland Help** for **Flexural Behavior Explorer** and open **Website Preview reference**. | Selection, means and both tables match the preview. | Generate Production, Publish, FTPS, Restore, Recalculate, Update |

## Earlier implementation and acceptance history

Owner authorization, 2026-12-07: implement the five website stages and inspect a
local preview before any live-site update. This supersedes the earlier UI deferral.
The simple desktop measurement table and normal accepted Release are preserved.

## Implementation contract

- Five independent primary material comparisons: Estimated Flexural Modulus,
  Stress @3.5%, confirmed Strength, Extended Peak and Strain at Break.
- One extended metric selector for retention, final force, survival, fracture and CV.
- One shared Behavior Explorer, at most five products; All Samples inspects one.
  Recorded role points retain exported provenance. No invented origin, continuous
  force history, interpolation, smoothing or toughness calculation.
- Existing comparison, optional radar, price analysis and material details reuse
  central exported values. Overall weights remain unchanged. Only the approved
  5000 MPa = 100 modulus radar normalization is introduced.
- Methodology Portal and whitepaper share the same definitions and limitations.

Public export still requires selected, approved, non-development data. Raw point
publication additionally requires public-detail opt-in. Local draft review is
explicitly labelled, does not mutate stored approvals and cannot be generated as
Production. Source owner data is read only from a validated automatic backup;
the active owner database is neither copied nor mutated.

## Tester and Help assessment

Extend pure website Verification and deterministic browser-logic checks for
metric populations, missing/zero values, error-bar eligibility, configuration
compatibility, selection limits, escaping and public/local-review boundaries.
Existing guarded native input and Full Data Verification remain applicable.
No new WPF data-entry surface or destructive tester scenario is introduced.
Responsive layout, tooltip readability, chart clipping, touch/keyboard usability
and whitepaper readability remain visual owner acceptance.

The existing Website Preview Help destination describes the new chart navigation,
independent sample counts, discrete points, optional integration and approval
boundaries. Methodology source/portal changes preserve numerical verification.

## Owner preview checklist

| Where | Action | Expected result | Do not click |
|---|---|---|---|
| Local preview > Filament Database | Scroll to Flexural Performance (or search the page for that heading) | Five named comparisons; only valid exported metrics are shown; missing results are not zero | Production, Publish or FTPS in the desktop app |
| A Flexural bar | Hover, click or keyboard-focus the result | Correct product, unit, independent valid n and available SD; drill-down retains the same material | No public approval change is needed for local review |
| Extended Flexural Analysis | Change the metric | One reusable chart updates; configured endpoint, rates and evaluated populations stay explicit | Do not interpret provisional 20 mm as a validated safe equipment limit |
| Flexural Behavior Explorer | Select products and switch Force–Deflection / Stress–Strain | At most five products; only recorded valid points; no smoothed curve | Do not publish draft data |
| Explorer, All Samples | Inspect one product | Individual specimen points remain separate; missing fracture force is not invented | — |
| Existing comparison, radar and price sections | Choose an available Flexural metric | Raw units/normalization are explicit; no Overall-score change; absent prices/results are excluded | — |
| Methodology Portal / whitepaper | Open Flexural chapter | Same engineering definitions, independent statistics and provisional limitations | — |

Software gates and retained evidence are recorded by the implementation owner.
Live-site publication remains unauthorized until the owner reviews this preview.

Configuration comparison keys are version2 and include actual specimen width, thickness and span when recorded. A material with mixed specimen configurations is withheld from fixed-endpoint comparison charts; its descriptive data and individual points remain inspectable. No engineering values are recomputed in JavaScript.

## Retained preview evidence
71.0.28/schema54 is a preview only; normalRelease71.0.27 remains unchanged. Debug/Release0warnings/errors, pureC#export/privacy/configuration tests PASS; Node/DOM contracts include real generatedHTML, MaterialID collision regression, actualSD withnonzeroCV, focusreturn, 250products/1250bars/5charts and template script compilation. Actualpreview sourcebackup071428_700.bak remainedhash-identical; activeownerDBnevercopied. Sourcefixtureoverrides are included in compatibility/known-metadata eligibility; unknown override cannot inherit baselinefixture approval. Allfivewebsite stages are implemented for preview; desktop/mobile visual and PDF readability remain owneracceptance. BrowserfileURL policy blocked visualinspection; no workaroundattempted. Tool-ownedreview path Tools/FlexuralWebsitePreview maintains clearlocal/public separation. Software artifacts/evidence retained .private/flexural-website; finalpackage retains App/Docs/Reports/Preview. No live/TestFTPS, installer/update or normalReleasepromotion performed.

Final exact-candidate runtime:20261207074513-9805cfe9 PASS/errornull; Full Verification505/505; actual nativeclick/Tab/headercontractPASS; exact baseline/final business-state recovery. Candidate snapshot captured during final test and checked again for packaging. Source backup SHA25607038438AF85564838220CE98154A64A80E2B818E1285D490FEA3104D87694EA remainedunchanged. Final preview .private/flexural-website/preview/index-test.html; checklist WHAT_TO_TEST_NOW.md; ZIP delivery/FilamentDB-71.0.28-Flexural-Website-Preview.zip. Owner visual/mobile/PDF acceptance pending, no publication or normalReleasechange. Supported offlinegenerator replaces the private prototyping harness; retained failures/evidence remain separate. No broad commit/push mixed unrelated workspacechanges.

##71.0.29 owner refinement
Straight guide lines link valid recorded points within a specimen, not across explicit invalid/missing readings or between specimens. Maximum→Fracture is valid when fracture is the terminal observation and no Final was performed. No interpolation of measured values, smoothing, synthetic origin or integration/toughness. InternalMaterialID attributes remain stable; user-facing IDs and n= notation removed in favor of product labels and Samples wording in tooltips. All fixture configuration selectors, handlers and state retired; automatic known compatible cohorts remain enforced. This supersedes earlier no-line presentation and manual selector descriptions. Root updated methodology/Help and numerical/privacy/gap/identity contracts; no WPFinput change.

Latestownerdecision29: FlexuralModulus radaraxis alwaysenabled, no checkbox/handler/state.5000MPa=100 unchanged,missingresultstaysN/AandOverallunchanged. This supersedes earlieroptionalaxis descriptions. No editableWPFsurface changed. Focusedwebtests andFullVerification required; nativeCRUD foregroundabort retained separately, never bypassed.

29 finalpreview: Smokeprofile20261207080506-d2ca6dc4 PASS/errornull/exact businessstate recovery;505/505FullVerification. PurewebsitecontractsPASS, real25recordedpoints/20straightguides. The separate earlierCRUDprofile33888816 abortedwhen its owned-windowmouseguard couldnotconfirmforeground/hittarget; it is retained,notreportedPASS or bypassed. NoWPFinputcontractchanged; existing28/owner27nativeinputacceptance retained. Checkbox/fixtureselectorelements,handlers,state retired. Samewebsite.previewHelpdestination maintained; nativeWPFcontrolownershipunchanged, HTMLcontrolscoveredbyfocusedDOMcontracts. No normalRelease/liveupdate.

30 layoutonly: EngineeringComparison now immediately after Overall combined strength rating. No new control/label or Help destination; existing navigation still FilamentDatabase. Help ownership unchanged; no low-value ordering-only tester scenario added. Existing website export/JScontracts andDebug/Release verify candidate; previous29Full505/505 retained as unchanged engineering evidence.

## Owner preview acceptance —2026-12-07
Owner reviewed the actual localpreview and accepted current71.0.30 presentation ('já held að þetta sé fínt svona'). Acceptance covers shown Flexuralwebsite layout, specimen guide lines, simplified labels/no fixture selectors, always-enabled5000MPa modulus radar, and EngineeringComparison immediately below Overallcombinedstrength. This records the shownpreview acceptance only; no claimofseparatemobile/performance/PDFreadability testing. Live/TestFTPS publication, normalReleasepromotion and databasepublication approvals are not authorized by this acceptance and remain unchanged. Source preview/candidate/evidence retained .private/flexural-website. Existing unrelatedworkspacechanges preserved; no broadcommit/push bundled them.
