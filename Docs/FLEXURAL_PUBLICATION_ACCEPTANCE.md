# Flexural measurement-to-website release continuity

Owner request, 2026-12-07: finish the accepted website implementation in the normal
Release app so measurements can be entered and published through the existing
Website Export workflow. The accepted measurement table and website presentation
remain unchanged. Release delivery and exact final evidence are recorded by the
implementation owner; no live publication is performed as part of implementation.

## Supported workflow

The normal Website Export pipeline captures the latest saved non-development
Flexural measurements for every active material in its canonical export scope.
It does not require a separate series selector, approval editor or measurement-tab
button. An empty latest record does not resurrect an older approved result.

Generate Preview renders this frozen snapshot with numeric specimen points and a
visible local-preview banner. Generate Production and public Test generation use
the existing default-No confirmation to approve summaries and numeric points for
one exact generated output. Approval is scoped to that snapshot, not written to
measurement rows or inferred from the Materials public-detail checkbox. Private
notes/operators are never part of this numeric approval. Other public-report and
detail settings remain separate.

After dependent report preparation, generation rechecks the source fingerprint
and active material scope. Changed measurements or material membership require
fresh generation/review rather than substitution of unreviewed data. Public
plans/transfers reject local draft artifacts. FTPS still uses its separate
confirmation and exact generated-file verification; later input edits do not
silently enter an already generated transfer.

## Automated acceptance ownership

- The snapshot service owns latest-record choice, immutable capture, development
  exclusion, numeric eligibility, approval scope, private-field allowlists and
  fingerprint drift rejection.
- `VerifyFlexuralWebsiteSnapshotPipeline()` is a read-only Full Verification
  bridge through the actual native HTML pipeline. It creates one synthetic
  in-memory record associated with an existing canonical identity, renders draft
  Preview, rejects unapproved public output, approves a frozen output and renders
  public HTML with the same numeric points. It verifies the source object,
  persisted Flexural rows and generic public-report flags are unchanged.
- The synthetic output is never written, published or inserted into SQLite.
  No Production generation button, dialog approval or FTPS action is automated by
  this check. Existing owned-process, disposable-profile and unexpected-dialog
  boundaries remain intact.
- No editable WPF surface, input handler or AutomationId changes. The four
  existing Website Export buttons retain their identity and Help destinations;
  their tooltips and Help explain the updated data/approval scope.
- Existing website JavaScript/DOM and numerical tests retain independent sample
  counts/SD/CV, hidden internal identity keys, specimen guide lines, missing-value
  handling, fixed radar normalization and compatible endpoint comparisons.

## Owner use after normal Release delivery

These are actual application steps, not searches inside the Help window.

| Where | Action | Expected result | Do not click |
|---|---|---|---|
| Normal app > Flexural Measurements | Enter a measurement in the material's specimen columns; leave the cell with Tab | Value saves; same-row calculations update as accepted; no manual Outcome/series step | No reset, restore or delete action is needed |
| Normal app > Website Export | Click **Generate Preview** | The latest saved Flexural data and numeric sample points appear in local `index-test.html`, without a visible preview warning; hidden preview metadata remains; no upload or saved-approval change | Do not click Publish Website Test or Publish Website Production for a local-only check |
| The generated `index-test.html` in a normal browser > Filament Database | Find **Flexural Performance**, then inspect the measured product and Explorer | Correct saved results, per-metric sample counts, guide lines and always-enabled modulus radar; no internal ID labels or fixture selectors | Do not upload the draft file manually |
| Normal app > Website Export, when intentionally preparing public output | Click **Generate Production**, review the target plus current Flexural summary/point approval, then confirm only if correct | Exact reviewed snapshot generates local `index.html` and guarded publish evidence; no network transfer | This local-generation check does not authorize FTPS, Restore or Delete |
| Normal app > Website Export, when intentionally publishing | Click **Publish Website Production** and review both generation and FTPS confirmations | Current reviewed data is generated first; the separate FTPS confirmation publishes only the verified generated files | Cancel if target, scope, readings or publication intent is wrong; do not click Restore |
| Normal app > Website Export, when intentionally publishing only to the test site | Click **Publish Website Test**, review the public snapshot and separate FTPS confirmation | A reviewed public Test package goes only to the isolated test route; the local unapproved draft is not reused | This is a real upload; do not click it for a local preview-only check |

Successful local generation is not proof of live publication. Only a completed,
explicitly authorized FTPS operation and independent live inspection establish
that the real website has changed. The implementation itself does not publish.

## Help and release evidence

Updated destinations: `website.preview`, `website.production-generate`,
`website.ftps-test`, `website.ftps-production`. Registry/ledger ownership is v71.0.31.
Help coverage and release-documentation gates apply. The normal app remains on its
previous accepted release until final candidate builds, verification and exact
file-parity promotion complete. This document does not pre-claim that promotion.

## Final delivery evidence
NormalRelease71.0.31 promoted54filesexactcandidateparity. Debug/Release0warnings/errors; full508/508, finalSmoke20261207082800-021379fb PASS/errornull/exactbusinessstate recovery. NativeinmemoryPreview/publicbridgeandpublicartifactguardsPASS. Storedapprovals/globaldetailsettingsneverchanged. Predecessor27backup .private/flexural-publication/prior-release-20261207083151; governed evidence promotion.json and accepted-smoke. LiveFTPS not invoked; ownerwillreviewgenerationanduploadconfirmations. No broadcommit/push mixed unrelatedexistingwork.

32 ownerpresentationdecision: removevisiblePreviewbannerandpublication-statusdecorationfromcharts/profile/details. Thedata localPreview markers and snapshotapproval state are retained; publicartifactpolicystillrejects localdata evenwithoutbanner. Legacybannerrejection retained forolderartifacts. Existingnativepipelinecheck now assertsclean Previewpresentation + draftmetadata andstillrejectsunapprovedpublicrender. No publicationauthorization or savedflagschange.

32 removalimplementedandtested508/508. Automaticapprovalreview rejectednormalReleaseoverwritependingownervisual/runtimeacceptanceofcleanPreviewpresentation. NormalRelease31unchanged; preview32readyat .private/flexural-website/preview/index-test.html. No production/Testpublication or ownerDBmutation. Sourcecandidate+evidence retained forapproval; no workaround.

32 acceptedanddelivered2026-12-07: ownervisualapprovalreceived; priorauto-reviewblockresolved.54exacttestedfilespromotedtonormalRelease32, predecessor31backedup.508/508+Smoke/exactrecoveryPASS; UIwarningsremoved, hiddenpreview/publicguardsunchanged. No ownerDB/live/Testupload. RestartappandGeneratePreviewagain. Evidence .private/flexural-preview-clean/evidence/promotion.json.
