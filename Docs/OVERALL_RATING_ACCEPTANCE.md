# Overall rating and historical impact review · 2026-12-28

The owner accepted the preview on 2026-12-28 and requested an update to
the local Windows Release and the website. The Windows distribution packages
and update feed are outside this delivery.

## Rating

| Input | Weight | Rule |
|---|---:|---|
| Tensile | 14% | Mean Flat/Upright strength relative to 80 MPa |
| Stiffness | 14% | Modulus relative to 3,000 MPa |
| Layer adhesion | 14% | Upright strength divided by Flat strength |
| Consistency | 14% | Existing repeatability calibration from tensile Flat/Upright, Izod and Charpy, including sample counts |
| Flexural modulus | 14% | Mean estimated modulus of the latest saved non-development series relative to 5,000 MPa |
| Torsion | 14% | Average of available Flat/Upright mean peak torques relative to 2 N·m |
| Izod | 7% | Mean relative to 80 kJ/m² |
| Charpy | 7% | Mean relative to 80 kJ/m² |
| Shrinkage | 2% | Linear from 100 at no shortening to 0 at 2 mm shortening on an 80 mm model |

All scores are bounded to 0–100. The owner selected the weighted mean of
available scores on 2026-12-28. Add the products of weights and scores,
then divide by the sum of the weights used. Izod and Charpy count independently.
Measured zero keeps its weight. A missing component adds no weight. If no
component has a score, Overall remains unavailable. Legacy Impact and thermal
measurements have no weight. The independent Fully tested label retains its
module and material rules.

The website uses measurements included in its export. A withheld Flexural
series cannot supply a public score. The local preview includes the measured
series for review and leaves approval flags unchanged. Group ratings and
measured weights are means across the same rated filaments.

## Snapshot comparison

The same local snapshot supplied 277 active materials in both calculations.
The strict five-family rule in v70.0.1 rated 222. Requiring all the new
inputs as well would have reduced that count to 174. Of the 48 affected
materials, 43 lacked all three additions and five lacked only Shrinkage.
The selected available-weight rule rates 261 materials, including every
previously rated material and 39 others. The other 16 have no scorable terms.

| Measured weight | Material count |
|---:|---:|
| 100% | 174 |
| 98% | 5 |
| 86% | 7 |
| 70% | 43 |
| 58% | 1 |
| 56% | 26 |
| 42% | 2 |
| 30% | 1 |
| 14% | 2 |
| 0% | 16 |

Lower coverage makes comparisons sensitive to which tests are available.
For example, the two 14% profiles have just one contributing score.
The percentage describes coverage of the planned inputs. It gives no estimate
of statistical confidence.

## Verification scope

Full Data Verification exercises the revised score policy, missing and zero
scores, duplicate material names, raw Analytics versus report parity, report
wording and website transformations. The existing tester calls Verification.
The two read-only grid columns introduce no new input target, AutomationId,
scenario or permission. Browser layout and Help readability remain owner checks.

Debug and Release built with zero warnings and zero errors. Direct runtime
comparison on a disposable profile matched all 277 numeric ratings or
absences and all 277 measured weights across Analytics, rankings, the
verified summary and the local website export. A separate recalculation
from the exported measurements agreed within 0.00000001 point.
Six newly rendered material reports passed their verification at measured
weights of 0%, 14%, 70%, 86%, 98% and 100%. Browser checks covered the
261 displayed weight labels, filtering, grouping, reset, the two ten-axis
radars, phone width and historical chart position.

Full Data Verification passed 518/518 in a disposable application session.
The tester seed and source backup retained their hashes. Reusing the prior
website template and regenerating it a second time passed the chart tests.
The Help inventory now covers 434 grid columns, including both read-only
Measured weight columns. The dependency audit reported no vulnerable
packages in the four projects. The 54-file preview used assembly
SHA-256 `C79FF78B77FDFEA0DDB8AC9B6562F8A6FB2D244CF901A9796ADDC482E2DA56FE`.

## Public report comparison groups

An audit of the first Production export found six discrepancies in three
reports. MAT0272, MAT0273 and MAT0280 each showed MAT0274 as both a peer
and an alternative. MAT0274 was outside the public-report selection. The
comparison omitted its Izod and Charpy values, yielding 67/100 at 86%
measured weight. Its full profile on the website scored 56.60 at 100%.

