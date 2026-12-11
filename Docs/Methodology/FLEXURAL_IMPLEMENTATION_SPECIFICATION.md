# 3DPIceland FilamentDB – Flexural Testing Framework

## Implementation Specification, Testing Methodology and Whitepaper Requirements

**Project:** 3DPIceland FilamentDB / Engineering Platform<br>
**Technology:** WPF, .NET, SQLite, static website export<br>
**Feature:** Manual Three-Point Flexural Testing<br>
**Method identifier:** 3DPI-FLEX-001<br>
**Method version:** 1.0<br>
**Method status:** Provisional – repeatability validation pending<br>
**Reference methodology:** ISO 178 based, modified manual testing procedure

---

# 1. Project objective

Implement a complete new mechanical testing framework within the existing 3DPIceland FilamentDB application for manual three-point bending tests.

The framework shall provide quantitative measurements of:

- Estimated Flexural Modulus (MPa)
- Flexural Strength (MPa), when applicable
- Flexural Stress at approximately 3.5% Strain (MPa)
- Flexural Stress at Break (MPa)
- Flexural Strain at Break (%)
- Maximum Force (N)
- Deflection at Break (mm)
- Fracture Rate (%)
- Test repeatability and statistical quality indicators

The primary objective is to introduce meaningful engineering measurements expressed in standardized physical units while maintaining a practical testing workflow suitable for a database containing more than 200 filament products.

Testing is performed using an existing manually operated SAUTER/KERN TVL force test stand.

The workflow must not require automated force-displacement acquisition.

The implementation must support five specimens per filament product and minimize manual data entry.

---

# 2. Existing application integration requirements

Before implementation:

1. Inspect the current repository, database schema, application architecture and existing measurement workflows.
2. Identify existing reusable calculation services, validation services, reporting components, export functionality and UI conventions.
3. Integrate the new functionality into the existing architecture rather than creating an isolated application.
4. Use MaterialID as the canonical relationship to the material database.
5. Keep SQLite as the authoritative source of truth.
6. Preserve all existing measurement data.
7. Preserve the existing stiffness measurements based on rev/deg.
8. Do not convert historical stiffness measurements into Flexural Modulus.
9. Do not introduce duplicate material records.
10. Implement database migrations using the existing migration framework.

The new flexural measurements must remain separate from the legacy stiffness measurements.

Both measurement systems may coexist in the application and on the website.

---

# 3. Testing methodology

## 3.1 Method name

Public-facing method name:

**3DPIceland Labs – Manual Three-Point Flexural Test**

Short name:

**Manual Flexural Test**

Method identifier:

`3DPI-FLEX-001`

Method version:

`1.0`

Reference description:

`ISO 178 based – Modified manual flexural modulus measurement`

Do not describe this method as fully ISO 178 compliant or ISO 178 certified.

The method uses the conventional three-point bending geometry and engineering equations associated with flexural testing, but modifies the modulus measurement interval to accommodate manually operated equipment.

## 3.2 Testing equipment

- SAUTER/KERN TVL manual force test stand.
- Digital force gauge measuring force in Newtons.
- Digital displacement measurement.
- Three-point bending fixture.
- Two lower support rollers.
- One centrally positioned upper loading nose.
- Steel contact surfaces.
- Manual handwheel displacement control.

Equipment metadata shall be configurable and versioned.

Record the following where available:

- Force gauge manufacturer.
- Force gauge model.
- Force gauge serial number.
- Maximum force capacity.
- Force measurement resolution.
- Force measurement accuracy.
- Minimum usable force.
- Displacement measurement resolution.
- Displacement measurement accuracy.
- Calibration date.
- Fixture identifier.
- Loading nose radius.
- Support roller radius.

Unknown equipment specifications must remain unknown until confirmed.

Do not automatically assume that equipment resolution equals equipment accuracy.

## 3.3 Specimen geometry

| Parameter | Default value |
|---|---:|
| Specimen length | 80 mm |
| Specimen width | 10 mm |
| Specimen thickness | 4 mm |
| Support span | 64 mm |
| Span-to-thickness ratio | 16:1 |
| Infill | 100% |
| Number of specimens | 5 |
| Target displacement rate | 2 mm/min |
| Modulus displacement point 1 | 0.50 mm |
| Modulus displacement point 2 | 1.50 mm |
| Final target flexural strain | 3.5% |
| Nominal final displacement | 5.9733 mm |

The displayed final displacement may be rounded to 5.97 mm.

A practical manual stopping position of approximately 6.00 mm is acceptable for the modified internal method, provided the actual displacement is recorded.

Do not silently treat a measurement at 6.00 mm as an exact measurement at 3.5% strain.

## 3.4 Printing conditions

Store or reference the specimen manufacturing conditions:

- Printer.
- Nozzle diameter.
- Nozzle temperature.
- Bed temperature.
- Chamber temperature, where applicable.
- Layer height.
- Perimeter count.
- Infill percentage.
- Infill pattern.
- Print orientation.
- Print speed.
- Cooling settings.
- Material drying conditions.
- Specimen conditioning.
- Filament batch or lot number, where available.

Reuse existing material, printing and experimental framework fields where possible.

The method must support orientation metadata even if the initial production workflow uses only one standardized orientation.

Do not combine results from different print orientations into the same statistical test series.

---

# 4. Physical testing procedure

## Step 1 – Specimen preparation

Print five identical specimens using the defined specimen geometry and documented print settings.

Condition the specimens consistently before testing.

Measure specimen dimensions where practical.

The application shall support actual measured width and thickness as optional specimen-specific overrides.

If nominal dimensions are used, the method metadata must identify them as nominal.

## Step 2 – Fixture preparation

Set the distance between the centers of the lower support rollers to 64 mm.

Position the specimen symmetrically across the supports.

Ensure that the upper loading nose is centered between the lower supports.

## Step 3 – Zero position

Lower the loading nose until initial contact with the specimen is established without significant preload.

Zero the force and displacement readings according to the equipment operating procedure.

Use a consistent contact and zeroing procedure across all specimens.

## Step 4 – Begin loading

Operate the manual handwheel continuously and as uniformly as practical.

Target displacement rate:

2 mm/min.

Avoid stopping at measurement points because polymers may exhibit stress relaxation during a displacement hold.

Where possible, read the force and displacement while the handwheel is moving.

Video recording of both displays may be used for subsequent reading.

The target rate is manually controlled and is not equivalent to a verified automated crosshead speed.

## Step 5 – First modulus measurement

At approximately 0.50 mm displacement, record:

- Actual displacement D1 in mm.
- Corresponding instantaneous force F1 in N.

## Step 6 – Second modulus measurement

At approximately 1.50 mm displacement, record:

