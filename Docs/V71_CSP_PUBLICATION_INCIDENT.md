# v71 publication incident and correction — 2026-12-05

The owner reported that no website data was visible after publication, including Izod
and Charpy. The first publication had exact FTPS and HTTPS byte parity, but that did
not prove browser execution. The live IIS response Content-Security-Policy still
allowed the previous main inline DATA/JavaScript hash. The new main script and
Torsion style were rejected, stopping all main chart rendering. Data was not deleted.

## Recovery and root-cause proof

The previous origin HTML/PDF were restored from the retained exact preimages. Real
HTTPS browsers verified the old page on both canonical root and fresh index route:
486 Tensile, 485 Legacy Impact, 192 Izod, 191 Charpy and 240 Stiffness bars. The combined
canonical rollback-byte check did not pass, so it is not recorded as complete public
PDF recovery. Actual page/data restoration was independently verified before retry.

The failed page and first byte-check result remain retained. A negative HTTP test
served the new HTML with the old response CSP and reproduced the incident: the main
script was blocked and main charts were empty. This catches what file-only previews
and byte-parity checks missed.

## Repaired publication

The owning IIS web.config was changed only to add one exact SHA-256 script hash and
one exact style hash for the accepted page. All other configuration and policy
directives were preserved, including the unrelated restricted-location policy.
No unsafe-inline permission, wildcard source, credential or authentication change
was introduced. Existing hashes were retained for supported pages and rollback.

The new policy was tested as a real localhost HTTP response header on desktop and
mobile before publication. Verified predecessor backups were taken for configuration,
PDF and HTML. Exact immutable bytes were staged; the policy was activated and checked
against both old and new HTML before the new page was activated. Source/remote drift
checks and conditional rollback protect concurrent changes.

After publication, canonical HTTPS HTML/PDF and delivered CSP were verified. Real
live desktop/mobile browsers each passed 28 checks, with zero CSP violations,
JavaScript exceptions or console errors. All previous bar counts remain unchanged;
Torsion has two orientation bars for one actual measured material. Nine-axis radar,
approved raw details, methodology navigation and mobile tooltip visibility also pass.
The 267-ID roster and all previous six DATA arrays were preserved field-for-field,
apart from the four new torsion summary keys. No synthetic measurements were published.

## Native prevention — v71.0.3

Both native FTPS publication entry points now read an existing IIS security
configuration and reject an incompatible generated root page before any remote
directory, backup, staging or activation mutation. The guard does not edit or relax
the server policy. It checks effective root/index scopes and exact normalized inline
script/style hashes, including default-src fallback; unsupported ambiguity fails closed.
The Help explains this explicit failure boundary and maintainer action.

Debug and Release pass. Full Data Verification is **489/489 PASS** in disposable profile
`20261205222616-06c31dde`; exact baseline/final business state is recovered. v71.0.3's
54 shipping files were backed up and promoted with exact size/SHA-256 parity. Existing
owner input/keyboard/restart acceptance remains applicable; no data-entry surface changed.

## Retained evidence and ownership

- `.private/v71-torsion-publish/evidence/first-publication-byte-verification-only.json`
  records the insufficient initial byte checks; it is not browser acceptance.
- `browser-live/baseline-*` records verified restoration of existing charts.
- `browser-csp/old-desktop-result.json` is the negative reproducer; new desktop/mobile
  results prove the repaired policy permits all existing charts and Torsion.
- `publication.json` and `browser-live-final/` record repaired production delivery and
  actual browser execution. Private server paths/credentials are excluded from this document.
- `.private/v71-csp-incident-fix/evidence/` and `promotion-result.json` own native gates
  and normal Release byte parity. Canonical seed and owner database were not modified.

The bounded publication helper is retained for this accepted site's hash-only policy
preparation and exact rollback evidence. Its removal condition is runtime acceptance
of a governed native policy-preparation replacement that preserves the same protections.
Future publication must include response-policy compatibility and real HTTP browser
execution; file previews or successful transfers alone do not constitute acceptance.