Public material reports now use one set of eligible materials per batch
for scores, ranks, group averages, peers and alternatives. The source
fingerprint includes these projections. Website DATA still includes every
active material. Membership can affect rank, while the same measured
profile produces the same score. Publication choices remain unchanged.

REPORT-110 checks the public ranking IDs against the current opt-ins and
compares Overall and measured weight with the verified summaries. The
existing Verification scenario exercises this contract without extra
automation permissions. On the disposable snapshot, both excluded IDs
were rejected and all 2,801 references across 275 material models passed.
The nine rendered samples included the three affected reports. The corrected
assembly passed all 518 Verification checks and matched all 277 website
ratings or absences and measured weights.

## Release and publication

The owner approved the preview and requested delivery on 2026-12-28.
The first transfer completed while the comparison correction was under
test. The corrected transfer activated 3,506 changed files at 08:51:58 UTC.
Chrome then identified a redundant inline font setting on the weight
labels. The generated-page test reproduced the issue on the prior output.
Removing the setting left the security policy intact. The final transfer
activated six files at 09:01:06 UTC, skipping 5,255 unchanged files.
The guarded publisher backed up the changed targets before activation
and activated the root page last.

The final local Release matched all 54 tested files. Its application DLL
SHA-256 is `9FAAA523ED4DE9B4E89679EE9651792B8179887F3B3E47F94AB9498E137D0DCB`.
Debug and Release, the dependency audit, Help coverage, six website test
suites, template migration and reuse and all 518 Verification checks passed.
The Release retains the existing version identity. No new distribution
package or update feed was published.

All 5,261 planned files matched their hashes. The final root HTML SHA-256
before delivery was `78dead7af3ef417f2c971ebe2cfd56f9a598b3c998f3c38c676d878549083b08`.
All 4,769 material references in 875 public reports were within the 275
eligible materials. All 4,494 score references matched the website at the
displayed precision and had exactly the same measured weight. The live
snapshot includes an updated Shrinkage result for MAT0269, moving its
Overall from 54.07 to 54.27. The counts in the table above remain valid.

An independent HTTPS check matched the data, normalized HTML and all six
script and thirteen stylesheet hashes. Fourteen downloads matched exactly,
including HTML, metadata and PDF for the three corrected reports and one
partial profile. Chrome verified every weight and tooltip, both radars,
filtering, grouping, reset, phone width and historical chart position.
No scripts or styles in the two affected charts were blocked. Chrome
also logged 23 inline-style events outside these charts.

## Read-only owner review

Use the local files under `.private/overall-weight-20261228/` in the project.
The desktop review uses a disposable tester database. Its materials may
differ from the preview snapshot.

| Where | Action | Expected result |
|---|---|---|
| File Explorer | Open `preview/index-test.html` in a browser and select **Filament Database**. | The local database page opens. |
| Filament Database | Scroll to **Overall combined strength rating** and hover over the first bar. | Check the **Measured weight** column and the nine weighted inputs. Missing methods show N/A. Each modern impact method carries 7%. |
| Filament Database | Scroll to **Selected filament performance profile**, then to the last chart. | Both radars have ten axes. Legacy Impact appears separately as **Legacy Impact — historical comparison** after the color comparison. |
| File Explorer | Open `report-MAT0277.html` and `report-MAT0106.html` separately in the browser. | The first report shows 70/100 at 100% weight. The second shows 58/100 at 98% weight. |
| File Explorer | Run `Review-Help.cmd` and confirm **VERIFICATION / DISPOSABLE** in the application title. | A separate test application opens. Close it if that title is missing. |
| Disposable application | Choose **Navigate → Analysis & Research → Rankings Dashboard** and set **Ranking metric** to **Overall**. | Compare **Overall** and **Measured weight**. Materials with at least one scored term are eligible in this scope. |
| Disposable application | Choose **Help → Documentation**. In the Help window search for **Material Detail — Charts reference**, then **Website Preview reference**. Select each result. | Check readability of the weights and historical-chart instructions. |

Close the test window when finished. Do not use Restore, Recalculate,
Update, Production, FTPS or Delete. No report generation or publication
is needed for these checks.