- Actual displacement D2 in mm.
- Corresponding instantaneous force F2 in N.

The actual displacement values must be used in the calculation.

The operator is not required to hit exactly 0.50 and 1.50 mm.

## Step 7 – Continue loading

Continue loading until one of the following occurs:

- Specimen fracture.
- Final target displacement is reached.
- Equipment measurement limit is reached.
- The operator aborts the test.
- Another documented invalid test condition occurs.

Record the maximum force reached during the valid test interval whenever available.

## Step 8 – Final measurement

If the specimen does not fracture:

- Record actual final displacement.
- Record instantaneous final force.
- Record maximum force, if available.
- Record whether a genuine force peak occurred before the final displacement.

If the specimen fractures:

- Record displacement at fracture.
- Record force immediately before fracture, if captured.
- Record maximum force.
- Mark the specimen as fractured.

Do not use the residual force after fracture as the force at break.

Do not invent a fracture force when the operator was unable to capture it.

## Step 9 – Repeat

Repeat the procedure for all five specimens.

---

# 5. Engineering equations

All calculations shall use SI-compatible engineering units:

- Force: N.
- Dimensions: mm.
- Stress: MPa.
- Modulus: MPa.
- Strain: %.

Since 1 N/mm² equals 1 MPa, no additional conversion factor is required.

Use the general equations internally rather than hardcoding geometry-specific constants.

## 5.1 Variable definitions

| Symbol | Description |
|---|---|
| L | Support span, mm |
| b | Specimen width, mm |
| h | Specimen thickness, mm |
| D1 | Actual first modulus displacement, mm |
| D2 | Actual second modulus displacement, mm |
| F1 | Force at first displacement, N |
| F2 | Force at second displacement, N |
| Fmax | Maximum measured force, N |
| Dfinal | Actual final displacement, mm |
| Ffinal | Force at final displacement, N |
| Dbreak | Displacement at fracture, mm |
| Fbreak | Force immediately before fracture, N |

## 5.2 Estimated Flexural Modulus

First calculate the force-displacement slope:

```text
Slope = (F2 - F1) / (D2 - D1)
```

Then calculate the modulus:

```text
EstimatedFlexuralModulusMPa =
    (L³ / (4 × b × h³))
    × ((F2 - F1) / (D2 - D1))
```

For the default specimen geometry:

```text
L = 64
b = 10
h = 4

L³ / (4 × b × h³) = 102.4
```

Simplified equation:

```text
EstimatedFlexuralModulusMPa =
    102.4 × (F2 - F1) / (D2 - D1)
```

If the operator hits exactly 0.50 and 1.50 mm:

```text
EstimatedFlexuralModulusMPa =
    102.4 × (F2 - F1)
```

The simplified equation is for documentation and verification only.

Production code must use the general geometry-dependent equation.

## 5.3 Flexural Stress

```text
FlexuralStressMPa =
    (3 × F × L) / (2 × b × h²)
```

For the default geometry:

```text
FlexuralStressMPa = 0.6 × F
```

## 5.4 Flexural Strain

```text
FlexuralStrainPercent =
    (6 × h × D / L²) × 100
```

For the default geometry:

```text
FlexuralStrainPercent = 0.5859375 × D
```

## 5.5 Final target displacement

```text
TargetDisplacement =
    (TargetStrainPercent / 100)
    × L² / (6 × h)
```

For 3.5% strain:

```text
TargetDisplacement =
    0.035 × 64² / (6 × 4)

TargetDisplacement = 5.973333 mm
```

The application must calculate the target displacement dynamically if specimen thickness or support span changes.

## 5.6 Flexural Strength

```text
FlexuralStrengthMPa =
    (3 × Fmax × L) / (2 × b × h²)
```

Only classify the result as Flexural Strength when a valid maximum stress is established through fracture or an observed genuine peak in the force-displacement response.

A final force reading alone does not establish Flexural Strength.

## 5.7 Flexural Stress at Break

```text
FlexuralStressAtBreakMPa =
    (3 × Fbreak × L) / (2 × b × h²)
```

Calculate only if fracture occurred and a valid pre-fracture force was captured.

Maximum force and fracture force must remain separate measurements.

## 5.8 Flexural Strain at Break

```text
FlexuralStrainAtBreakPercent =
    (6 × h × Dbreak / L²) × 100
```

## 5.9 Final Flexural Stress

```text
FinalFlexuralStressMPa =
    (3 × Ffinal × L) / (2 × b × h²)
```

Always associate this result with the actual final strain.

If the specimen reached approximately 3.5% strain, classify it as:

`Flexural Stress at 3.5% Strain (Approx.)`

A measurement outside the configured final-strain tolerance must not be automatically classified as a valid 3.5% endpoint measurement.

## 5.10 Apparent maximum flexural stress

A useful additional internal metric is:

```text
MaximumMeasuredFlexuralStressMPa =
    (3 × Fmax × L) / (2 × b × h²)
```

This may be calculated whenever a valid maximum force is available.

However, it must not automatically be labeled Flexural Strength when the specimen did not fracture or reach an observed peak.

---

# 6. Experimental development and validation

The modified modulus measurement interval was selected following preliminary experimental testing of nine material families.

The original ISO 178 modulus strain interval of approximately 0.05% to 0.25% corresponds to:

```text
D1 = 0.085333 mm
D2 = 0.426667 mm
Measurement interval = 0.341333 mm
```

This relatively short displacement interval is difficult to measure reliably with manually operated equipment.

The proposed modified interval is:

```text
D1 = 0.50 mm
D2 = 1.50 mm
Measurement interval = 1.00 mm
```

For the nominal geometry, this corresponds to approximately:

```text
Strain at D1 = 0.293%
Strain at D2 = 0.879%
```

This interval is approximately 2.93 times wider than the conventional ISO 178 modulus displacement interval.

The wider interval reduces the relative influence of a given displacement-reading error.

However, the modified interval can also introduce material-dependent differences because polymer stress-strain behavior is not necessarily linear throughout the interval.

The result shall therefore be called Estimated Flexural Modulus.

## 6.1 Experimental dataset

The following table contains the five actual displacement-force pairs used to evaluate the proposed modulus interval.

