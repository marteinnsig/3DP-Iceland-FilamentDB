# FilamentDB – Extended Flexural Testing Enhancement

Extend the existing Manual Three-Point Flexural Testing implementation to support continued loading beyond the current reference displacement of 5.97333 mm, allowing the operator to identify the maximum force and, where applicable, specimen fracture.

This is an enhancement to the existing implementation, not a replacement of the Flexural Testing framework.

## 1. Objective

The current implementation uses approximately 5.97 mm displacement as the final measurement position, corresponding to approximately 3.5% flexural strain.

The revised methodology shall allow the operator to continue loading beyond this reference position until:

- A genuine maximum force is observed.
- The specimen fractures.
- The specimen reaches a safe equipment or fixture limit.
- The operator terminates the test.

The existing measurement at approximately 3.5% strain must be retained as a separate reference measurement.

The application must distinguish between:

- Estimated Flexural Modulus.
- Flexural Stress at approximately 3.5% Strain.
- Maximum Measured Flexural Stress.
- Deflection at Maximum Force.
- Flexural Strain at Maximum Force.
- Flexural Stress at Break.
- Flexural Strain at Break.

These are separate engineering properties and must not be treated as interchangeable.

## 2. Modify the existing measurement entry grid

The current grid contains the following fields for each specimen:

- S1 D1 (mm)
- S1 F1 (N)
- S1 D2 (mm)
- S1 F2 (N)
- S1 End D (mm)
- S1 End F (N)
- S1 Max F (N)
- S1 Outcome
- S1 Positions confirmed

Rename the existing End D and End F fields to Ref D and Ref F.

The reference measurement is no longer necessarily the end of the test.

Implement the following revised column structure for all five specimens:

| Column | Unit | Default |
|---|---|---|
| S1 D1 | mm | 0.50 |
| S1 F1 | N | Empty |
| S1 D2 | mm | 1.50 |
| S1 F2 | N | Empty |
| S1 Ref D | mm | 5.97333 |
| S1 Ref F | N | Empty |
| S1 Max D | mm | Empty |
| S1 Max F | N | Empty |
| S1 Peak Confirmed | Boolean | False |
| S1 Break D | mm | Empty |
| S1 Break F | N | Empty |
| S1 Outcome | Enum | NotTested |
| S1 Positions Confirmed | Boolean | False |

Repeat the same column structure for Sample 2 through Sample 5.

### Mandatory UI requirement

Maintain exactly one horizontal row per material product.

Do not introduce vertical specimen subrows.

All five specimen groups must remain accessible through horizontal scrolling.

Preserve the existing frozen material identification columns, keyboard navigation, filtering, copy/paste functionality and scroll position.

Use compact column widths and clear tooltips.

Break-related fields should be visually disabled or read-only when the specimen has not fractured.

## 3. Field definitions

### D1 and F1

Actual displacement and corresponding instantaneous force at the first modulus measurement position.

Nominal displacement: 0.50 mm.

### D2 and F2

Actual displacement and corresponding instantaneous force at the second modulus measurement position.

Nominal displacement: 1.50 mm.

### Ref D and Ref F

Actual displacement and instantaneous force at the reference strain position.

Nominal reference strain: 3.5%.

Nominal displacement for the standard specimen geometry: 5.973333 mm.

This measurement must remain independent of the maximum force and fracture measurements.

If the specimen fractures before reaching the reference displacement, leave the reference measurement unavailable.

### Max D

Actual displacement at which the maximum recorded force occurred.

Do not substitute the final displacement or fracture displacement unless the operator confirms that the maximum occurred at that position.

### Max F

Highest measured force during the valid test interval.

This may occur:

- Before the reference displacement.
- At the reference displacement.
- After the reference displacement.
- Immediately before fracture.

The maximum force may be recorded even if a genuine force peak was not reached.

### Peak Confirmed

Indicates that a genuine maximum force was observed.

A peak is confirmed when the force reaches a maximum and subsequently decreases during continued loading, or when an applicable fracture establishes the maximum.

A temporary force reduction caused by pausing the manual handwheel must not automatically be classified as a confirmed peak.

If loading is stopped while force is still increasing, Peak Confirmed must remain false.

### Break D

Actual displacement at specimen fracture.

### Break F

Instantaneous force immediately before fracture.

Do not use the residual force measured after fracture.

Break F and Max F are separate measurements and may have different values.

If the pre-fracture force cannot be captured, leave Break F as NULL.

## 4. Outcome values

Extend or adapt the existing outcome enumeration.

Suggested values:

- NotTested
- CompletedAtReference
- PeakObserved
- Fractured
- StoppedBeforePeak
- EquipmentLimit
- FixtureLimit
- NotMeasurable
- Aborted
- Invalid

