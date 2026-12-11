# Website Export

Version: v29.4 WEB-005 - Website Verification Suite

The Website Export tab remains the user workflow for producing website HTML.

The internal data flow is:

SQLite -> Calculation Engine -> Material Summary Engine -> Website Data Pipeline -> Chart/Radar/HTML/Verification services -> index-test.html or index.html

Website Export must not consume raw tensile, impact, or stiffness measurements directly for engineering values. It consumes verified Material Summary output.

Izod/Charpy chart bars use the same hover and click-to-pin interaction as Legacy Impact. Saved public-safe same-method evidence is attached by MaterialID to each DATA row; it includes dates, statistics and comparative-testing limitations previously shown in the static bottom list. The list is removed. Engineering chart values still come from verified summaries. The evidence renderer retains separate runs/conditions/batches and never exports private setup notes.

Filters apply before tooltip membership is resolved. Group views identify constituent material results separately, without claiming pooled specimen statistics. Tab then Enter/Space pins a bar's details; Escape closes them. Pinned long details can scroll. HTML/PDF report evidence remains supported independently.

## v71.0.34 — Flexible completion (2026-12-07)
In Flexible = Yes selects the Flexible completion rule: valid saved Shore A or D plus compression force results give Fully tested; either alone is Partially tested; neither is Not tested. Other materials retain the seven-test rule. Existing validity projections own eligibility; inactive sessions, invalid readings and unreached compression targets do not qualify. Materials and website/report completion share the rule. Reused generated portals refresh manufacturer completion counts. No editor or publication authorization change; existing Full Verification and disposable smoke own deterministic acceptance.

## Base materials reference — 2026-12-09 (accepted and published)

The generated native portal includes #base-materials. Its catalog is read from saved BaseMaterialCatalog rows on every generation, including reused portal templates. Public fields are category, nozzle/bed/speed/cooling min/recommended/max, cooling guidance, drying temperature/time and enclosure. Local printer/slicer profile references, owner notes and inventory are excluded. Source-linked background and shared storage advice are maintained separately; saved drying recommendations are never replaced by manufacturer examples.

Mean/min/max/count use available per-filament verified public results, with equal filament weight and exact base-material membership matching chart mode type. Zero is measured; null/nonfinite is unavailable. Orientations/methods have independent populations. Flexible groups retain their exported condition identity; Flexural modulus/strength group only matching known uniform comparison keys, otherwise retain individual results. This is a descriptive range across filaments, not specimen extrema, pooled SD, confidence interval or design limit. The reference is independent of main-page filters.

Existing guarded native generation/publication and exact CSP hash maintenance own delivery. No new file route, permission, owner-data mutation or UI Automation authorization is introduced. Tools/Test-BaseMaterialsWebsite.cjs covers aggregation and real DOM wiring; Full Verification owns catalog escaping, privacy, navigation and refresh contracts. Visual/readability acceptance remains manual.

Owner accepted the page and its Range correction; native FTPS and independent live HTTPS/CSP/browser verification passed. SVG geometry draws each interval on its own min–max scale and positions the gold mean within it, without inline styles. Equal values show one marker and No spread. See BASE_MATERIALS_WEBSITE_ACCEPTANCE.md for delivery evidence.