| Material | D1 mm | F1 N | D2 mm | F2 N | D3 mm | F3 N | D4 mm | F4 N | D5 mm | F5 N |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| PLA | 0.51 | 6.5 | 0.74 | 11.8 | 1.01 | 17.6 | 1.23 | 22.0 | 1.51 | 29.5 |
| PETG | 0.52 | 7.8 | 0.76 | 10.6 | 1.04 | 14.5 | 1.21 | 17.5 | 1.50 | 22.5 |
| ABS | 0.51 | 7.8 | 0.74 | 11.5 | 1.01 | 16.5 | 1.26 | 21.5 | 1.51 | 28.8 |
| ASA | 0.51 | 3.0 | 0.74 | 6.5 | 0.99 | 11.0 | 1.27 | 16.0 | 1.55 | 21.8 |
| PA | 0.50 | 4.5 | 0.75 | 7.0 | 1.01 | 9.5 | 1.25 | 12.0 | 1.51 | 15.0 |
| PA-CF | 0.51 | 11.0 | 0.75 | 15.5 | 1.00 | 20.8 | 1.25 | 25.0 | 1.52 | 30.0 |
| PET-CF | 0.50 | 15.5 | 0.75 | 25.5 | 1.00 | 34.5 | 1.25 | 42.5 | 1.47 | 50.0 |
| PC | 0.50 | 7.5 | 0.75 | 13.0 | 0.99 | 18.8 | 1.26 | 25.0 | 1.50 | 31.5 |
| PP | 0.49 | 2.0 | 0.75 | 2.5 | 1.00 | 4.5 | 1.25 | 5.5 | 1.50 | 6.5 |

These are preliminary development measurements, not five-specimen production results.

Do not import them as validated production material measurements.

## 6.2 Comparison of calculation methods

Method A:

Two-point slope using the first and last measurement in the interval.

Method B:

Ordinary least-squares linear regression using all five measurements in the interval, with an independently fitted intercept.

| Material | Two-point modulus MPa | Regression modulus MPa | Difference | R² |
|---|---:|---:|---:|---:|
| PLA | 2355.2 | 2313.9 | +1.79% | 0.99760 |
| PETG | 1536.0 | 1540.7 | -0.31% | 0.99270 |
| ABS | 2150.4 | 2113.8 | +1.73% | 0.98660 |
| ASA | 1851.1 | 1851.6 | -0.03% | 0.99742 |
| PA | 1064.6 | 1056.5 | +0.76% | 0.99870 |
| PA-CF | 1926.3 | 1929.5 | -0.16% | 0.99884 |
| PET-CF | 3642.1 | 3611.1 | +0.86% | 0.99817 |
| PC | 2457.6 | 2447.4 | +0.42% | 0.99882 |
| PP | 456.2 | 487.3 | -6.37% | 0.97163 |

The percentage difference is calculated as:

```text
DifferencePercent =
    ((TwoPointModulus - RegressionModulus)
    / RegressionModulus) × 100
```

Key observations:

- Eight of nine material families demonstrated less than 2% difference between the two calculation methods.
- Mean absolute difference excluding PP was approximately 0.76%.
- Maximum absolute difference excluding PP was approximately 1.79%.
- PP demonstrated a difference of approximately 6.37%.
- Seven of nine materials demonstrated R² above 0.99.
- PP exhibited the lowest measured force difference and the lowest regression linearity.
- PET-CF showed reduced apparent stiffness when the measurement interval was extended towards 2.00 mm.
- The 0.50–1.50 mm interval represents a practical preliminary compromise.

These results support the selection of a two-point calculation for the next validation stage.

They do not establish absolute measurement accuracy, repeatability, reproducibility or equivalence to ISO 178.

## 6.3 Endpoint measurements

| Material | Final displacement mm | Final force N | Final stress MPa |
|---|---:|---:|---:|
| PLA | 5.99 | 113.0 | 67.8 |
| PETG | 5.98 | 91.0 | 54.6 |
| ABS | 6.00 | 97.5 | 58.5 |
| ASA | 6.00 | 89.0 | 53.4 |
| PA | 6.01 | 67.5 | 40.5 |
| PA-CF | 5.97 | 109.0 | 65.4 |
| PET-CF | 6.02 | 120.5 | 72.3 |
| PC | 6.04 | 135.0 | 81.0 |
| PP | 5.99 | 21.0 | 12.6 |

These values represent stress at the recorded endpoint.

They must not be automatically classified as fracture strength or confirmed Flexural Strength.

## 6.4 Excluded measurement

The ASA measurement at 3.05 mm and 98.8 N was confirmed by the operator to be a data-entry error.

Exclude this measurement from all calculations and published analytical charts.

Do not replace it with an estimated or interpolated measurement.

If the original development dataset is stored, preserve the original value with an explicit exclusion flag and exclusion reason.

## 6.5 TPU limitation

TPU-95A could not be measured using the current force measurement setup.

Record the result as:

`Not measurable with current equipment`

Do not record a zero modulus or zero strength.

Do not include TPU in statistical averages or rankings for this method.

## 6.6 Repeatability validation

The next validation stage shall use:

- Five PLA specimens.
- Five PET-CF specimens.
- Five PP specimens.

Total: 15 specimens.

The purpose is to assess repeatability using the simplified two-point method.

The provisional internal target is CV below 5%.

This is an internal engineering quality target, not an ISO acceptance requirement.

PP may require a more sensitive force gauge or a separately validated procedure.

Do not automatically apply an alternative measurement interval to PP without recording a different method configuration.

---

# 7. Application user interface – mandatory layout

## 7.1 Primary design requirement

**ONE MATERIAL PRODUCT MUST OCCUPY EXACTLY ONE ROW IN THE MAIN MEASUREMENT ENTRY GRID.**

Do not display five vertically stacked specimen rows for each material.

Do not create expandable specimen subrows as the primary data-entry workflow.

The operator prefers horizontal scrolling to vertical expansion.

This is a mandatory user experience requirement.

The five specimens must be represented by five consecutive horizontal column groups.

## 7.2 Main navigation

Add a new measurement section:

`Flexural Testing`

Integrate it into the existing mechanical testing navigation.

Suggested subsections:

- Measurement Entry.
- Results.
- Test Method.
- Development Validation.
- Reports.

Reuse existing navigation patterns where possible.

## 7.3 Measurement entry grid

Conceptual layout:

```text
| Material information | Sample 1 | Sample 2 | Sample 3 | Sample 4 | Sample 5 | Summary |
```

Each material occupies one horizontal row.

Example:

```text
MaterialID | Manufacturer | Product | Type |
S1_D1 | S1_F1 | S1_D2 | S1_F2 | S1_EndD | S1_EndF | S1_MaxF | S1_Outcome |
S2_D1 | S2_F1 | S2_D2 | S2_F2 | S2_EndD | S2_EndF | S2_MaxF | S2_Outcome |
S3_... |
S4_... |
S5_... |
AvgModulus | CV | AvgEndpointStress | Status
```

The actual WPF implementation shall use the existing grid technology and UI conventions.

## 7.4 Frozen columns

Freeze the essential identifying columns on the left:

- MaterialID, if appropriate.
- Manufacturer.
- Product name.
- Material type.
- Completion status.

