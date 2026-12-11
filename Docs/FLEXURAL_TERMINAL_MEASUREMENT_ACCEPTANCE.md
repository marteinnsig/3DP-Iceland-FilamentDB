# Independent Flexural terminal measurement — preview71.0.17/schema52

Roadmap2j supersedes earlier eight-input/status instructions where terminal readings
are involved. Software gates PASS; owner runtime acceptance remains pending. Canonical
accepted Release is71.0.9; no owner database, normal Release or live publication changes.

Use the supplied preview launcher and select the FLEXURAL-END-PREVIEW / VERIFICATION /
DISPOSABLE window. The ordinary owner app may remain open. Use the designated disposable
fixture material and a new1.1 series. App inputs record observations; they control no
hardware movement and establish no hardware safety limit.

| Where | Action | Expected result | Do not click |
|---|---|---|---|
| Preview > Flexural Measurements > Measurement Entry | Select fixture; click New Test Series, leaving optional extended limit blank | New1.1 series; ten inputs/sample, eighteen summary metrics, five far-right statuses; terminal inputs blank | Production, FTPS, Update, Restore, Delete |
| Toolbar > Sample 1 | Click first force once; enter10, Tab; enter32, Tab; enter113 in reference force and commit | Modulus appears from first pair; third force gives Tested; immediate typing/focus retained | Peak unless genuine evidence exists |
| Sample 1 > End D mm / End F N | Enter20 in End D and commit; inspect status; enter120 in End F and commit | Actual terminal20 mm retained; valid pair gives Completed; terminal deflection/stress/strain appear | Do not assume20 mm is a safe machine limit |
| Sample 1 terminal fields | Clear End F and commit, then re-enter120 | Completed reverts to Tested while missing force is blank; re-entry restores Completed | Do not fabricate missing terminal readings |
| Sample 1 > Max F N | Enter138 and commit; leave Peak unchecked and Max D blank | Maximum measured stress available; E/CV do not require Peak; Max D stays missing | Do not substitute End D as Max D |
| Sample 1 > Break D/F | Enter22 in Break D, then125 in Break F, committing each | Status becomes Fractured; terminal readings retained independently; no peak automatically confirmed | Do not enter residual post-fracture force in real tests |
| Sample 1 > Max F N | Change to20 and commit; hover maximum-stress summary | Maximum measured stress uses highest valid recorded125 N; raw Max F remains20 with inconsistency warning; maximum deflection/strain and peak/strength classification stay unavailable | Do not treat a measured maximum as genuine peak evidence |
| Sample 1 > Max F N | Restore138 and commit | Valid maximum result returns; other independent results remain | Guarded application actions |
| Grid | Tab/Shift+Tab/arrows through ten inputs; open summary/results | Read-only Status/results skipped; terminal and fracture inputs editable; units/counts remain clear | Production and live controls |
| Flexural Results > Individual specimens / Complete statistics | Inspect terminal deflection/stress/strain and maximum warnings | Central calculations agree; nominal large-displacement limitations visible; original-scope Strength and extended peak remain distinct | Export in verification-only profile |
| Preview | Close normally, then reopen the exact same saved manifest/profile | Terminal readings/statuses retained; historical1.0 EndD/F untouched | Do not launch a new profile for restart testing |
| Preview Help window | Search Flexural and read the measurement topic | Terminal End D/F versus Settings reference End D distinction, status priority and maximum checks match UI | Help search does not authorize guarded actions |

End D/F entry stores StopD/StopF independently of legacy1.0 EndD/EndF. Settings Manager
> General Settings > Flexural > End D remains a reference default for new series;
it never auto-fills the actual terminal endpoint.20 mm is an example observation only.
Strength needs genuine qualified original-scope evidence; extended peak is separate.
Peak remains manual and never gates modulus/CV/maximum measured stress.

## Evidence and closure

Lead records exact Debug/Release, schema52 migration/recovery, pure terminal/order/
capacity/legacy tests, guarded CRUD/restart/exact recovery and Full Verification paths
after completion. Owner input, status priority, maximum-warning and Help readability
acceptance remain pending. No normal Release promotion or publication is inferred.


### 71.0.17 terminal measurement software evidence (2026-12-07)

Debug and Release: PASS, zero warnings/errors. Targeted centralized calculations, capacity/chronology/zero/legacy cases, normalized-column authority and additive schema52 migration: PASS. A separate governed XLSX recovery with an accepted20mm/10N endpoint preserved the exact raw fields, Completed status and per-reading provenance. Initial guarded CRUD on the implemented workflow: PASS, including actual shared numeric editor20/10, independent terminal metrics, first-break status, clear/revert, restart and exact business-state recovery. Help-order wording was then aligned with the UI and both configurations rebuilt; a final exact-candidate CRUD/full verification run is retained alongside the initial run. No equations were added to UI or export.

Latest owner test readings were backed up read-only with exact normalized parity and unchanged source SHA13F3DBA6EFBD59695EE2D105C90C71AE5CDE10BA8A83F829E733F10E526B519A. Copied-data probe: modulus983.04MPa, SD40.96MPa, CV4.1666667%, maximum measured stress14.2MPa from the higher fracture observations. Inconsistent declared maxima remain raw and flagged; no maximum position or genuine peak is fabricated. End readings remain null on these fractured specimens.

Acceptance runner assessment: extend existing guarded CRUD/shared-editor/restart ownership; no new scenario, broader authorization or owner-database selection. Canonical seed remains unchanged and intentionally covers migration; terminal fixtures are created only in disposable profiles. Evidence:.private/flexural-end/evidence; candidate:.private/flexural-end/candidate. Normal Release71.0.9, owner database and publication are unchanged. Owner single-click/Tab/Shift+Tab/arrows, terminal/status/max-warning and Help acceptance remain pending. No commit or push.

Final exact candidate:499/499 Full Data Verification PASS; guarded CRUD/restart/editor/terminal-status PASS; exact business-state recovery D30722D46EF6EBED3E2884DE9FA0D904E78B8DD69CD3B62EA17783F3E3BB7CDB. Help and release-documentation audits PASS. Owner runtime acceptance pending.
