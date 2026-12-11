# FilamentDB – Flexural Testing UI and Measurement Workflow Optimization

## 1. Objective

Optimize the existing Flexural Testing measurement entry interface to significantly reduce horizontal scrolling, unnecessary manual interaction and visual complexity.

The current implementation contains both raw measurement input fields and numerous calculated result columns for each of the five specimens, followed by extensive material-level statistical results.

While all these calculations are valuable, they should not interfere with the primary measurement entry workflow.

The application is intended to support more than 200 filament products, with five specimens per material, resulting in more than 1,000 individual specimen tests.

The primary objective of this update is therefore:

**Maximum measurement entry efficiency with minimum manual interaction, while preserving all engineering calculations, validation, statistics and historical data.**

This is a UI and workflow optimization milestone, not a redesign of the underlying Flexural Testing methodology.

---

## 2. Mandatory layout requirements

Maintain the existing design principle:

**One material product = one horizontal grid row.**

Requirements:

- Five consecutive horizontal specimen groups.
- Horizontal scrolling rather than vertical specimen rows.
- Frozen material identification columns.
- No expandable specimen subrows in the primary measurement entry interface.
- No mandatory specimen-specific modal dialogs.
- Preserve existing material filtering and sorting.
- Preserve horizontal and vertical scroll positions during editing and saving.
- Maintain efficient keyboard-only data entry.

Do not change the normalized SQLite database architecture to match the horizontal UI layout.

---

## 3. Remove manual Positions Confirmed checkbox

Remove the following columns from the measurement entry grid:

- S1 Positions confirmed
- S2 Positions confirmed
- S3 Positions confirmed
- S4 Positions confirmed
- S5 Positions confirmed

The operator should not be required to manually confirm the measurement positions for every specimen.

This introduces unnecessary interaction when testing more than 1,000 specimens.

### 3.1 Automatic position acceptance

When a valid force measurement is entered and committed, automatically accept its corresponding displacement value for calculation purposes.

Examples:

- Entering F1 accepts the current D1 value.
- Entering F2 accepts the current D2 value.
- Entering Ref F accepts the current Ref D value.
- Entering Max F does not imply that Max D is known.
- Entering Break F does not imply that Break D is known.

Only accept displacement values that are actually available and applicable.

Preserve the distinction between:

- Default nominal displacement.
- Manually overridden displacement.
- Missing displacement.
- Unperformed measurement.

If the operator enters a force while leaving the default displacement unchanged, treat this as operator acceptance of the nominal measurement position.

Do not represent nominal displacement as independently verified measured displacement.

### 3.2 Database compatibility

Retain the existing PositionsConfirmed database field if required for compatibility with historical data.

However:

- Remove it as a mandatory manual UI interaction.
- Do not require the operator to set it before saving.
- Update its internal handling where required.
- Do not automatically mark unperformed measurements as confirmed.
- Preserve existing historical confirmation information.
- Do not silently modify historical measurement provenance.

### 3.3 Validation

Retain all existing displacement validation and tolerance warnings.

Removing the checkbox must not bypass measurement validation.

---

## 4. Keep Peak Confirmed checkbox

Retain the following fields:

- S1 Peak confirmed
- S2 Peak confirmed
- S3 Peak confirmed
- S4 Peak confirmed
- S5 Peak confirmed

This checkbox has an important engineering purpose.

It distinguishes between:

1. A genuine maximum force observed during continued loading.
2. The highest recorded force when a test was terminated before reaching a genuine peak.

Do not automatically confirm a peak merely because Max F has been entered.

A force decrease caused by pausing the manual handwheel must not automatically be classified as a confirmed peak.

Add a clear tooltip:

"Select when the force has reached a genuine maximum and subsequently decreased during continued loading, or when fracture establishes the maximum. Do not select if the test was stopped while the force was still increasing."

---

## 5. Simplify the specimen input column groups

The default visible measurement fields for each specimen shall be limited to the following:

| Column | Unit | Default |
|---|---|---|
| D1 | mm | 0.50 |
| F1 | N | Empty |
| D2 | mm | 1.50 |
| F2 | N | Empty |
| Ref D | mm | Calculated reference displacement |
| Ref F | N | Empty |
| Max D | mm | Empty |
| Max F | N | Empty |
| Peak confirmed | Boolean | False |
| Break D | mm | Empty |
| Break F | N | Empty |
| Outcome | Enum | NotTested |

Repeat this structure for Sample 1 through Sample 5.

The default specimen group shall contain 12 input columns.

Do not include individual specimen calculation columns in the default measurement entry layout.

### 5.1 Recommended column widths

Use compact but readable column widths.

| Column type | Suggested width |
|---|---:|
| Displacement fields | 65–80 px |
| Force fields | 65–80 px |
| Peak checkbox | 55–70 px |
| Outcome selector | 120–150 px |

Adapt these widths to existing WPF styling and DPI scaling.

Do not truncate important numeric values.

Use concise column headers with descriptive tooltips.

---

## 6. Hide individual specimen calculation columns by default

The current implementation includes calculated columns such as:

- S1 Ref strain %
- S1 Max stress MPa
- S1 Max strain %
- S1 Extended peak MPa

These columns are repeated for all five specimens.

Hide all individual specimen calculation columns from the default measurement entry view.

This includes any additional specimen-level calculated metrics already implemented.

### Important

Do not remove these calculations from:

- Calculation services.
- Database persistence where applicable.
- Statistical analysis.
- Reports.
- Results pages.
- Website exports.
- Verification Center.
- Experimental analysis.

Only change their default visibility in the measurement entry grid.

---

## 7. Add column visibility controls

Add a compact toolbar above the Flexural Testing measurement entry grid.

Provide the following options:

| Option | Default |
|---|---|
| Show sample calculations | Off |
| Show advanced statistics | Off |
| Show summary results | On |

These controls must operate independently.

### 7.1 Show sample calculations

When enabled, display all available calculated specimen-level columns after their corresponding specimen input group.

When disabled, hide them.

The default must be disabled.

### 7.2 Show advanced statistics

When enabled, display the complete material-level statistical and engineering result columns.

When disabled, display only the compact primary summary.

The default must be disabled.

### 7.3 Show summary results

When enabled, display the primary material-level summary columns.

When disabled, hide the summary columns to provide maximum space for measurement entry.

The default must be enabled.

### 7.4 Persistence

Persist the user's visibility preferences using the existing application settings mechanism.

The preferences should survive application restarts.

Provide a Reset View command that restores the recommended default visibility and column arrangement.

---

## 8. Compact material summary

At the end of the five specimen input groups, display a compact material-level summary.

The default summary shall contain:

| Column | Unit |
|---|---|
| Estimated Flexural Modulus | MPa |
| Flexural Stress @ 3.5% | MPa |
| Extended Flexural Peak Stress | MPa |
| Modulus CV | % |
| Valid Modulus Samples | Count |
| Fractures | Count |
| Quality | Status |

All summary columns must be read-only.

The primary engineering values are:

1. Estimated Flexural Modulus.
2. Flexural Stress at approximately 3.5% strain.
3. Confirmed Extended Flexural Peak Stress.

The remaining summary fields provide basic measurement quality and completion information.

Display valid specimen counts in tooltips or existing result formatting where appropriate.

Do not display unavailable results as zero.

---

## 9. Advanced material-level statistics

The following existing columns shall remain available when Show advanced statistics is enabled:

- Estimated modulus MPa.
- Reference stress MPa.
- Approx. 3.5% stress MPa.
- Maximum stress MPa.
- Extended peak MPa.
- Max deflection mm.
- Max strain %.
- Original-scope strength MPa.
- Break stress MPa.
- Break strain %.
- Modulus n.
- Modulus SD MPa.
- Modulus CV %.
- Fractures.
- Fracture rate %.
- Confirmed peak rate %.
- Reference completion %.
- Quality.

Also preserve any other existing calculated result columns.

Avoid displaying duplicate columns when both Show summary results and Show advanced statistics are enabled.

Advanced statistics should remain hidden during normal measurement entry.

---

## 10. Separate Measurement Entry and Results workflows