The operator must always be able to identify the material while scrolling horizontally.

## 7.5 Grouped headers

Use visually distinguishable specimen groups:

- Sample 1.
- Sample 2.
- Sample 3.
- Sample 4.
- Sample 5.
- Calculated Results.

Each group must have a clear header.

Use alternating subtle backgrounds or separators between groups.

Avoid excessive colors and unnecessary visual complexity.

## 7.6 Fields within each specimen group

| Field | Default | Editable |
|---|---|---|
| D1 (mm) | 0.50 | Yes |
| F1 (N) | Empty | Yes |
| D2 (mm) | 1.50 | Yes |
| F2 (N) | Empty | Yes |
| End D (mm) | Calculated target | Yes |
| End F (N) | Empty | Yes |
| Max F (N) | Empty | Yes |
| Outcome | Not tested | Yes |

Optional fields available through a compact specimen details dialog:

- Actual specimen width.
- Actual specimen thickness.
- Notes.
- Equipment override.
- Measurement quality flags.
- Exclusion reason.
- Operator information.

Do not place all optional metadata in the primary entry grid.

## 7.7 Outcome selector

Suggested values:

```text
NotTested
CompletedAtTarget
Fractured
PeakObserved
EquipmentLimit
NotMeasurable
Aborted
Invalid
```

A genuine peak may also be represented as a separate Boolean field so that fracture and prior peak can coexist.

For a fractured specimen:

- End D represents fracture displacement.
- End F represents pre-fracture force.
- Max F remains the maximum recorded force.

For an unbroken specimen:

- End D represents final displacement.
- End F represents final instantaneous force.

The UI shall adapt tooltips and validation messages according to the selected outcome.

## 7.8 Data-entry optimization

The operator should normally enter only:

```text
F1
F2
End F
Max F, when different or independently available
Outcome, when required
```

Displacement fields should already contain the nominal target values.

The operator may override them with actual measured values.

Important: default displacement values are not evidence that those exact positions were measured. The operator must confirm that the defaults are applicable.

Support:

- Tab navigation.
- Enter to commit and advance.
- Keyboard-only data entry.
- Copy and paste from Excel.
- Multi-cell paste.
- Automatic saving using existing application conventions.
- Visible unsaved changes indicator where applicable.
- Jump to next incomplete specimen.
- Jump to Sample 1–5.
- Horizontal scrollbar.
- Search and filter by manufacturer, material type and completion status.
- Preserve selected material and scroll position during refresh.

Do not require a separate modal dialog for every specimen.

## 7.9 Maximum force shortcut

Provide a shortcut such as:

`Use End Force as Max`

Only use this shortcut when the operator confirms that the end force was also the maximum force.

Do not automatically infer that maximum force equals final force merely because no maximum force was entered.

## 7.10 Calculated results columns

After the five specimen groups, display:

- Valid modulus specimen count.
- Average Estimated Flexural Modulus.
- Modulus standard deviation.
- Modulus CV%.
- Average Final Flexural Stress.
- Average Flexural Stress at approximately 3.5% strain.
- Average Flexural Strength, when available.
- Average Flexural Stress at Break.
- Average Flexural Strain at Break.
- Fracture count.
- Fracture rate.
- Overall quality status.

Calculated values must be read-only.

Provide a compact summary visible without scrolling through every specimen group if practical, while preserving the one-row-per-material layout.

---

# 8. Database design

The UI shall display one material per row.

The SQLite database must remain normalized.

Do not create a single wide database table containing hardcoded Sample1 through Sample5 columns.

The application shall pivot normalized specimen records into horizontal UI column groups.

Adapt the following conceptual schema to the existing database architecture.

## 8.1 FlexuralTestMethods

Suggested fields:

```text
MethodID
MethodCode
MethodVersion
MethodName
MethodStatus
ReferenceStandard
SpecimenLengthMm
DefaultWidthMm
DefaultThicknessMm
SupportSpanMm
TargetSpeedMmPerMin
ModulusTargetD1Mm
ModulusTargetD2Mm
FinalTargetStrainPercent
DefaultSpecimenCount
MethodologyText
CreatedUtc
UpdatedUtc
```

Method versions must be immutable once used for published measurements, or managed through the existing versioned methodology mechanism.

Changing a method must not silently reinterpret historical measurements.

## 8.2 FlexuralTestSeries

Suggested fields:

```text
SeriesID
MaterialID
MethodID
EquipmentID
PrintProfileID
PrintOrientation
TestDate
Operator
SpecimenCountPlanned
SeriesStatus
Notes
CreatedUtc
UpdatedUtc
```

Support multiple historical series for the same material.

A material may have one selected production series for website publication.

Do not average different series automatically.

## 8.3 FlexuralTestSpecimens

Suggested fields:

```text
SpecimenID
SeriesID
SpecimenNumber

ActualWidthMm
ActualThicknessMm
ActualSupportSpanMm

Displacement1Mm
Force1N

Displacement2Mm
Force2N

EndDisplacementMm
EndForceN
MaximumForceN

Outcome
PeakObserved
Fractured

DimensionsAreNominal
MeasurementPositionsConfirmed

IsExcluded
ExclusionReason
QualityFlags
Notes

CreatedUtc
UpdatedUtc
```

Recommended unique constraint:

```text
UNIQUE (SeriesID, SpecimenNumber)
```

The number of specimens should default to five but the underlying database should support additional specimens for research or future methodology versions.

## 8.4 Development measurement points

The experimental framework should support optional full force-displacement datasets.

Reuse the existing experimental framework where possible.

Conceptual fields:

```text
MeasurementPointID
SpecimenID
PointNumber
TargetDisplacementMm
ActualDisplacementMm
ForceN
IsExcluded
ExclusionReason
```

This is for methodology development and advanced analysis.

It must not complicate the standard two-point production workflow.

## 8.5 Calculated results

Prefer a centralized deterministic calculation service.

If calculated values are persisted for export or performance reasons, they must include the applicable calculation or method version and be reproducible from raw measurements.

Never allow manual editing of derived MPa results.

## 8.6 Null handling

Use NULL for:

- Missing measurements.
- Measurements that could not be captured.
- Not applicable results.
- Not measurable results.
- Invalid derived values.

Never substitute zero for a missing measurement.

A genuine measured zero must remain distinguishable from missing data.

---

# 9. Calculation service architecture

Implement a centralized service, following existing project naming conventions.

Suggested conceptual components:

```text
FlexuralCalculationService
FlexuralValidationService
FlexuralStatisticsService
FlexuralExportService
```

The calculation service shall accept:

- Raw specimen measurements.
- Applicable specimen geometry.
- Method configuration.
- Equipment metadata where required.

