# Flexural website integration — local preview acceptance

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
