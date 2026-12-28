# Flexural Website Integration — local preview implementation plan

Owner scope decision, 2026-12-07: the earlier desktop-only scope was completed and accepted.
The owner now authorizes all five website stages for a local preview before live publication.
The five stages in `Docs/Roadmaps/MASTER_ROADMAP.md` are authoritative. No stage below
authorizes publication or changes Overall score weights.

## Current architecture and prepared contract

The current site has application-generated SVG charts and reusable SVG/filter/tooltip
code in `WebsiteChartGeneratorService` and `FlexibleTestingPortal.html`. Inspect and reuse
these components before choosing an additional graph library. Do not assume Chart.js.
SQLite/MaterialID remain authoritative; engineering calculations stay in the application.

The existing Flexural payload is extended additively with `exportSchemaVersion: 2`
and a versioned `behavior` object. It contains method/fixture/configuration metadata,
configuration comparison keys, independent metric statistics and survival denominators.
Raw specimen points remain separately opt-in, selected/approved/nondevelopment only;
excluded specimens are omitted. The allowlist omits notes, operators, gauge serials
and other private metadata. A provisional method is not proof of a validated fixture.
Unknown fixture identity prevents standardized endpoint comparison; it is not invented.

Points retain roles and provenance. Accepted nominal positions are distinguishable from
manual overrides and unperformed defaults. Partial fracture markers preserve NULL force.
No origin, timestamps, interpolation, smooth curves or toughness are manufactured.
Acquisition chronology is unknown where the recorded fields do not establish it; a role
index must never be presented as a recorded acquisition timestamp or sequence.

## Stage 1 — Data and primary charts (implemented for preview; visual acceptance pending)

Approved data handling, five primary comparisons, shared filters/sort, product-specific
tooltips and optional sample-SD error bars. Primary metrics: Estimated Flexural Modulus,
Stress @3.5%, Flexural Strength, Extended Peak Stress and Strain at Break.

The owner's later explicit Strength decision supersedes the supplied website document's
old original-scope restriction: current Strength is a valid confirmed maximum regardless
of3.5%; Maximum Stress also includes unconfirmed maxima. Original-scope strength is only
a labelled diagnostic. Extended Peak remains the confirmed beyond-reference subset.

Close after approved export parity, NULL handling, independent n, controls/accessibility
and owner desktop/mobile visual acceptance. Preserve legacy Relative Stiffness.

## Stage 2 — Extended analysis (implemented for preview; visual acceptance pending)

One reusable metric-selector bar chart; paired reference/peak comparisons; endpoint force,
retention and reduction; survival/fracture outcomes. Fixed-endpoint comparisons must use
compatible method, fixture, span and displacement-limit configuration keys. Never derive
paired percentages from unrelated material means. Always show evaluated denominators,
indeterminate counts and metric-specific exclusions. SD is not instrument uncertainty
or a confidence interval; do not invent error bars for rates or n<2.

## Stage 3 — Flexural Behavior Explorer (filament averages accepted 2026-12-28)

Updated 2026-12-28. One searchable Filaments dropdown follows the main filters.
Show one set of averages per filament for up to five compatible products in
Force–Deflection and nominal Stress–Strain. Calculate each stage from valid
coordinate pairs in the app and show its own sample count. Separate averages
from recorded observations, including partial fracture evidence. Only connect
stages with shared specimen evidence. Preserve gaps and avoid extrapolation.
The owner accepted the comparison and the reviewed build was promoted to
the normal Release directory. See [browser checks and delivery evidence](FLEXURAL_WEBSITE_ACCEPTANCE.md).

## Stage 4 — Existing website integration (implemented for preview; visual acceptance pending)

Engineering Comparison scatter plots, optional radar properties, Performance vs Price
metrics and individual material details. Keep normalization choices explicit and approved;
new metrics do not silently alter Overall. Use existing product filters/identification,
pricing eligibility and comparison infrastructure, with no division by missing/zero price.

## Stage 5 — Documentation and validation (implemented for preview; visual acceptance pending)

Methodology Portal/whitepaper, export validation, responsive layout, accessible tooltips,
200+ product performance and Verification Center. Explain the provisional20mm fixture
limit, versioned endpoint tolerance, early stops, independent peak confirmation, nominal
large-deflection limitations and sparse manual observations. Keep development examples
out of public rankings. Publication remains a separately governed workflow.

## Current implementation boundary

The preview increment implements the five website stages using the existing generated-SVG
site. Public export remains approved-only. Explicit local-review payloads can display
non-development drafts from a validated backup without mutating stored approvals; their
provenance is visible and Production generation rejects them. No content is deployed.
The accepted desktop table is unchanged. Owner visual acceptance of this website preview
is distinct from software verification and from separately authorized live publication.