It shall return:

- Calculated metrics.
- Actual measurement strain values.
- Result applicability.
- Validation errors.
- Quality warnings.

Use the same calculation service for:

- Measurement entry.
- Results pages.
- Reports.
- Website exports.
- Verification Center.
- Experimental analysis.

Do not duplicate the equations across UI view models, reports and export code.

---

# 10. Validation rules

## 10.1 Hard validation errors

Reject or mark invalid:

- Non-positive specimen width.
- Non-positive specimen thickness.
- Non-positive support span.
- D2 less than or equal to D1.
- Negative force values under the defined positive compression convention.
- F2 less than or equal to F1 for modulus calculation.
- Non-finite numeric values.
- Duplicate specimen numbers in a series.
- Missing material relationship.
- Missing method relationship.
- Fracture displacement before the second modulus point when calculating the two-point modulus.
- Maximum force below a recorded valid instantaneous force, beyond applicable measurement tolerance.
- Force values exceeding the confirmed force gauge capacity.

A specimen with an invalid modulus may still contain valid fracture or endpoint results.

Validation must be metric-specific rather than invalidating every result automatically.

## 10.2 Displacement tolerance warnings

Suggested provisional configurable warning intervals:

```text
D1 target: 0.50 mm
Suggested warning tolerance: ±0.05 mm

D2 target: 1.50 mm
Suggested warning tolerance: ±0.05 mm
```

Use actual recorded displacement in the calculation even when outside these intervals.

Out-of-tolerance results should be flagged for review.

Do not silently treat a substantially different measurement interval as equivalent.

The tolerance values are proposed internal defaults and require operator confirmation.

## 10.3 Final strain tolerance

Suggested provisional tolerance:

```text
Target strain: 3.50%
Tolerance: ±0.05 percentage points
```

If actual final strain is within tolerance, the result may be classified as approximate 3.5% endpoint stress.

Always retain actual strain.

If outside tolerance, retain the final stress but flag it as a non-standard endpoint.

## 10.4 Low-force warning

PP and similar materials may produce a small force difference between the modulus points.

Calculate:

```text
DeltaForce = F2 - F1
```

If the force gauge resolution is known:

```text
ForceResolutionRatio =
    DeltaForce / ForceGaugeResolution
```

Use a configurable warning threshold.

A proposed initial warning threshold is fewer than 20 resolution increments across the modulus interval.

This is an internal screening rule, not a complete uncertainty calculation.

If force gauge accuracy is known, incorporate it separately.

Do not invent equipment accuracy or resolution when unknown.

## 10.5 Equipment and specimen compliance

Display an appropriate method limitation warning:

The stand displacement measurement may include deformation of the test frame, load cell and fixtures.

The calculated modulus is therefore an apparent or estimated flexural modulus unless actual specimen deflection or system compliance has been independently established.

Do not apply an assumed compliance correction.

Support a future versioned compliance correction if a valid calibration procedure is implemented.

## 10.6 No arbitrary material result caps

Do not reuse the existing tensile, impact or legacy stiffness result caps.

Flexural measurements have their own physical and equipment-dependent limits.

Unexpectedly high results should generate review warnings rather than be silently truncated.

---

# 11. Outcome-specific calculation rules

| Metric | Completed at target | Fractured | Genuine peak observed |
|---|---|---|---|
| Estimated Flexural Modulus | If valid | If both points valid before fracture | If both points valid before peak |
| Final Flexural Stress | Yes | Not as an unbroken endpoint | If final reading available |
| Stress at approx. 3.5% strain | If within tolerance | Only if valid endpoint reached before fracture and captured | If valid endpoint captured |
| Flexural Strength | Not automatically | If valid maximum captured | If valid maximum captured |
| Flexural Stress at Break | No | If pre-fracture force captured | Only if also fractured |
| Flexural Strain at Break | No | If fracture displacement captured | Only if also fractured |

If a specimen breaks before the second modulus measurement:

- Preserve the fracture data.
- Calculate applicable fracture and strength metrics.
- Leave modulus as NULL.
- Do not extrapolate the missing second measurement.

If a specimen is not measurable:

- Store the outcome.
- Leave unavailable metrics as NULL.
- Display N/A.
- Exclude it from numerical averages.

---

# 12. Statistical analysis

Calculate statistics separately for each metric.

Do not combine different physical properties into the same average.

## 12.1 Mean

```text
Mean = Sum(ValidValues) / ValidCount
```

## 12.2 Sample standard deviation

```text
SD =
    sqrt(
        Sum((Value - Mean)²)
        / (ValidCount - 1)
    )
```

Require at least two valid specimens.

## 12.3 Coefficient of variation

```text
CVPercent = (SD / Mean) × 100
```

Require at least two valid specimens and a positive mean.

## 12.4 Additional statistics

Calculate:

- Minimum.
- Maximum.
- Median.
- Valid specimen count.
- Excluded specimen count.
- Missing specimen count.
- Planned specimen count.

## 12.5 Fracture rate

```text
FractureRatePercent =
    FracturedValidSpecimens
    / SpecimensWithValidOutcome
    × 100
```

Do not include untested, aborted or not measurable specimens in the denominator.

## 12.6 Provisional quality classification

Suggested internal defaults:

| CV | Quality |
|---|---|
| Below 5% | Good repeatability |
| 5% to below 10% | Review recommended |
| 10% or above | High variability |

These are internal screening thresholds.

They are not measurement accuracy claims.

Make thresholds configurable and versioned.

A high CV must not automatically delete or exclude a specimen.

Outlier exclusion requires an explicit reason.

## 12.7 Series completion

Distinguish:

- Not started.
- In progress.
- Five specimens attempted.
- Complete with valid results.
- Complete with warnings.
- Requires review.
- Not measurable.
- Approved for publication.

A series can be operationally complete even if some specimens did not produce valid modulus results.

The valid count must remain visible for every reported metric.

## 12.8 R² handling

Do not calculate or display a meaningful regression R² for the standard two-point production method.

Two points define a straight line and cannot independently establish linearity.

R² is only applicable to development measurements with additional points.

---

# 13. Results page

Add a Flexural Results view with one row per material.

Suggested columns:

```text
Manufacturer
Product
Material Type
Estimated Flexural Modulus MPa
Modulus CV %
Valid Modulus Samples
Final Flexural Stress MPa
Stress at Approx. 3.5% Strain MPa
Flexural Strength MPa
Flexural Stress at Break MPa
Flexural Strain at Break %
Fracture Rate %
Method Version
Quality Status
```

Support sorting and filtering.

Provide a specimen details view when a material is selected.

The details view may display individual specimens vertically because it is an analytical detail view, not the primary bulk measurement entry page.

