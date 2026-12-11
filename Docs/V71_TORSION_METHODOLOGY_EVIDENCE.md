# v71.0.1 Torsion methodology evidence

The Methodology portal owns a dedicated `methodology-torsion` card and navigation
destination. The established native mechanical-testing whitepaper owns section
5A, “Torsion: comparative peak torque”. The torsion card links to the existing
`3DPIceland_Labs_Mechanical_Testing_Methodology_v1.0.pdf` route; website export
regenerates that companion PDF through `DocumentationEngineService`. A new
unmanaged PDF route or external information source is unnecessary.

Both surfaces describe five independent Flat and five independent Upright printed
specimens per MaterialID, direct peak torque in N·m, orientation-specific mean,
sample SD (n−1), CV%, numeric sample count, measurement date and the existing
sample-count confidence convention. Missing readings remain missing; measured
zero counts; SD requires two readings; CV is unavailable at zero mean.

The material radar reference is provisional and versioned: the average of available
orientation means divided by 2 N·m, multiplied by 100, capped at 0–100. A measured
single orientation supplies the score with explicit missing coverage. No measured
orientation means no score. The reference never follows the current dataset maximum
automatically. This extension does not add Torsion to Overall or Consistency.

No specimen geometry, grips, loading rate, angle, calibration, equipment capacity
or ISO/ASTM compliance is inferred. Peak torque is not a geometry-normalized strength
in MPa, torsional modulus, failure angle or design allowable. Physical setup details
must be documented before comparing unlike specimens or fixtures.

`TorsionMethodologyVerification.VerifyContract()` checks matching portal/whitepaper
ownership, sample/statistics/reference/missing-value and score-boundary statements.
The isolated source-based native-renderer harness passed and generated a 42-page
whitepaper in `.private/v71-torsion-methodology`. All 42 pages were rendered and
visually inspected in contact sheets, with cover and torsion pages 15–16 inspected
at full size. A clipped summary and an orphan continuation word were corrected.
The final full-application build/export must regenerate the PDF with its exact
assembly release label; the preview harness used existing source constants and a
v71.0.1 preview label.

Desktop (1440 px) and mobile (390 px) portal previews were rendered and inspected.
At 390 px, document scroll width equals viewport width. The existing owner-added
Tensile “Information about layer orientation” link is preserved. The first sandboxed
headless-browser launch failed; a disposable headless run outside the sandbox passed.

The website and PDF changes are local implementation/preview evidence. No live
publication or owner-data mutation occurred in this subtask. Visual/readability
acceptance remains part of the owner handoff for the integrated increment.

## Exact integrated candidate PDF

Regenerated from the integrated v71.0.1 TORSION-ANALYSIS Release assembly without source stubs. The native methodology verification contract passed. Final 42-page PDF and embedded portal preview are retained under .private/v71-torsion-analysis/preview. All final pages were rendered and visually reviewed; cover, matrix and torsion pages were also inspected at full size. pdf-verification.json records exact PDF and source assembly hashes. Poppler reported its existing Symbol-font warning, with no visible glyph defects on reviewed pages.

## Final delivery assembly refresh

The exact-assembly probe was rerun against the final Help-aligned delivery build at
artifacts/torsion-analysis-delivery/bin/FilamentDbApp/release. Its assembly SHA-256 is
83B6FED4A8B81962E617E4BBA589523B0B2242A4A683BDCA770EC6E0F27DF615.
The regenerated 203,488-byte PDF has SHA-256
53844630CF037F09EADF0DEB673438138F33C7D60E4D712CB45C50A2D9762B8C,
exactly matching the already rendered and inspected 42-page PDF. Native methodology
verification passes; the recorded visual evidence remains valid for the final bytes.


## Accepted publication and incident correction — 2026-12-05

Owner accepted the presentation and authorized normal Release/live publication. The initial
byte-parity checks missed the response CSP block; prior chart rendering was restored before
repair. The repaired live page now passes actual HTTP/browser checks for Izod, Charpy and all
other tested families plus Torsion. Native v71.0.3 includes a fail-closed prepublication guard,
Debug/Release and Full Verification 489/489 PASS. Exact normal Release files are verified.
Full chronology, retained negative/positive proofs and future publication contract:
Docs/V71_CSP_PUBLICATION_INCIDENT.md. Formal Help-readability closure is tracked separately.