Preserve compatibility with existing stored outcome values.

Peak Confirmed should remain a separate field because a specimen may reach a maximum force and subsequently fracture.

The outcome describes why the test ended.

## 5. Revised physical testing procedure

The production workflow shall be:

1. Position the specimen on the three-point bending fixture.
2. Zero the force and displacement measurements.
3. Begin loading at the defined manual target rate.
4. Record actual displacement and force at approximately 0.50 mm.
5. Record actual displacement and force at approximately 1.50 mm.
6. Record actual displacement and force at approximately 5.97 mm.
7. Continue loading, where safe and appropriate.
8. Observe the live force reading.
9. Record the maximum force and its corresponding displacement.
10. Confirm whether a genuine peak occurred.
11. If the specimen fractures, record the fracture displacement and pre-fracture force where available.
12. Select the appropriate test outcome.
13. Repeat for all five specimens.

Use continuous loading wherever practical.

Do not interpret force relaxation during a measurement pause as a genuine maximum force.

Do not continue loading if the specimen slips from the supports, the fixture becomes unstable or the equipment approaches its rated capacity.

A maximum permitted extended displacement must be configurable in the method settings.

Do not hardcode an arbitrary extended displacement limit without operator confirmation.

## 6. Engineering calculations

Use the existing centralized Flexural Calculation Service.

Do not duplicate calculation logic in the UI, reports or website exporter.

All calculations must use actual recorded displacement and applicable specimen geometry.

Default geometry:

- Specimen length: 80 mm.
- Specimen width b: 10 mm.
- Specimen thickness h: 4 mm.
- Support span L: 64 mm.

### 6.1 Estimated Flexural Modulus

```text
E = (L³ / (4 × b × h³))
    × ((F2 - F1) / (D2 - D1))
```

For the nominal geometry:

```text
E = 102.4 × (F2 - F1) / (D2 - D1)
```

Unit: MPa.

The extended test must not change the existing modulus calculation.

### 6.2 Reference Flexural Stress

```text
ReferenceFlexuralStressMPa =
    (3 × RefF × L) / (2 × b × h²)
```

For the nominal geometry:

```text
ReferenceFlexuralStressMPa = 0.6 × RefF
```

### 6.3 Actual Reference Flexural Strain

```text
ReferenceStrainPercent =
    (6 × h × RefD / L²) × 100
```

For the nominal geometry:

```text
ReferenceStrainPercent = 0.5859375 × RefD
```

Only classify the reference stress as stress at approximately 3.5% strain when the actual reference strain is within the configured tolerance.

### 6.4 Maximum Measured Flexural Stress

```text
MaximumMeasuredFlexuralStressMPa =
    (3 × MaxF × L) / (2 × b × h²)
```

For the nominal geometry:

```text
MaximumMeasuredFlexuralStressMPa = 0.6 × MaxF
```

This value represents the nominal engineering bending stress associated with the highest recorded force.

Calculate this metric whenever a valid Max F is available.

However, distinguish between a confirmed maximum and the highest force recorded before a test was terminated.

### 6.5 Flexural Strain at Maximum Force

```text
StrainAtMaximumForcePercent =
    (6 × h × MaxD / L²) × 100
```

For the nominal geometry:

```text
StrainAtMaximumForcePercent =
    0.5859375 × MaxD
```

Calculate only when Max D is available.

### 6.6 Confirmed maximum stress

When Peak Confirmed is true and valid maximum force data exists, the maximum measured stress may additionally be classified as a confirmed peak stress.

For peaks occurring beyond the conventional 3.5% strain reference, use the public-facing name:

Extended Flexural Peak Stress

Do not automatically classify extended peak stress as ISO 178 Flexural Strength.

Preserve the existing Flexural Strength metric for applicable confirmed maximum stress results within the original test method's defined scope.

### 6.7 Flexural Stress at Break

```text
FlexuralStressAtBreakMPa =
    (3 × BreakF × L) / (2 × b × h²)
```

For the nominal geometry:

```text
FlexuralStressAtBreakMPa = 0.6 × BreakF
```

Calculate only when the specimen fractured and Break F is available.

### 6.8 Flexural Strain at Break

```text
FlexuralStrainAtBreakPercent =
    (6 × h × BreakD / L²) × 100
```

For the nominal geometry:

```text
FlexuralStrainAtBreakPercent =
    0.5859375 × BreakD
```

### 6.9 Large-deflection limitation

The conventional three-point bending equations are based on simplifying beam-theory assumptions.

At larger deflections, these assumptions become less accurate.

Extended stress and strain results must therefore be described as nominal engineering values calculated using the defined test geometry.