The mandatory one-material-per-row rule applies to the main measurement entry workflow.

---

# 14. Charts and engineering analytics

Implement the following charts using existing chart components.

## 14.1 Estimated Flexural Modulus comparison

- Horizontal bar chart.
- MPa or GPa display selector.
- Material type filter.
- Manufacturer filter.
- Sorting.
- Optional standard deviation error bars.
- Valid specimen count in tooltip.

## 14.2 Endpoint stress comparison

Display stress at approximately 3.5% strain.

Do not mix it with Flexural Strength in the same unlabeled ranking.

## 14.3 Flexural Strength comparison

Include only materials with valid strength results.

Show the number of valid specimens.

## 14.4 Modulus versus endpoint stress

Scatter plot:

```text
X-axis: Estimated Flexural Modulus (MPa)
Y-axis: Flexural Stress at approximately 3.5% strain (MPa)
```

Purpose:

Distinguish material stiffness from resistance to bending at the defined endpoint.

## 14.5 Modulus versus Flexural Strength

Separate scatter plot for materials with valid Flexural Strength results.

## 14.6 Fracture rate comparison

Show percentage of valid specimens that fractured during the defined test.

## 14.7 Performance versus price

Integrate the new metrics into the existing Performance vs Price chart where appropriate.

Support:

- Estimated Flexural Modulus.
- Endpoint flexural stress.
- Flexural Strength.
- Modulus per unit price, if consistent with existing analytics.

Missing results must not appear as zero.

## 14.8 Development validation charts

Provide:

- Force-displacement curves.
- Two-point versus five-point modulus comparison.
- Percentage difference.
- Regression R².
- Selected modulus interval visualization.

Use actual displacement coordinates for analytical charts.

Excluded data points must not contribute to plotted analytical curves or regression calculations.

Do not invent a continuous measured force-displacement curve for production specimens that only contain two modulus points and endpoint measurements.

---

# 15. Website export integration

Extend the existing static website export pipeline.

Maintain backward compatibility with existing website data.

Suggested conceptual JSON structure:

```json
{
  "flexural": {
    "methodCode": "3DPI-FLEX-001",
    "methodVersion": "1.0",
    "methodStatus": "Provisional",
    "specimenCountPlanned": 5,
    "validModulusCount": null,
    "estimatedModulusMPa": null,
    "modulusStandardDeviationMPa": null,
    "modulusCVPercent": null,
    "endpointStressMPa": null,
    "stressAtApprox35PercentMPa": null,
    "flexuralStrengthMPa": null,
    "stressAtBreakMPa": null,
    "strainAtBreakPercent": null,
    "fractureRatePercent": null,
    "qualityStatus": null
  }
}
```

Adapt naming to existing export conventions.

The example contains null values intentionally.

Do not publish development measurements as validated production results.

The website must distinguish:

- Not tested.
- Not applicable.
- Not measurable.
- Provisional result.
- Published production result.

## 15.1 Material detail page

Add a Flexural Properties section.

Display applicable metrics only.

Include:

- Value.
- Unit.
- Valid specimen count.
- CV where available.
- Method version.
- Link to methodology.

## 15.2 Material comparison

Add the new flexural metrics to material comparison functionality.

Do not automatically include them in existing radar scores until normalization, missing-value behavior and weighting have been explicitly reviewed.

Preserve existing historical comparison behavior.

## 15.3 Terminology

Use:

`Estimated Flexural Modulus`

Do not shorten it to `Elastic Modulus` without explaining that the measurement is based on flexural testing.

Use:

`Flexural Stress at 3.5% Strain (Approx.)`

when appropriate.

Use:

`Flexural Strength`

only for valid maximum stress results.

---

# 16. Methodology Portal content

Add a dedicated section titled:

**Manual Three-Point Flexural Testing**

Use the following public-facing methodology text as the foundation.

## Overview

The 3DPIceland Labs Manual Three-Point Flexural Test evaluates the bending behavior of FDM/FFF printed polymer specimens.

The test measures resistance to bending and provides engineering values expressed in MPa.

A rectangular specimen is supported at two positions and loaded at its midpoint using a manually operated force test stand.

The method provides an estimated flexural modulus, bending stress at a defined deformation, and fracture-related properties where applicable.

## Specimen and fixture geometry

The nominal specimen dimensions are 80 × 10 × 4 mm.

The distance between the lower support centers is 64 mm, resulting in a span-to-thickness ratio of 16:1.

Five specimens are tested for each material and defined printing configuration.

## Measurement procedure

The specimen is loaded manually at a target displacement rate of 2 mm/min.

Force is recorded at approximately 0.50 mm and 1.50 mm displacement.

The actual displacement values are used to calculate the slope of the force-displacement response.

Loading continues until specimen fracture or the defined endpoint of approximately 3.5% flexural strain.

For the nominal specimen geometry, this endpoint corresponds to approximately 5.97 mm displacement.

## Estimated Flexural Modulus

The estimated flexural modulus describes the resistance of a printed specimen to bending deformation.

A higher value indicates a stiffer specimen within the selected measurement interval.

The calculation uses the measured change in force divided by the measured change in displacement, combined with the specimen geometry and support span.

The selected measurement interval differs from the conventional ISO 178 modulus interval to improve practical measurement with manually operated equipment.

Consequently, the reported result is identified as Estimated Flexural Modulus.

## Flexural Strength and endpoint stress

If a specimen fractures or exhibits a confirmed maximum force before the test endpoint, an applicable Flexural Strength value may be calculated.

If the specimen remains intact and the force continues increasing until the defined endpoint, the result is reported as flexural stress at approximately 3.5% strain.

These properties are related but are not interchangeable.

## Statistical reporting

Five specimens are planned for each material.

Results are reported using the mean of valid measurements, sample standard deviation, coefficient of variation and valid specimen count.

Unavailable or invalid measurements are excluded from the applicable statistical calculation and are never substituted with zero.

## Method development

The selected modulus interval was evaluated using preliminary measurements from PLA, PETG, ABS, ASA, PA, PA-CF, PET-CF, PC and PP.

Two-point modulus calculations were compared against five-point linear regression over the same displacement interval.

Eight of nine material families demonstrated less than 2% difference between the two calculation methods.

PP demonstrated a larger difference, highlighting the limitations of force measurement at low loads.

These observations support the simplified measurement procedure but do not establish absolute accuracy or equivalence to standardized automated testing.

## Limitations

The method is based on the principles and geometry of ISO 178 but is not claimed to be fully compliant with that standard.

The principal limitations are:

- Manually controlled displacement rate.
- Modified modulus measurement interval.
- Limited number of recorded force-displacement points.
- Potential deformation of the measurement system.
- Force gauge resolution and accuracy.
- Material-dependent nonlinearity.
- Operator-dependent measurement variation.
- Influence of FDM/FFF print orientation and manufacturing conditions.