Maintain or implement two clearly separated views.

### 10.1 Measurement Entry

Purpose:

Fast entry of raw specimen measurements.

Features:

- One material per row.
- Five horizontal specimen groups.
- Editable raw measurements.
- Compact summary.
- Minimal visual complexity.
- Optional calculated columns.
- Keyboard navigation.
- Measurement validation.
- Completion status.

### 10.2 Flexural Results

Purpose:

Engineering analysis and inspection of completed measurements.

Features:

- Complete calculated material results.
- Statistical analysis.
- Individual specimen results.
- Standard deviation.
- Coefficient of variation.
- Valid measurement counts.
- Fracture statistics.
- Confirmed peak statistics.
- Method version.
- Equipment information.
- Quality warnings.
- Sorting and filtering.
- Comparison charts.
- Reporting and export functionality.

Individual specimens may be displayed vertically in the Results detail view.

The one-material-per-row requirement remains mandatory for the main Measurement Entry grid.

Reuse the existing Results page if already implemented.

Do not create duplicate functionality.

---

## 11. Improve specimen group navigation

Add compact navigation controls above the measurement entry grid:

- Sample 1
- Sample 2
- Sample 3
- Sample 4
- Sample 5
- Summary
- Next incomplete specimen

Selecting a sample button shall horizontally scroll to the corresponding specimen column group.

Selecting Summary shall scroll to the material-level summary columns.

Selecting Next incomplete specimen shall navigate to the next applicable incomplete specimen for the selected material.

Preserve the selected material row during horizontal navigation.

The operator must not lose their current material selection when switching between specimen groups.

---

## 12. Optimize keyboard navigation

The measurement workflow must support efficient keyboard-only operation.

Requirements:

- Tab moves to the next applicable editable measurement field.
- Shift+Tab moves to the previous applicable editable field.
- Enter commits the current value using existing application conventions.
- Skip hidden calculation columns.
- Skip read-only result columns.
- Skip disabled fracture fields.
- Skip irrelevant fields based on specimen outcome.
- Preserve existing copy/paste support.
- Support multi-cell paste where already available.
- Support decimal comma and decimal point according to existing application conventions.

Where practical, provide a configurable keyboard entry mode that skips unchanged nominal displacement fields.

This allows the operator to primarily enter force measurements while retaining the ability to override actual displacement values.

Do not prevent manual editing of displacement fields.

---

## 13. Fracture field behavior

Break D and Break F must remain available for every specimen.

However, they should be disabled or visually inactive unless the specimen outcome indicates fracture.

When the outcome is changed to Fractured:

- Enable Break D.
- Enable Break F.
- Allow immediate keyboard navigation into these fields.
- Preserve all previously entered modulus, reference and maximum force measurements.

If the specimen fractures before the reference displacement:

- Reference measurements may remain unavailable.
- Do not require a reference force.
- Do not require a valid reference stress result.

If the specimen fractures before the second modulus measurement:

- Preserve all valid fracture measurements.
- Leave Estimated Flexural Modulus unavailable.

Do not require the operator to enter fabricated values to complete a specimen.

---

## 14. Simplify displayed numerical precision

The current default reference displacement is displayed with excessive decimal precision, for example:

5.97333 mm.

The force test stand does not require this level of displayed precision.

Use the following recommended display formatting:

| Measurement | Display precision |
|---|---|
| Displacement | 2 decimal places |
| Force | Up to 2 decimal places |
| Estimated Flexural Modulus | 1 decimal place |
| Flexural Stress | 2 decimal places |
| Flexural Strain | 2 decimal places |
| CV | 2 decimal places |
| Standard deviation | 1 decimal place |
| Completion rates | 1 decimal place |

Display the nominal reference displacement as 5.97 mm for the standard specimen geometry.

Retain full internal calculation precision.

When the operator records an actual displacement of 6.00 mm, use 6.00 mm in the engineering calculations.

Do not silently replace an actual recorded displacement with the theoretical target.

Do not round intermediate calculations unnecessarily.

---

## 15. Preserve engineering calculation behavior

This UI optimization must not change the existing engineering equations.