Do not claim that the extended measurements represent exact true material stress or strain.

Do not implement an unverified large-deflection correction.

## 7. Example calculation

Use the following synthetic specimen for unit testing.

```text
L = 64 mm
b = 10 mm
h = 4 mm

D1 = 0.50 mm
F1 = 10 N

D2 = 1.50 mm
F2 = 32 N

Ref D = 5.973333 mm
Ref F = 113 N

Max D = 9.20 mm
Max F = 138 N

Peak Confirmed = True

Break D = 11.50 mm
Break F = 125 N

Outcome = Fractured
```

Expected results:

| Metric | Expected result |
|---|---:|
| Estimated Flexural Modulus | 2252.8 MPa |
| Reference Flexural Stress | 67.8 MPa |
| Reference Flexural Strain | Approximately 3.5% |
| Maximum Measured Flexural Stress | 82.8 MPa |
| Extended Flexural Peak Stress | 82.8 MPa |
| Deflection at Maximum Force | 9.20 mm |
| Nominal Strain at Maximum Force | 5.390625% |
| Flexural Stress at Break | 75.0 MPa |
| Nominal Flexural Strain at Break | 6.73828125% |

The maximum stress and fracture stress are intentionally different.

## 8. Validation requirements

Implement metric-specific validation.

- Max F must not be lower than any valid recorded instantaneous force, except within an explicitly configured measurement tolerance.
- Max D must be positive when provided.
- Break D must be positive when provided.
- Break-related metrics require a fractured outcome.
- Max D must not exceed Break D when fracture terminated the test.
- Reference measurements must not be populated if fracture occurred before the reference position.
- Missing Max D must not invalidate an otherwise valid Max F measurement.
- Missing Break F must not invalidate Break D.
- Missing fracture measurements must not invalidate modulus or reference stress.
- Fracture before D2 invalidates the two-point modulus calculation.
- A confirmed peak must not automatically be inferred from the existence of Max F.
- A specimen stopped before reaching a genuine peak must not receive a confirmed peak stress result.
- Missing or unavailable measurements must remain NULL.
- Do not substitute zero for unavailable measurements.
- Do not silently truncate high measured values.
- Apply confirmed equipment capacity limits.
- Flag extended displacement values that exceed the configured method limits.

Where a specimen exhibits nonlinear behavior before the second modulus point, flag the modulus result for review.

## 9. Database migration

Extend the existing normalized specimen data model.

Suggested additional fields:

```text
ReferenceDisplacementMm
ReferenceForceN
MaximumForceDisplacementMm
MaximumForceN
PeakConfirmed
BreakDisplacementMm
BreakForceN
```

Reuse existing fields where their semantics are already compatible.

Do not create duplicate maximum force fields.

Preserve all historical measurements.

### Migration rules

Existing End D and End F fields may represent different measurement types depending on the original outcome.

For historical specimens completed at the reference displacement:

- Migrate End D to ReferenceDisplacementMm.
- Migrate End F to ReferenceForceN.

For historical fractured specimens:

- Migrate End D to BreakDisplacementMm when the original semantics confirm this.
- Migrate End F to BreakForceN only when it represents the pre-fracture force.
- Leave reference measurements NULL unless independently recorded.

Preserve existing MaximumForceN.

Do not invent historical maximum-force displacement.

Do not automatically mark historical maximum force values as confirmed peaks.

Preserve original method versions.

Any ambiguous historical data must be flagged for review rather than silently reinterpreted.

## 10. Statistical analysis

Calculate independent statistics for each applicable metric across the five specimens.

Include:

- Mean.
- Minimum.
- Maximum.
- Median.
- Sample standard deviation.
- Coefficient of variation.
- Valid specimen count.

Metrics:

- Estimated Flexural Modulus.
- Reference Flexural Stress.
- Maximum Measured Flexural Stress.
- Extended Flexural Peak Stress.
- Deflection at Maximum Force.
- Strain at Maximum Force.
- Flexural Stress at Break.
- Flexural Strain at Break.

Additionally calculate:

- Fracture Rate.
- Confirmed Peak Rate.
- Reference Position Completion Rate.

Do not combine confirmed peak measurements with measurements terminated before reaching a peak in the confirmed peak statistics.

Always show the number of valid specimens used for each calculated average.

## 11. Methodology versioning

Preserve the existing method identifier:

```text
3DPI-FLEX-001
```

Introduce a new method version for the extended testing procedure.

Suggested version:

```text
1.1 – Extended Flexural Testing
```

The existing version 1.0 represents the original reference-limited procedure.

Version 1.1 introduces continued loading beyond the 3.5% reference strain.

Do not silently reinterpret historical version 1.0 measurements as version 1.1 results.