Results are primarily intended for consistent comparative engineering analysis within the 3DPIceland Labs testing framework.

---

# 17. Whitepaper requirements

Extend the existing engineering whitepaper with a dedicated chapter.

Suggested chapter title:

**Development of a Practical Manual Three-Point Flexural Testing Method for FDM/FFF Materials**

The chapter shall contain the following sections.

## 17.1 Abstract

Describe the development of a practical flexural testing method for a large filament comparison database using manually operated force measurement equipment.

Explain the objective of reducing measurement workload while retaining useful comparative engineering data.

## 17.2 Introduction

Explain the difference between:

- Tensile strength.
- Layer adhesion.
- Impact resistance.
- Flexural stiffness.
- Flexural strength.
- Flexural stress at a defined strain.

Explain why stiffness and strength must be reported separately.

## 17.3 Equipment and specimen geometry

Document the actual test stand, force gauge, displacement measurement and three-point fixture.

Include a labeled three-point bending schematic showing:

- Applied force F.
- Support span L.
- Specimen width b.
- Specimen thickness h.
- Midpoint deflection D.
- Lower supports.
- Upper loading nose.

Do not invent equipment specifications.

## 17.4 Mathematical foundation

Include the general equations from Section 5.

Explain the dependence on:

- Support span.
- Specimen width.
- Specimen thickness.
- Force.
- Displacement.

Highlight that thickness enters the stress equation as h² and the modulus equation as h³.

Consequently, specimen dimensional variation can significantly influence calculated results.

## 17.5 Motivation for the modified interval

Explain that the conventional modulus displacement interval is approximately 0.341 mm for the nominal specimen geometry.

The modified interval is approximately 1.00 mm.

Include a table comparing:

| Parameter | Conventional interval | Modified interval |
|---|---:|---:|
| Initial displacement | 0.0853 mm | 0.50 mm |
| Final displacement | 0.4267 mm | 1.50 mm |
| Measurement interval | 0.3413 mm | 1.00 mm |
| Initial strain | 0.05% | 0.293% |
| Final strain | 0.25% | 0.879% |

Explain that the wider interval reduces sensitivity to a given displacement-reading error but may introduce differences caused by material nonlinearity.

## 17.6 Preliminary experimental study

Include:

- The nine tested material families.
- Actual five-point measurement dataset.
- Two-point versus regression comparison table.
- Regression R² values.
- Endpoint stress measurements.
- Discussion of PP measurement limitations.
- TPU not measurable outcome.
- Documented exclusion of the incorrect ASA data point.

## 17.7 Interpretation

State that agreement between two calculation methods applied to the same dataset is not independent validation of the equipment or the physical measurement.

Do not describe the observed difference as overall measurement accuracy.

## 17.8 Repeatability study

Create a section for the planned 15-specimen validation.

Until actual measurements are available, clearly label this section:

`Validation pending`

Do not invent repeatability results.

After validation, include:

- Individual specimen measurements.
- Mean.
- Standard deviation.
- CV.
- Valid specimen count.
- Observed fracture behavior.
- Discussion of low-force measurement limitations.

## 17.9 Measurement uncertainty

Discuss the following sources:

- Force gauge accuracy.
- Force gauge resolution.
- Displacement measurement accuracy.
- Displacement measurement resolution.
- Stand and fixture compliance.
- Initial contact and zeroing.
- Specimen width.
- Specimen thickness.
- Support span.
- Manual displacement rate.
- Material stress relaxation.
- Print orientation.
- Specimen conditioning.
- Moisture content.
- Operator variation.

For small independent dimensional and slope uncertainties, an illustrative first-order modulus uncertainty relationship is:

```text
Relative uncertainty in E ≈
sqrt(
    (3 × uL/L)²
    + (ub/b)²
    + (3 × uh/h)²
    + (um/m)²
)
```

Where the uncertainty terms must come from actual equipment and measurement characterization.

Do not calculate a numerical uncertainty budget without confirmed inputs.

Systematic compliance and rate effects require separate evaluation.

## 17.10 Conclusions

State that the preliminary development data supports further validation of a practical two-point manual flexural testing method.

The method reduces measurement workload while providing useful comparative values in MPa.

Do not claim equivalence to standardized automated testing.

## 17.11 References

Reference the applicable ISO 178 standard using its verified title and edition.

Reference the actual SAUTER/KERN equipment documentation.

Reference the internal 3DPIceland Labs development dataset.

Do not fabricate standard clause numbers, equipment specifications or external references.

---

# 18. Reports

Integrate the following reports into the existing reporting framework.

## Flexural Test Report

Include:

- Material information.
- Test method and version.
- Equipment.
- Specimen geometry.
- Five specimen measurements.
- Calculated results.
- Statistics.
- Fracture outcomes.
- Quality warnings.
- Operator notes.

## Flexural Material Comparison Report

Include:

- Selected materials.
- Estimated modulus.
- Endpoint stress.
- Flexural Strength where applicable.
- Valid specimen counts.
- CV.
- Charts.

## Flexural Quality Report

Include:

- Incomplete series.
- High variability.
- Low-force warnings.
- Invalid measurements.
- Excluded specimens.
- Missing equipment metadata.
- Results requiring review.

## Flexural Method Validation Report

Include:

- Development measurement points.
- Two-point calculation.
- Regression calculation.
- R².
- Difference percentage.
- Repeatability validation results when available.

---

# 19. Verification Center

Extend the existing Verification Center.

Required checks:

1. Database migration completed successfully.
2. Existing material relationships preserved.
3. No orphaned flexural series.
4. No orphaned specimens.
5. No duplicate specimen numbers.
6. All calculations use the centralized calculation service.
7. Missing values remain NULL.
8. Invalid modulus values are not published.
9. Fracture metrics require valid fracture data.
10. Endpoint stress is not mislabeled as Flexural Strength.
11. TPU not measurable results are not exported as zero.
12. Excluded measurements are not used in statistics.
13. Historical method versions remain associated with their results.
14. Website export remains backward compatible.
15. Legacy stiffness results remain unchanged.
16. Main measurement entry uses one row per material.
17. Horizontal scrolling works correctly.
18. Frozen identifying columns remain visible.
19. Statistical results match independent verification calculations.
20. Verification Center reports PASS before delivery.

---

# 20. Unit tests and acceptance examples

Use the following known calculations.

## Test A – PLA modulus

```text
L = 64
b = 10
h = 4

D1 = 0.51
F1 = 6.5

D2 = 1.51
F2 = 29.5
```

Expected:

```text
Estimated Flexural Modulus = 2355.2 MPa
```

## Test B – PETG modulus

```text
D1 = 0.52
F1 = 7.8
D2 = 1.50
F2 = 22.5
```

Expected:

```text
Estimated Flexural Modulus = 1536.0 MPa
```

## Test C – PET-CF modulus

```text
D1 = 0.50
F1 = 15.5
D2 = 1.47
F2 = 50.0
```

Expected:

```text
Estimated Flexural Modulus ≈ 3642.061856 MPa
```

## Test D – PP modulus

```text
D1 = 0.49
F1 = 2.0
D2 = 1.50
F2 = 6.5
```

Expected:

```text
Estimated Flexural Modulus ≈ 456.237624 MPa
```

## Test E – PLA endpoint

```text
Final force = 113 N
Final displacement = 5.99 mm
Outcome = CompletedAtTarget
```

Expected:

```text
Final Flexural Stress = 67.8 MPa
Actual Final Strain ≈ 3.509766%
Flexural Strength = NULL
```

## Test F – Hypothetical fracture

```text
Maximum force = 145 N
Force at break = 140 N
Displacement at break = 4.2 mm
Outcome = Fractured
```

Expected:

```text
Flexural Strength = 87.0 MPa
Flexural Stress at Break = 84.0 MPa
Flexural Strain at Break = 2.4609375%
Stress at 3.5% strain = NULL
```

## Test G – Early fracture

```text
Displacement at break = 1.2 mm
Second modulus measurement unavailable
```

Expected:

```text
Estimated Flexural Modulus = NULL
Applicable fracture metrics remain available
```

## Test H – Not measurable

```text
Material = TPU-95A
Outcome = NotMeasurable
```

Expected:

```text
Estimated Flexural Modulus = NULL
Flexural Strength = NULL
Endpoint Stress = NULL
Display = N/A
```

## Test I – Missing maximum force

```text
Final force available
Maximum force missing
No fracture
No confirmed peak
```

Expected:

```text
Final Flexural Stress is calculated
MaximumMeasuredFlexuralStress = NULL
Flexural Strength = NULL
```

## Test J – Invalid modulus interval

```text
D1 = 1.5
D2 = 0.5
```

Expected:

```text
Estimated Flexural Modulus = NULL
Validation error
```

## Test K – Statistics

Use the following synthetic modulus values:

```text
2000
2100
2200
2300
2400
```

Expected:

```text
Mean = 2200 MPa
Sample SD ≈ 158.113883 MPa
CV ≈ 7.186995%
Valid count = 5
```

## Test L – Geometry override

Verify that changing specimen thickness changes the modulus according to h³ and stress according to h².

Verify that the final target displacement is recalculated.

## Test M – Data-entry grid

Load at least 200 material records.

Verify:

- Exactly one main grid row per material.
- Five horizontal specimen groups.
- Horizontal scrolling.
- Frozen material columns.
- Keyboard navigation.
- Data persistence after application restart.
- No duplicated material records.
- Acceptable responsiveness.

---

# 21. Performance requirements

The database contains more than 200 materials.

The measurement grid may contain approximately 40 specimen input columns plus identifying and summary columns.

Use appropriate WPF virtualization and efficient data binding.

Avoid:

- Loading a separate heavy user control for every cell.
- Recalculating every material when one specimen changes.
- Rebuilding the complete grid after each measurement.
- Losing horizontal scroll position after saving.
- Blocking the UI thread during database or export operations.

Recalculate only the affected specimen and series where practical.

---

# 22. Implementation roadmap

Implement the feature as a dedicated Flexural Testing milestone.

Follow the existing project versioning conventions.

Do not assume a new major version number without inspecting the current roadmap.

Each build should have one clearly defined primary objective.

## Build 1 – Database and calculation foundation

- Database migration.
- Method configuration.
- Normalized specimen storage.
- Calculation service.
- Validation service.
- Unit tests.
- Verification Center integration.

## Build 2 – Measurement entry workflow

- One-row-per-material grid.
- Five horizontal specimen groups.
- Frozen columns.
- Keyboard entry.
- Outcome handling.
- Automatic calculations.
- Persistence.

## Build 3 – Results and statistics

- Statistical analysis.
- Results page.
- Quality indicators.
- Material comparison.
- Reports.

## Build 4 – Development validation

- Experimental measurement point integration.
- Regression analysis.
- Development dataset.
- Two-point versus regression comparison.
- Repeatability validation support.

## Build 5 – Website and documentation

- Static website export.
- Material detail integration.
- Comparison charts.
- Methodology Portal.
- Whitepaper chapter.
- Public terminology and limitations.

## Build 6 – Final integration and verification

- Regression testing.
- Performance testing.
- Database integrity checks.
- Export verification.
- Documentation review.
- Verification Center PASS.

Do not mark the physical testing methodology as validated merely because software implementation is complete.

---

# 23. Delivery requirements

Follow the established FilamentDB delivery workflow.

Each delivered build must include:

```text
README.md

App/

Docs/
    CHANGELOG.md
    MASTER_ROADMAP.md
    BUILD_HISTORY.md

Reports/
```

Also include or update appropriate methodology documentation, for example:

```text
Docs/
    Methodology/
        FLEXURAL_TEST_METHOD.md
        FLEXURAL_VALIDATION.md
        FLEXURAL_EQUATIONS.md

    Whitepaper/
        FLEXURAL_TESTING_CHAPTER.md
```

Adapt file locations to the existing repository structure.

Every build must include:

- Build Summary.
- What to Test Now.
- Database migration details.
- Known limitations.
- Verification Center results.
- Updated roadmap.
- Updated changelog.
- Updated build history.

Do not remove or overwrite unrelated existing functionality.

---

# 24. Final acceptance criteria

The feature is accepted when:

- The operator can enter five specimen measurements for a material using one horizontal grid row.
- Actual displacement values can override the nominal defaults.
- Estimated Flexural Modulus is calculated correctly.
- Fracture and endpoint measurements are handled correctly.
- Flexural Strength is distinguished from endpoint stress.
- Missing results remain NULL.
- Statistics are calculated per metric using valid specimens.
- The method supports equipment limitations and low-force warnings.
- Historical measurements remain intact.
- Methodology documentation is available in the Methodology Portal.
- The engineering whitepaper includes the experimental development and limitations.
- Website exports use correct terminology.
- Development measurements are not confused with production measurements.
- The application remains responsive with more than 200 materials.
- Verification Center reports PASS.

The implementation must prioritize practical laboratory workflow, engineering transparency, data integrity and reproducible calculations.

**The primary workflow is one material per row, five horizontal specimen groups, two modulus measurements per specimen, and one endpoint or fracture measurement.**