Preserve all existing calculations for:

- Estimated Flexural Modulus.
- Reference Flexural Stress.
- Reference Flexural Strain.
- Flexural Stress at approximately 3.5% strain.
- Maximum Measured Flexural Stress.
- Extended Flexural Peak Stress.
- Deflection at Maximum Force.
- Strain at Maximum Force.
- Original-scope Flexural Strength.
- Flexural Stress at Break.
- Flexural Strain at Break.
- Fracture Rate.
- Confirmed Peak Rate.
- Reference Completion Rate.
- Standard Deviation.
- Coefficient of Variation.
- Valid specimen counts.

Continue using the centralized calculation service.

Do not duplicate calculation logic in the UI.

Do not modify existing method identifiers or methodology versions solely because of these presentation changes.

---

## 16. Preserve data integrity

The following rules remain mandatory:

- SQLite remains the authoritative source of truth.
- MaterialID remains the canonical material relationship.
- Preserve historical specimen measurements.
- Preserve existing method versions.
- Preserve equipment metadata.
- Preserve raw force and displacement values.
- Preserve exclusion flags.
- Preserve quality warnings.
- Preserve publication approval status.
- Preserve all existing calculated metrics.
- Missing measurements remain NULL.
- Not applicable measurements remain NULL.
- Not measurable results remain NULL.
- Do not substitute zero for missing measurements.
- Do not automatically approve a series for publication.

Column visibility must not affect calculations, validation, persistence, reporting or website export.

---

## 17. Performance requirements

The measurement entry grid must remain responsive with more than 200 material records.

Use existing WPF DataGrid virtualization where appropriate.

Ensure:

- Row virtualization.
- Column virtualization where compatible with frozen columns.
- Efficient data binding.
- No full-grid refresh after individual cell edits.
- No recalculation of unrelated material records.
- No loss of scroll position during saving.
- No loss of selected material.
- No unnecessary loading of hidden UI elements.

Changing column visibility should not trigger a database reload.

Recalculate only the affected specimen and material summary when measurements change.

---

## 18. Verification and acceptance criteria

Extend the Verification Center and applicable automated tests.

Verify:

1. Exactly one main measurement entry row per material.
2. Five horizontal specimen groups remain available.
3. Positions confirmed checkboxes are removed from manual entry.
4. Peak confirmed checkboxes remain available.
5. Nominal and actual displacement values remain distinguishable.
6. Unperformed measurements are not automatically confirmed.
7. All existing engineering calculations remain unchanged.
8. Individual specimen calculations are hidden by default.
9. Show sample calculations works correctly.
10. Show advanced statistics works correctly.
11. Show summary results works correctly.
12. Visibility preferences persist after restart.
13. Reset View restores the default layout.
14. No duplicate summary columns are displayed.
15. Sample navigation buttons work correctly.
16. Keyboard navigation skips hidden and read-only columns.
17. Fracture fields activate correctly.
18. Reference displacement displays as 5.97 mm while preserving internal precision.
19. Actual recorded displacement values are used in calculations.
20. Historical measurements remain unchanged.
21. Reports remain unchanged.
22. Website export remains unchanged.
23. Methodology Portal and whitepaper remain consistent with the existing method.
24. Publication approval behavior remains unchanged.
25. Grid performance remains acceptable with more than 200 materials.
26. Verification Center reports PASS.

---

## 19. Delivery requirements

Implement this as a dedicated UI and workflow optimization build following the existing FilamentDB versioning and delivery conventions.

Include:

- Build Summary.
- What to Test Now.
- Updated CHANGELOG.
- Updated MASTER_ROADMAP.
- Updated BUILD_HISTORY.
- Verification Center report.
- Known limitations.

Preserve the established ZIP delivery structure.

Do not introduce unrelated functionality in this build.

---

## 20. Final design principle

The measurement entry page should behave like an efficient laboratory data-entry worksheet.

The operator should primarily see and enter raw measurement values.

Engineering calculations and advanced statistics must remain available, but should not obstruct the measurement workflow.

**One material per row. Five horizontal specimen groups. Minimum manual interaction. All engineering calculations preserved.**