Keep the new method status provisional until physical validation is completed.

The maximum permitted extended displacement and termination rules must be confirmed through experimental testing before the method is finalized.

## 12. Update the Methodology Portal

Add a section titled:

### Extended Flexural Testing

Suggested public-facing text:

The 3DPIceland Labs extended three-point flexural testing procedure retains the reference measurement at approximately 3.5% flexural strain while allowing continued loading to investigate the maximum force and fracture behavior of printed polymer specimens.

The reference stress provides a common comparison point for specimens that reach the defined strain.

Continued loading allows the identification of maximum measured force, displacement at maximum force and fracture-related properties.

The reference measurement, maximum force measurement and fracture measurement are recorded independently.

A confirmed force peak is distinguished from a test that was terminated while force was still increasing.

Extended measurements beyond the conventional reference strain are reported as nominal engineering bending stress and strain values.

Due to manually controlled loading, modified modulus measurement intervals and the limitations of conventional bending equations at large deflections, the method is intended for comparative engineering analysis and is not claimed to be fully ISO 178 compliant.

## 13. Update the engineering whitepaper

Extend the existing Flexural Testing chapter.

Include:

- Motivation for extending the test beyond 3.5% strain.
- Difference between reference stress and maximum measured stress.
- Difference between maximum stress and fracture stress.
- Definition of a confirmed force peak.
- Effect of stress relaxation during manual loading.
- Large-deflection limitations.
- Updated specimen measurement fields.
- Updated engineering equations.
- Updated outcome classification.
- Method versioning.
- Experimental validation requirements.

Add a schematic force-displacement graph identifying:

1. First modulus measurement.
2. Second modulus measurement.
3. Reference strain measurement.
4. Maximum force.
5. Fracture point.

The graph must be clearly labeled as a schematic unless actual measured data is used.

Do not invent experimental extended-testing results.

## 14. Public terminology

Use the following English and Icelandic terminology where applicable:

| English | Icelandic |
|---|---|
| Estimated Flexural Modulus | Áætlaður fjaðurstuðull í beygju |
| Flexural Stress at 3.5% Strain | Beygjuspenna við 3,5% formbreytingu |
| Maximum Measured Flexural Stress | Mesta mælda beygjuspenna |
| Extended Flexural Peak Stress | Hámarksbeygjuspenna í framlengdu prófi |
| Deflection at Maximum Force | Niðurbeygja við hámarkskraft |
| Flexural Strain at Maximum Force | Hlutfallsleg formbreyting við hámarkskraft |
| Flexural Stress at Break | Beygjuspenna við brot |
| Flexural Strain at Break | Hlutfallsleg formbreyting við brot |
| Fracture Rate | Brothlutfall |
| Peak Confirmed | Hámark staðfest |

The shorter Icelandic label Beygjustífleiki may be used in charts where the full technical definition is available in a tooltip or methodology link.

## 15. Website integration

Extend the existing export model with the new applicable measurements.

Preserve backward compatibility.

Support:

- Reference stress comparisons.
- Maximum measured stress comparisons.
- Confirmed extended peak stress comparisons.
- Deflection at maximum force.
- Fracture strain comparisons.
- Fracture rate.
- Confirmed peak rate.
- Estimated modulus versus confirmed extended peak stress scatter plots.

Do not mix confirmed peak stress and incomplete maximum-force measurements in the same unlabeled ranking.

Do not publish missing measurements as zero.

Do not change existing radar weighting or historical scores without explicit approval.

## 16. Verification Center

Extend the Verification Center to verify:

- Correct database migration.
- Preservation of historical measurements.
- Correct method version relationships.
- Independent reference, maximum and fracture measurements.
- Correct calculation of all new metrics.
- Correct handling of unconfirmed peaks.
- Correct NULL handling.
- Correct statistical filtering.
- Correct website export.
- Updated Methodology Portal.
- Updated whitepaper.
- Exactly one measurement entry row per material.
- Five horizontal specimen groups.
- Working horizontal scrolling.
- Correct keyboard navigation.
- No regression in existing functionality.

## 17. Delivery requirements

Follow the existing FilamentDB build and delivery conventions.

Include:

- Build Summary.
- What to Test Now.
- Updated CHANGELOG.
- Updated MASTER_ROADMAP.
- Updated BUILD_HISTORY.
- Database migration documentation.
- Calculation verification report.
- Known limitations.
- Verification Center results.

The Verification Center must report PASS before delivery.

The primary objective of this build is to extend the existing Flexural Testing framework with independent reference, maximum-force and fracture measurements while maintaining the efficient one-material-per-row measurement entry workflow.

Do not mark the physical testing methodology as fully validated until the extended experimental measurements have been completed.