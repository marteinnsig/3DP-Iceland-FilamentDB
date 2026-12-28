using System.Globalization;
using System.IO;
using System.Text;
using FilamentDbApp.Models;

namespace FilamentDbApp.Services;

public sealed class DocumentationEngineService
{
    public const string WhitepaperFileName = "3DPIceland_Labs_Mechanical_Testing_Methodology_v1.0.pdf";

    public DocumentationDocument BuildDocument(DateTime generatedAt, double torsionDiameterMm = Calculations.TorsionShearStressService.DefaultDiameterMm)
    {
        _ = Calculations.TorsionShearStressService.Factor(torsionDiameterMm);
        return new(
        "3DPIceland Labs Mechanical Testing Methodology",
        "1.0",
        generatedAt,
        BuildSections(torsionDiameterMm));
    }

    private static IReadOnlyList<DocumentationSection> BuildSections(double torsionDiameterMm) => new List<DocumentationSection>
    {
        S("introduction", "1. Introduction and scope",
            "Purpose, intended use, terminology and boundaries of the 3DPIceland Labs mechanical-testing programme.",
            "## Purpose",
            "3DPIceland Labs maintains a comparative database of fused-filament-fabrication materials. The purpose of the programme is to print specimens under controlled and repeatable conditions, measure their mechanical response with the same equipment and calculation path, and make the resulting comparisons understandable to makers, designers and filament manufacturers.",
            "The project is designed around consistency rather than accreditation. A result is most useful when it can be compared directly with other results produced by the same workflow. Every specimen therefore passes through a common chain: material preparation, controlled slicing, printing, specimen identification, physical testing, native calculation, verification and publication.",
            "## What the whitepaper covers",
            "This document describes the current printing standard, specimen handling, tensile and layer-adhesion testing, peak-torque torsion testing, manual and extended flexural testing, legacy pendulum impact testing, direct Izod and Charpy impact testing, stiffness testing, flexible-material compression, Recovery, Shore A/D hardness measurements, fixture-specific Heat Deflection testing, statistical processing, confidence indicators, data governance and publication pipeline. It also documents known limitations and the conditions under which results should be interpreted.",
            "## What the whitepaper does not claim",
            "The equipment is not represented as an accredited ISO or ASTM laboratory system. The specimen geometries, fixtures and calculations are optimized for internal comparison and practical repeatability. Values should not be substituted automatically for certified material-datasheet values, structural design allowables or safety-critical engineering calculations.",
            "NOTE: A published number should always be read together with print orientation, sample count, spread and methodology version."),

        S("philosophy", "2. Testing philosophy",
            "Why the programme emphasizes comparative engineering, stable procedures and transparent uncertainty.",
            "## Comparative engineering",
            "FFF material performance depends on more than the polymer name. Pigment, reinforcement, moisture, extrusion consistency, nozzle temperature, cooling, layer bonding and specimen orientation can all change the result. For that reason, the programme asks a practical question: how does this spool behave when tested through the same workflow as the rest of the database?",
            "Absolute agreement with an external laboratory is useful but is not the primary objective. The primary objective is that two materials tested months apart remain meaningfully comparable because the printer, specimen geometry, fixtures, equations and acceptance rules are controlled and documented.",
            "## Controlled variables",
            "The same operator, equipment family, measurement sequence and native calculation services are used wherever practical. Changes to a fixture, formula or reference constant are treated as methodology changes and must be recorded in revision history before mixed-version comparisons are presented without qualification.",
            "## Orientation is part of the result",
            "FFF parts are anisotropic. A specimen loaded mainly along deposited roads can behave very differently from one loaded across layer interfaces. The database therefore keeps tensile-strength and layer-adhesion-strength results separate rather than combining them into one generic strength number.",
            "## Repeatability before novelty",
            "A new material is not considered fully characterized merely because one specimen produced a plausible number. Repeated specimens are used to reveal print inconsistency, handling errors and natural material variation. A stable average with an understandable spread is more valuable than a single impressive peak.",
            "## Traceability",
            "Raw measurements remain distinct from calculated summaries. Native calculation services create verified material summaries, and website/reporting systems consume only the verified outputs. This separation reduces the risk that display logic silently changes engineering values."),

        S("printing", "3. Standard printing configuration",
            "How specimens are prepared so that results remain comparable across materials and time.",
            "## Printer and slicer control",
            "Specimens are produced on a known printer configuration using a controlled slicer profile. The objective is not to force every polymer into one temperature profile, but to keep geometry and structural settings stable while selecting sensible material-specific thermal settings.",
            "## Standard structural settings",
            "The standard test-print framework uses a 0.4 mm nozzle for unfilled materials and may use a 0.6 mm hardened nozzle for abrasive carbon-fibre or glass-fibre materials. For the historical in-house specimens, typical geometry settings are 0.20 mm layer height, two perimeters, two top layers, two bottom layers and zero percent infill. Any deviation that changes the effective section or failure mechanism must be documented. Do not apply this historical hollow-specimen recipe to the new Izod/Charpy coupons without their own recorded print settings.",
            "## Thermal settings",
            "Nozzle temperature, bed temperature, chamber conditions and cooling are selected to produce a reliable specimen for the tested material. They are held stable within a test batch. Temperature changes are not used casually to chase a better individual result after testing has begun, because that would reduce comparability.",
            "## Drying and moisture",
            "Moisture-sensitive materials can lose strength, produce voids or show inconsistent extrusion when wet. Drying status and storage history are therefore treated as relevant specimen metadata. A result from inadequately conditioned nylon, for example, may represent the wet print rather than the material's attainable performance.",
            "## Spool, colour and batch effects",
            "The result applies directly to the tested spool and conditions. Different colours, production batches or reinforcement percentages may behave differently even when sold under the same product family. The database identifies materials at product level and preserves batch-related purchasing information where available.",
            "## Print acceptance",
            "Specimens are visually checked for major defects, under-extrusion, severe warping, interrupted layers and obvious handling damage. Rejected prints are not silently included. Minor surface character that is representative of the material remains part of the real-world result.",
            "NOTE: Comparable does not mean identical thermal settings; it means controlled geometry, documented material settings and a repeatable decision process."),

        S("specimens", "4. Specimen design and orientation",
            "Geometry principles, specimen identification and the meaning of flat and upright printing.",
            "## Geometry objective",
            "The tensile specimen uses a narrowed gauge region so that failure is encouraged away from the grips. The impact and stiffness specimens are shaped for the corresponding fixtures. The designs are practical FFF specimens rather than direct copies of every detail in a formal standard.",
            "## Effective cross-section",
            "Because the tensile specimen is printed with shells and no infill, the apparent outer rectangle is not the same as the load-bearing polymer area. The native tensile calculation therefore uses an effective break-section area of 6.5016 mm2. This correction is essential; using the full bounding rectangle would systematically understate stress.",
            "## Flat orientation",
            "A flat tensile specimen is printed lying on the build plate. Its main load path follows deposited roads and perimeter structure. The resulting MPa value is published as Tensile Strength because it primarily represents strength within the printed plane.",
            "## Upright orientation",
            "An upright tensile specimen is printed so that the test load crosses layer interfaces. The resulting MPa value is published as Layer Adhesion Strength. This is often the more demanding orientation and is especially sensitive to temperature, cooling, moisture and warping.",
            "## Identification",
            "Each specimen group must remain associated with material, orientation and run. Mixing flat and upright specimens or combining specimens from different batches without traceability can invalidate the summary. The application stores measurement rows separately and calculates orientation-specific outputs.",
            "DIAGRAM: Flat specimen -> deposited roads mainly parallel to the load. Upright specimen -> layer interfaces mainly perpendicular to the load.",
            "## Failure location",
            "Tensile results are most interpretable when failure occurs in the narrowed test region. Grip failures, slipping or fractures at an unintended geometry transition should be reviewed before acceptance."),

        S("tensile", "5. Tensile and layer-adhesion testing",
            "Equipment, preparation, test sequence, calculations, failure modes and quality controls.",
            "## Equipment",
            "The tensile system is a purpose-built mechanical tester fitted with a force gauge capable of peak-hold measurement. The fixture applies increasing axial load while the gauge records the highest force reached before fracture or release.",
            "## Why a purpose-built specimen is used",
            "Early prototypes showed that generic printed shapes could fail near grips or transitions. The adopted specimen geometry focuses stress into a defined narrow region so that repeated tests break in a more consistent location. This improves comparison even though the geometry is not claimed as an accredited standard coupon.",
            "## Sample plan",
            "A complete tensile programme normally uses ten flat specimens and ten upright specimens. This provides enough repeated observations to calculate an average and meaningful spread while keeping the workload practical. Incomplete groups remain visible as incomplete and should not be interpreted with the same confidence as full groups.",
            "## Test preparation",
            "1. Confirm material identity, orientation and run. 2. Inspect the specimen for obvious defects. 3. Verify that grips and contact surfaces are clean. 4. Install the specimen symmetrically. 5. Zero or confirm the force gauge. 6. Enable peak hold before loading.",
            "## Loading sequence",
            "Load is increased steadily until the specimen fractures or the test is otherwise terminated. Sudden impacts, lateral bending and grip movement are avoided. The peak force in Newtons is recorded immediately with the correct specimen row.",
            "FORMULA: Tensile stress (MPa) = peak force (N) / effective cross-sectional area (mm2). Since 1 N/mm2 equals 1 MPa, no additional unit factor is required.",
            "FORMULA: Current effective cross-sectional area = 6.5016 mm2.",
            "## Flat-result interpretation",
            "The flat value describes the printed structure loaded primarily within the layer plane. High values can result from a strong polymer, good extrusion, effective perimeter alignment and reinforcement. A reinforced filament may increase stiffness or tensile strength without improving every other property.",
            "## Upright-result interpretation",
            "The upright value describes interlayer performance. It is influenced strongly by interlayer diffusion, cooling, chamber temperature, moisture and geometry stability. The ratio between upright and flat strength can be useful, but the two raw values should always remain available.",
            "## Failure review",
            "Acceptable failures normally occur in or near the gauge region. A specimen that slips, breaks in a grip, contains a major print defect or was installed incorrectly should be flagged for review. Excluding a result must be based on an observable test issue, not because the number is inconvenient.",
            "## Video reference",
            "The practical tensile-test demonstration is available at https://www.youtube.com/watch?v=kax8Ha_AGcQ. The video shows the homemade tester, specimen development, peak-force recording, flat/upright workflow and conversion to MPa.",
            "NOTE: Tensile Strength and Layer Adhesion Strength are separate engineering outputs. They must not be relabelled as interchangeable orientations in consumer-facing reports."),

        S("torsion", "5A. Torsion: peak torque and nominal shear stress",
            "Five Flat and five Upright specimens; direct torque, nominal MPa, statistics and radar reference.",
            "## What is measured",
            "The recorded input remains the highest twisting torque for each specimen, in N m (newton metres). Nominal shear stress in MPa is an additional calculated result for a solid circular printed specimen; it is not a direct stress measurement or the true local failure stress.",
            "## Specimen geometry and setting ownership",
            $"The documented specimen is printed solid with a circular measuring section. Settings Manager > General Settings > Torsion > Specimen diameter owns its global nominal diameter in mm; the built-in default is 6 mm. The configured diameter frozen for this generated document is {torsionDiameterMm.ToString("0.###", CultureInfo.InvariantCulture)} mm.",
            "Save Settings applies the saved diameter to all current derived torsion results, including existing readings. It does not change the raw torques and is not a historical per-specimen geometry snapshot. Generated website/PDF artifacts retain the diameter at generation; existing published files do not update until regenerated and published. Compare specimens only when the assumed diameter and physical setup are appropriate.",
            "## Sample plan and record ownership",
            "Each MaterialID has five Flat and five Upright slots. These are independently printed specimens; Flat and Upright describe printing orientation. The two sample groups remain separate for means, sample standard deviation, CV, count and confidence. A shared measurement date belongs to the material record. Unmeasured slots are blank, not zero; a recorded zero is a numeric sample.",
            "## Calculation contract",
            "FORMULA: Orientation mean = sum of available torque readings / number of numeric readings.",
            "FORMULA: Sample SD = sqrt(sum((torque - mean)^2) / (n - 1)); CV percent = sample SD / mean * 100.",
            "FORMULA: Nominal shear stress tau_nom (MPa) = 16 * 1000 * T (N m) / (pi * d (mm)^3).",
            "For a solid circular section, J = pi * d^4 / 32 and tau_nom = T * (d / 2) / J. Convert N m to N mm by multiplying by 1000; N/mm2 equals MPa. Example: 1.5 N m and d = 6 mm give 35.368 MPa. The cubic diameter term makes the assumption particularly important.",
            "At a common diameter, each numeric torque reading, orientation mean and sample SD are multiplied by the same positive factor 16000 / (pi * d^3). CV, sample count and confidence are unchanged. Missing values remain missing, measured zero remains zero, and Flat/Upright groups remain separate.",
            "An empty group has no mean. Sample SD needs at least two numeric readings. CV needs at least two readings and a nonzero mean; two measured zero readings have mean zero, sample SD zero and unavailable CV. Mean and sample SD retain N m units. Groups are never pooled across orientations or materials to invent specimen-level spread.",
            "## Confidence and comparison display",
            "The existing Tensile sample-count convention is retained: confidence is the numeric sample count capped at ten. A complete five-specimen torsion orientation displays five. This is a coverage indicator, not a confidence interval, accuracy claim or material-quality certification. Website bars show Flat and Upright means separately; the material detail exposes the saved raw readings, measurement date and statistics.",
            "## Provisional radar reference",
            "FORMULA: Torsion radar score = clamp(mean of available Flat/Upright means / 2 N m * 100, 0, 100).",
            "The versioned reference is 2 N m = 100 points; 1 N m = 50 points. Values above 2 N m retain their raw torque but their radar score is capped at 100. One measured orientation supplies its own mean; the other remains explicitly missing. No measured orientation means no score, rather than zero. The reference is provisional and may be revised explicitly when further measurements justify it. It is not recalculated from the current cohort maximum and does not denote instrument capacity, a standard grade or a physical limit. Torsion contributes 14% to Overall and remains separate from Consistency.",
            "## Physical protocol and limits",
            "The formula is the nominal maximum outer-surface shear stress from a linear-elastic circular-shaft model. Printed anisotropy, internal voids, plastic deformation and stress concentrations can violate its assumptions; solid print intent does not prove a homogeneous void-free section. The calculated MPa is a geometry-normalized comparison value, not true local failure stress, certified shear strength or a design allowable.",
            "Grips, clamping, loading rate, twist angle, conditioning and instrument calibration still require documentation; those remaining physical protocol details are not established by the diameter setting. No loading speed, failure criterion, equipment capacity or ISO/ASTM compliance is inferred here.",
            "NOTE: Compare results only within the same documented specimen and fixture setup. Neither peak torque nor nominal MPa establishes a universal material-strength ranking, torsional modulus, failure angle or design allowable."),

        FlexuralMethodologyContent.Chapter(),
        S("impact", "6. Legacy pendulum impact testing",
            "How the custom pendulum tester compares fracture and deformation energy across orientations.",
            "## Equipment concept",
            "The impact tester uses a pendulum hammer, a controlled starting position, a specimen fixture and an indicator that records remaining travel after impact. The difference between reference travel and post-impact travel is converted through the native calculation path into impact resistance.",
            "## Development and repeatability",
            "The fixture and locking arrangement were refined through multiple prototypes. More than seven hundred fractures during development and database production provided practical evidence about handling, repeatability and common failure modes. This history is important because custom equipment must earn trust through stable use and transparent limitations.",
            "## Specimen orientation",
            "Flat and upright impact specimens are tracked independently. Orientation changes crack path, layer-interface exposure and deformation behaviour. A material that is tough in one orientation may still separate readily between layers in the other.",
            "## Test sequence",
            "1. Confirm specimen identity and orientation. 2. Inspect the fixture and pointer. 3. Place and lock the specimen consistently. 4. Raise the hammer to the defined reference position. 5. Release without adding external force. 6. Record the indicated remaining angle or travel. 7. Note whether the specimen fractured, bent, delaminated or remained intact.",
            "FORMULA: Legacy Impact uses the saved no-sample rebound angle (default 105.411 degrees), available energy (default 2.743860924 J) and net area (default 48.1603 mm2). Fraction = 1 - (1 - cos(angle * (1 - percent / 100))) / (1 - cos(angle)), with degrees converted to radians. Result kJ/m2 = fraction * available J * 1000 / net area mm2. The maximum impact value is already area-normalized and must not be divided by area again. Direct Izod and Charpy readings are independent.",
            "## Non-fracture results",
            "Flexible materials may bend and allow the hammer to continue without a clean brittle fracture. This remains a meaningful response, but it should not be described as the same failure mode as a snapped rigid specimen. Notes about deformation and hammer travel are therefore important for TPU and other highly ductile materials.",
            "## Fracture-mode interpretation",
            "A brittle fracture suggests low energy absorption before crack propagation. A rough, stretched or partially hinged fracture may indicate greater plastic deformation. Reinforced materials can become stiffer while also becoming more notch-sensitive or orientation-sensitive; carbon fibre does not automatically mean superior impact resistance.",
            "## Error sources",
            "Potential errors include inconsistent starting angle, pointer friction, specimen movement, fixture wear, off-centre impact and transcription mistakes. Repeated specimens and periodic empty/reference checks help identify drift.",
            "## Video reference",
            "The impact-test demonstration is available at https://www.youtube.com/watch?v=ibjS_tWL6sg. It documents the pendulum concept, locking fixture, prototype iterations, statistical workflow and orientation effects."),

        S("izod", "6a. Izod impact testing",
            "Direct notched-specimen readings, separate from Charpy and legacy results.",
            "## Method and fixture",
            "The operator identifies the instrument's Izod method with ISO 180. The specimen is clamped at one end and the pendulum strikes its free portion, unlike Charpy's supported beam. The standard name alone does not establish conformity of the complete workflow.",
            "## Current specimen and instrument",
            "The operator's current specimens are printed flat, 80 x 10 x 4 mm, with a 2 mm notch. The remaining geometric section is 4 x 8 mm = 32 mm2. Nominal Izod hammer energy is 2.75 J, as reported by the operator. This is equipment context, not the score reference or proof of a valid measuring range.",
            "Print orientation is separate from how a specimen is mounted in the impact fixture. Do not infer infill, internal voids, notch radius, conditioning or instrument calibration from these dimensions. The historical hollow-specimen net area is not the new specimen's area. Record actual preparation and instrument configuration when comparing batches.",
            "## Test and data-entry sequence",
            "Identify the specimen, inspect the notch and clamp, and follow the instrument's Izod setup checks. Enter each displayed kJ/m2 result directly in Izod Measurements. Ten reading positions are available per material; incomplete sets retain their actual sample count. Do not convert from joules or divide by area again.",
            "Use NB for no break; it is not zero or an assumed maximum strength. Record partial fracture, bending or hammer drag in test notes and retain the original reading. A non-clean fracture must not be silently treated as a directly comparable clean-break result.",
            "## Standards context",
            "ISO 180 context: https://www.iso.org/standard/84394.html. Exact edition, specimen subtype, notch preparation and calibration remain unverified; no certified conformity is claimed."),

        S("charpy", "6b. Charpy impact testing",
            "Supported-specimen impact testing with separate direct kJ/m2 results.",
            "## Method and fixture",
            "The operator identifies the new instrument's Charpy method with ISO 179. Charpy uses a specimen supported at both ends and struck between the supports, rather than Izod's cantilever clamp. The non-instrumented method is described by ISO 179-1. Different support, notch and loading conditions can produce different values for the same printed material.",
            "## Current specimen and instrument",
            "The current Charpy specimens are also printed flat, 80 x 10 x 4 mm, with a 2 mm notch and a remaining geometric section of 4 x 8 mm = 32 mm2. Nominal Charpy hammer energy is 2 J, as reported by the operator. Follow the instrument's configured span, strike direction and notch placement; those detailed settings are not inferred from this summary.",
            "## Test and data-entry sequence",
            "Identify and inspect each specimen, check its seating and the instrument's Charpy configuration, then record each displayed kJ/m2 result directly in Charpy Measurements. Ten reading positions are available per material. The application does not apply the legacy angle formula or a second energy/area conversion to these values.",
            "NB means no break and is excluded from numerical mean, SD and CV rather than substituted with zero. Keep fracture observations and original readings; the nominal hammer energy does not justify reporting a no-break specimen as a measured maximum.",
            "## Standards context and comparability",
            "ISO 179-1: https://www.iso.org/standard/91071.html. This reference supplies method context, not confirmation that the instrument was operated to that particular edition. Exact span, notch radius, impact velocity, conditioning, print structure and calibration records remain necessary for a defensible conformity claim.",
            "Do not convert Charpy into Izod or compare either directly with legacy Flat/Upright values as if they were the same test. Compare materials within the same method and compatible preparation, print orientation, notch and instrument conditions."),

        S("direct-impact-statistics", "6c. Direct impact statistics and scores",
            "Separate method summaries and fixed-reference comparison scores.",
            "## Samples and variability",
            "Each method uses its valid numerical specimen readings. Blank, invalid, excluded and NB entries do not become zero; an actual numerical zero remains a measurement. The app reports mean, sample SD, CV%, sample count and its internal confidence indicator. Confidence is not a 95% statistical confidence interval or a calibration certificate.",
            "FORMULA: Mean = sum / n. Sample SD = sqrt(sum((value - mean)^2) / (n - 1)). CV% = sample SD / abs(mean) x 100. Sample SD needs at least two valid readings; CV is unavailable when the mean is zero.",
            "## Fixed comparison scores",
            "Policy impact-reference-v2-80-kjm2 uses 80 kJ/m2 = 100 points independently for Izod and Charpy. Score = mean / 80 x 100, capped at 100. Thus 40 kJ/m2 gives 50 points. A measured 120 kJ/m2 remains 120 in the raw/result data but gives 100 points on radar. This owner-approved comparison scale is not an ISO rating, material limit or hammer-energy limit; it does not change with filters or stronger peers.",
            "Overall is the weighted mean of available scores. Tensile, Stiffness, Consistency, Layer Adhesion, Torsion and estimated Flexural Modulus each contribute 14%. Izod and Charpy contribute 7% each. Shrinkage contributes 2%. Divide the weighted sum by the measured weight shown alongside Overall. Missing measurements have no weight. A measured zero retains its weight. Thermal and Legacy Impact do not contribute to Overall.",
            "The website keeps Legacy Impact at the bottom of Filament Database. Desktop and report radars express the mean of available corrected Flat/Upright results as a percentage of the matching rig maximum. Partial fracture, bending and hammer drag can consume energy without clean fracture, especially near the rig ceiling. These values must not be calibrated to match the new tests.",
            "The operator approved the 80 kJ/m2 references on 2026-09-29 after testing more materials. A later reference change must receive a new documented policy version; raw readings and historical published artifacts are preserved."),

        S("stiffness", "7. Stiffness testing",
            "Known-load deflection testing and conversion to an engineering stiffness value.",
            "## Measurement principle",
            "A specimen is supported over a known span and loaded with a known force. Deflection is measured through the tester's screw/indicator movement. Smaller deflection under the same geometry and load corresponds to higher calculated stiffness.",
            "## Current constants",
            "The native calculation uses 1.058774 mm movement per complete revolution, a 118.2 mm span, a 5.47 N load and a 34.679467 mm4 second moment of area. These constants belong to the current fixture and specimen geometry and must be revised together if the hardware or section changes.",
            "## Test sequence",
            "1. Inspect and identify the specimen. 2. Place it consistently on the supports. 3. Bring the measurement point into contact without preload beyond the defined zero. 4. Zero the indicator. 5. Apply the known weight/load. 6. Record complete turns and additional degrees. 7. Remove the load and check for obvious permanent set or seating error.",
            "FORMULA: Deflection (mm) = complete revolutions x 1.058774 + (degrees / 360) x 1.058774.",
            "FORMULA: For the current simply-supported central-load model, elastic modulus is derived from load, span, second moment of area and measured deflection. The application performs this conversion natively and reports MPa.",
            "## Elastic interpretation",
            "The calculation assumes that the specimen response is sufficiently close to the elastic beam model used by the fixture. Large permanent deformation, support slip or nonlinear response reduces the validity of a simple modulus interpretation and should be noted.",
            "## Repeatability",
            "The purchased tester and standardized placement provide practical repeatability, commonly around five percent in stable groups. This does not remove the need for repeated specimens; it defines the approximate scale at which small differences should be interpreted cautiously.",
            "## Stiffness is not strength",
            "A high stiffness value means the specimen resists bending. It does not prove that the material has high tensile strength, high impact resistance or good layer adhesion. Stiff but brittle materials and flexible but tough materials are both common.",
            "## Video reference",
            "The stiffness-test demonstration is available at https://www.youtube.com/watch?v=nv9PexjvFRw. It shows zero-load calibration, the known weight, turn/degree recording and conversion to MPa."),

        S("tpu-compression", "8. Flexible-material testing",
            "Printed-cylinder compression, timed recovery and the Shore A/D hardness procedure for flexible filaments.",
            "## Method identity and equipment",
            $"Method {FlexibleMaterialTestingService.CompressionMethodVersion} is named {FlexibleMaterialTestingService.CompressionMethodName}. It uses a SAUTER TVL manual compression stand and SAUTER FK 500 force gauge with a 500 N measurement range.",
            "## Specimen and orientation",
            "The nominal specimen is a 9 mm diameter x 10 mm initial-height cylinder with 100% rectilinear infill. It is printed on the flat circular base and compressed in the Z direction. Actual measured dimensions, print temperature, extrusion multiplier, other print settings, drying and environmental notes remain part of the saved specimen snapshot; unknown values remain blank.",
            "## Test sequence",
            "1. Bring the platen to first contact before noticeable compression and zero displacement. 2. Lower evenly over approximately 15 seconds to 20% of actual initial height (2.00 mm for exactly 10.00 mm). 3. Hold displacement fixed and start timing. 4. Record force separately at 10 seconds and 30 seconds. 5. Use the first compression of independent specimens for baseline comparison and label repeat cycles separately.",
            "## Primary and supporting results",
            "The primary result is Compression Force at 20% Strain - 30 s hold (N). Compression Force at 20% Strain - 10 s hold (N) is supporting detail. The 30-second point was chosen because force change had slowed during method development, reducing sensitivity to small timing error; this does not claim equilibrium.",
            "FORMULA: Force reduction from 10 s to 30 s (%) = (F10 - F30) / F10 x 100. This describes only that interval, not reduction from an unrecorded initial peak.",
            "## Statistics and range handling",
            "Report independent-specimen n, arithmetic mean, sample standard deviation using n-1, coefficient of variation and observed range for each hold time. Missing values are not zero, and ten specimens are not mandatory for every future test.",
            "## Limits and interpretation",
            "This is an in-house comparative method, not ASTM D575 or ISO 7743. ISO 7743 informed development, but the final geometry, manual approach, 20% target and timed readings are the 3DPIceland implementation. The result is compression resistance, not fracture strength, Shore hardness or Young's modulus. A higher force means greater resistance under this method, not automatically a better material.",
            "If 20% strain cannot be reached within the FK 500 range, record target not reached and factual force/displacement only. Never invent a 500 N target result. The former 400 N development caution was not a manufacturer limit or rejection criterion.",
            "## Apparent stress and force retention",
            "Compression force remains the raw reading in N. Apparent compressive stress divides this force by the specimen's original circular cross-sectional area and is reported in MPa. Website Flexible charts use stress rather than a separate force-in-N chart. Stress, force reduction, retention and recovery are separate measured responses; they do not modify the legacy Overall score.",
            "FORMULA: Apparent stress (MPa) = force (N) / original area (mm2), with original area = pi x diameter squared / 4. Force retention from 10 s to 30 s (%) = F30 / F10 x 100, for the same specimen, cycle and held displacement, with F10 greater than zero.",
            "## Recovery after unloading",
            "Recovery uses the compression specimen and its actual initial height H0. Zero the TVL displacement at first contact before loading, and retain that same zero throughout compression, unloading and the recovery measurement. Compress to 20% of initial height; for H0 = 10.00 mm the displacement is 2.00 mm. Record the actual compression hold time; the app's default for a new Recovery reading is 30 seconds and can be changed in Settings.",
            "Release the compression load fully, then allow the specimen to rest unloaded for the recorded interval. The owner's current workflow uses 60 seconds of rest. Bring the platen down only until it first touches the recovered specimen, without noticeably compressing it, and record the TVL contact offset from the original zero. Do not reset the TVL zero before this reading.",
            "FORMULA: Height after rest Hrest = H0 - TVL contact offset. Residual height loss (%) = (H0 - Hrest) / H0 x 100.",
            "For example, with H0 = 10.00 mm and a contact offset of 0.14 mm, the recovered height is 9.86 mm and residual height loss is 1.4%. This is an illustrative calculation, not an additional material result. The app accepts the contact offset and calculates height after rest, so the operator does not need to subtract manually.",
            "Keep compression percentage, loaded hold time, unloaded rest time, initial height and cycle with each reading. Residual height loss describes the specimen at that recorded rest time; it does not establish permanent deformation or equilibrium recovery. This short in-house procedure is not a standardized compression-set result.",
            "## Shore A and Shore D hardness",
            "The operator has separate Shore A and Shore D durometers. Each specimen is a printed square 50 x 50 mm and 8 mm thick. Allow the specimen to rest for 24 hours after printing before measuring. Record material, specimen identity, actual thickness and print settings with the readings; Shore coupons retain their own print snapshot.",
            "Measure at five distinct locations: four corner positions, each 10 mm in from both adjacent edges, and the centre. Using one corner as the origin, the locations in mm are (10,10), (40,10), (10,40), (40,40) and (25,25). At every location, wait 10 seconds before reading and save the five readings separately under the same specimen and scale.",
            "Keep Shore A and Shore D as separate result groups; do not convert or average the scales together. For each specimen and scale, the app calculates the arithmetic mean, sample standard deviation of its location readings and CV%. Website popups and reports identify these as within-specimen location statistics. Reading count is the number of valid saved readings, so an incomplete set is not silently presented as five readings.",
            "FORMULA: Location mean = sum / m. Sample SD = sqrt(sum((reading - mean)^2) / (m - 1)). CV% = sample SD / abs(mean) x 100. m = valid reading count.",
            "Sample SD needs at least two readings; CV is unavailable when the mean is zero. Across multiple independent specimens, the group mean is the mean of specimen means, with equal weight per specimen. Group SD and CV describe differences between those specimen means; they are separate from the location statistics. Five locations on one coupon give n = 1 independent specimen. Its location SD and CV are available, while between-specimen SD and CV need at least two specimens.",
            "This is the established 3DPIceland in-house Shore procedure; testing of additional materials is ongoing. It makes no ASTM or ISO conformity claim. Published hardness results come only from actual saved readings on the stated scale, dwell and thickness; this method description does not create results or retroactively assign conditions to historical readings.",
            "NOTE: The ten-specimen 64D validation round is unlinked evidence because its exact MaterialID is unknown. Its corrected second 30-second reading is 405 N; it must not be published as a named material result."),

        S("thermal-deflection", "9. Heat Deflection testing",
            "The governed fixture-specific thermal workflow, result endpoint, method traceability and interpretation boundaries.",
            "## Governed method",
            $"Every accepted result is tied to the immutable method version {ThermalDeflectionMethodContract.Version}. The method records one Celsius result per MaterialID and does not reinterpret historical values when a future method changes.",
            "## Specimen and fixture",
            "The specimen is 127 x 12.7 x 3.2 mm and printed flat. It rests across a 110 mm clear support span under a centered nominal 54 g M20 nut load, approximately 0.530 N. The central bolt does not add specimen load.",
            "## Heating and endpoint",
            "The fixture and specimen are heated in an oven from an ambient start near 25 degrees C. The observed heating ramp is non-linear. The governed endpoint is 2.00 mm mid-span deflection; elapsed time is not converted into a result temperature.",
            "## Temperature capture",
            "The recorded result is the nearby under-specimen BlueDOT probe-indicated fixture temperature beside the central assembly when the endpoint is reached. It is stored and published in degrees C. It is not an internal specimen-temperature measurement.",
            "## Sensor limitation",
            "The BlueDOT probe is identified by thermapen.co.uk and FCC ID 2A167 BlueDot. It has no user calibration option. The workflow must not invent calibration precision, uncertainty or specimen-core temperature from this reading.",
            "## Interpretation",
            "A higher result means the specimen reached the defined fixture deflection at a higher nearby probe temperature within this comparative 3DPIceland workflow. It is not ASTM D648, ISO 75 HDT, a certified material property or a substitute for application-specific thermal validation.",
            "NOTE: Missing Heat Deflection evidence is never inferred."),

        S("statistics", "10. Statistical processing",
            "Averages, standard deviation, coefficient of variation, coverage and outlier handling.",
            "## Arithmetic mean",
            "The arithmetic mean is the primary summary for a completed orientation/test group. It represents the centre of the repeated measurements and is suitable for direct ranking when sample coverage and spread are also considered.",
            "FORMULA: Mean = sum of accepted measurements / number of accepted measurements.",
            "## Standard deviation",
            "Standard deviation describes absolute spread in the same unit as the measurement. A larger standard deviation means individual specimens differed more strongly from the group average.",
            "## Coefficient of variation",
            "The coefficient of variation expresses standard deviation relative to the mean. It is useful when comparing consistency between properties with different magnitudes.",
            "FORMULA: CV percent = standard deviation / mean x 100.",
            "## Internal repeatability score",
            "FORMULA: Consistency score = 100 - average available Tensile Flat/Upright, Izod and Charpy CV percent - incomplete-sample penalty.",
            $"The {ConsistencyCalibrationService.ScaleName} uses these score bands: {ConsistencyCalibrationService.ScoreBandSummary}",
            "With complete ten-specimen sets, the score bands correspond approximately to average CV ranges of 0-10%, 10-15%, 15-20%, 20-30%, 30-40% and above 40%. The sample penalty means score and average CV are not always exact inverses.",
            "This is an internal comparative scale derived from the established 3DPIceland workflow. It is not an industry standard, an accredited uncertainty budget or proof of absolute instrument accuracy.",
            "## Coverage",
            "Coverage records how many expected measurements are present. A missing impact-flat value, tensile value or stiffness value can prevent a complete baseline or delta calculation. The platform therefore distinguishes absent data from a genuine zero.",
            "## Outliers",
            "A value is not removed merely because it is far from the average. Removal requires a test-specific reason such as grip slip, visible print failure, incorrect orientation, fixture error or transcription mistake. The original raw row should remain traceable whenever practical.",
            "## Rounding",
            "Calculations should retain adequate internal precision and round only for display. Early rounding can create small inconsistencies between database, report and website outputs.",
            "## Practical significance",
            "A numerical difference smaller than normal repeatability should not automatically be presented as a meaningful material advantage. Rankings are most useful when combined with spread, sample count and the intended application."),

        S("confidence", "11. Confidence and scoring",
            "How confidence indicators support, but do not replace, the underlying measurements.",
            "## Purpose",
            "Confidence communicates how complete and repeatable the available evidence is. It is not a subjective award for a preferred brand and it does not alter the measured MPa or impact value.",
            "## Inputs",
            "Confidence may consider sample count, coverage across required orientations, observed variability, availability of all core tests and whether verification gates pass. A fully populated, repeatable dataset deserves more confidence than a partial group with only a few specimens.",
            "## Star interpretation",
            "One star indicates very limited evidence or incomplete coverage. Two stars indicate early comparative data. Three stars indicate useful but not fully mature evidence. Four stars indicate strong coverage and acceptable repeatability. Five stars indicate the most complete and internally consistent evidence available under the current methodology.",
            "## Scoring boundaries",
            "Performance scores and recommendation logic are derived from verified material summaries. A composite score can help navigation, but it must never hide trade-offs. Strength, impact, stiffness, layer adhesion, consistency, cost and printability answer different questions.",
            "NOTE: Confidence measures confidence in the dataset, not certainty that every future spool or printed part will produce the same value."),

        S("data", "12. Data architecture and calculation governance",
            "How raw measurements become verified summaries, website payloads and reports.",
            "## SQLite source of truth",
            "The native SQLite database is the canonical operational source. Materials use canonical MaterialID values, and measurement rows remain associated with their material and run context.",
            "## Raw versus calculated data",
            "Raw measurements are stored independently from calculated summaries. Native calculation services convert force, angle and deflection inputs into engineering values. The Material Summary layer then assembles verified outputs for each material.",
            "## Verification Center",
            "Verification gates check that calculation engines, summary coverage, report payloads and website payloads agree with expected results. Publication should stop when required gates fail rather than exporting an attractive but unverified number.",
            "## Website pipeline",
            "The website consumes verified Material Summary data. It does not independently recalculate raw rows in browser JavaScript. This reduces duplicate formulas and keeps the native calculation engine as the engineering authority.",
            "## Reporting pipeline",
            "HTML and PDF reports use the same verified model. Documentation generation is separated from measurement calculation but follows the same release, verification and packaging discipline.",
            "DIAGRAM: Raw measurements -> Native calculation services -> Verified Material Summary -> Website, reports, analytics and recommendations.",
            "## Change control",
            "A change to a constant, formula, specimen area, fixture geometry or interpretation rule requires documentation, version updates and regression testing. Historic results should not be silently recomputed under a materially different methodology without clear migration records."),

        S("interpretation", "13. Interpreting published results",
            "Practical guidance for comparing materials without overstating what a ranking means.",
            "## Compare the property that matters",
            "For a loaded bracket, tensile and layer adhesion may matter. For a protective part, impact response may dominate. For a beam or fixture, stiffness can be more important than ultimate strength. No single property defines the best filament for every use.",
            "## Read both orientations",
            "A material with excellent flat tensile strength but weak upright adhesion may perform well in carefully oriented parts and poorly in geometry that loads across layers. Orientation-aware design remains necessary even when the material ranks highly.",
            "## Consider consistency",
            "Two materials with similar averages can differ in repeatability. The one with lower spread may be easier to design around, while the one with a slightly higher peak but large variability may require more process tuning.",
            "## Compare like with like",
            "Material-family averages and direct comparisons are most meaningful when print settings, nozzle class and test methodology are compatible. A reinforced high-temperature polymer should not be judged only against ordinary PLA without acknowledging cost, print difficulty and application.",
            "## Avoid datasheet substitution",
            "Manufacturer datasheets often use injection-moulded or standardized specimens. Those values describe a different production process and can be useful references, but they should not be expected to match the 3DPIceland printed-specimen workflow exactly."),

        S("limitations", "14. Known limitations and uncertainty",
            "Transparent boundaries of the equipment, samples, environment and interpretation.",
            "## Equipment class",
            "The tensile and legacy impact systems are custom or small-scale devices. The newer Izod/Charpy instrument has separate setup and calibration requirements. They do not provide the calibration traceability, environmental control, extensometry or automated acquisition of an accredited laboratory. Their value comes from consistent internal comparison and documented use.",
            "## Environmental conditions",
            "Room temperature and humidity are not equivalent to a fully controlled chamber. Moisture-sensitive polymers may change during storage, printing or testing. Results therefore represent the recorded practical conditions rather than every possible service environment.",
            "## Impact pointer and fixture sensitivity",
            "Impact readings can be influenced by pointer pivot tension, fastener adjustment and equipment temperature. A colder pointer can move less freely, and the fastener retaining the stop/pointer mechanism may require periodic adjustment. Free movement, reference position and fastener security should be checked before a session.",
            "## Tensile low-force floor",
            "Carriage and slide resistance create a practical low-force measurement floor, commonly around 7-8 N. Very weak specimens that separate near this level should be identified as near the fixture floor rather than interpreted as equally precise to higher-force failures. CV alone cannot detect or correct this systematic limitation.",
            "## Stiffness angular variation",
            "Repeated stiffness placement and reading can vary by roughly 10-15 degrees on the current fixture. Differences close to this range should be treated cautiously and should not be presented as decisive without repeat confirmation.",
            "## Thermal fixture and probe boundary",
            "Heat Deflection is a nearby BlueDOT probe-indicated fixture temperature at a defined 2.00 mm endpoint. The oven ramp is non-linear, the probe has no user calibration option and the result is not specimen-core temperature, ASTM D648 or ISO 75 HDT.",
            "## Strain and toughness detail",
            "Peak-force tensile testing does not provide a complete stress-strain curve, yield strain or elongation at break. Pendulum impact output does not capture every detail of crack initiation and ductile deformation. These methods provide comparative indices, not a complete constitutive model.",
            "## Geometry dependence",
            "Printed shells, zero infill, nozzle diameter and layer height define the specimen structure. A thick solid part, foamed print, different raster pattern or alternate nozzle may produce different behaviour.",
            "## Batch and colour variation",
            "One spool cannot prove that every spool sold under the same name is identical. Resin supply, pigment and reinforcement distribution can change. Repeated future batches are valuable for identifying product drift.",
            "## Flexible-material impact",
            "Materials that bend without clean fracture can exceed the simple assumptions of a brittle pendulum comparison. Their results should include deformation notes and should not be interpreted solely through a fracture-energy ranking.",
            "## Small differences",
            "Differences close to the normal CV or fixture repeatability may not be practically significant. Users should avoid declaring a winner based on tiny numerical separation without considering spread and sample count."),

        S("quality", "15. Quality assurance and operating checklist",
            "Minimum checks before, during and after a test series.",
            "## Before printing",
            "Confirm material identity, nozzle suitability, drying requirement, profile selection and specimen orientation. Verify that the intended specimen file and structural settings match the current methodology.",
            "## Before testing",
            "Inspect fixtures, zero the instrument, confirm reference positions, prepare the correct measurement screen and ensure the specimen label matches the selected material and run. Confirm that the impact pointer moves freely at the current room/equipment temperature, its retaining fastener is secure, the tensile carriage moves normally and the stiffness contact/angle reference returns consistently.",
            "## During testing",
            "Use a consistent loading/release action. Record the value immediately. Add a note when fracture mode, deformation, slip or equipment behaviour is unusual. Do not rely on memory to reconstruct measurements later.",
            "## After a group",
            "Review sample count, mean, standard deviation, CV and visible outliers. Confirm that every required orientation is present. Run verification before publication or delta/baseline analysis.",
            "## Periodic maintenance",
            "Inspect grips, pivots, pointers, supports and contact surfaces for wear. Recheck reference travel and known-load behaviour. A methodology can remain unchanged only while the equipment continues to represent the documented geometry and constants."),

        S("intelligence-handoffs", "16. Governed Engineering Intelligence handoffs",
            "How reports, whitepaper context and video planning reuse verified engineering interpretations without creating new calculation paths.",
            "## Shared source boundary",
            EngineeringIntelligenceHandoffService.GovernanceStatement,
            "Engineering reports may present advisor evidence, repeatability, price, inventory, manufacturer, peer-position and alternative context only after those interpretations have been produced by their existing services. The report renderer formats the supplied context; it does not own measurement or score calculations.",
            "## Whitepaper role",
            "This whitepaper documents the calculation boundary and interpretation rules. It does not embed live per-material rankings or turn an advisor interpretation into a new measured property.",
            "## Video-planning role",
            "When a recommendation is sent to Video Planner, its canonical MaterialID, existing engineering score axes and governed context travel with the idea. Editorial titles and hooks may be refined later, but the evidence statement remains traceable to the recommendation that created the idea.",
            "NOTE: Report, whitepaper and video-planning text must disclose unavailable evidence rather than infer missing values."),

        S("future", "17. Future improvements",
            "Planned directions that can increase traceability and measurement depth.",
            "Potential improvements include controlled environmental conditioning, calibrated reference specimens, automated force/angle/deflection logging, richer fracture-mode photography, batch-repeat studies and formal uncertainty budgets.",
            "Any future instrument upgrade should first run in parallel with the current method. Overlap testing can quantify systematic differences and determine whether historic and new results can share one ranking or require a methodology boundary.",
            "Additional properties such as creep, fatigue, abrasion and chemical resistance may eventually complement the current tensile, impact, stiffness and Heat Deflection framework. Each new property should have its own specimen, calculation, verification and limitation documentation."),

        S("references", "18. References and demonstrations",
            "Primary demonstrations and external context used by the programme.",
            "## Procedure demonstrations",
            "Tensile testing: https://www.youtube.com/watch?v=kax8Ha_AGcQ",
            "Impact testing: https://www.youtube.com/watch?v=ibjS_tWL6sg",
            "Stiffness testing: https://www.youtube.com/watch?v=nv9PexjvFRw",
            "## Standards context",
            "ISO and ASTM tensile, impact and flexural standards are useful context for terminology and laboratory practice. The 3DPIceland workflow is not represented as direct certification to those standards unless a future revision explicitly documents such compliance.",
            "## Manufacturer documentation",
            "Manufacturer datasheets are used as contextual references where appropriate, but website measurements are generated from the native 3DPIceland test workflow."),

        S("revision", "19. Revision history",
            "Controlled history of methodology and documentation changes.",
            "Version 1.0 - Initial full engineering whitepaper. Expanded equipment descriptions, specimen preparation, test procedures, calculations, statistics, confidence, architecture, limitations and operating controls.",
            "Platform v41.5 - Added governed Engineering Intelligence handoff documentation for canonical reports and video planning. No methodology constants or measurement calculations changed.",
            "Platform v41.6 - Calibrated repeatability interpretation to the internal 3DPIceland score scale and documented known impact-pointer, tensile low-force and stiffness-angle limitations. The established consistency-score formula and historic rankings were preserved.",
            "Platform v63.0.1 - Added the already governed v61 Heat Deflection fixture, endpoint, method-version and limitation contract to public methodology documentation. No measurement constant, stored result or score calculation changed.",
            "Platform v67.0.2 - Documented Recovery using unchanged TVL zero and the established Shore A/D procedure: 50 x 50 x 8 mm, 24 hours rest, five locations and 10 seconds per reading. Added within-specimen location statistics; stored raw readings and Overall are unchanged.",
            "Platform v71.0.1 (2026-12-05) - Added Torsion peak torque, five Flat plus five Upright specimens, independent sample statistics, click-through evidence and provisional fixed 2 N m radar reference. No physical protocol, geometry-normalized strength or standards compliance is inferred. The stable v1.0 PDF route is retained.",
            "2026-12-08 - Added nominal torsion shear stress for a solid round printed section using a global Settings Manager diameter (default 6 mm). Raw N m readings and the fixed 2 N m radar reference remain unchanged. Current derived results use the saved setting; generated artifacts freeze it. Nominal elastic-model MPa is not true local failure stress or certified strength. The stable v1.0 PDF route is retained.",
            "Platform v70.0.4 (2026-09-29) - Added separate Izod/Charpy method descriptions, specimen geometry, direct-input statistics, fixed 80 kJ/m2 score references and historical Impact separation to website methodology and this whitepaper. No measurement values or calculations changed; the stable v1.0 download filename is retained for existing links.",
            "2026-12-07 preview71.0.20: configured provisional post-peak analysis, last loading Final, paired retention/increase and explicit survival evaluated/indeterminate populations; FixtureVersion and ExtendedAnalysisVersion retained per snapshot. Confirmed maximum Strength remains independent of 3.5% reference strain. Internal ISO-inspired nominal method, not ISO-compliant certification; sparse points are not a continuous measured curve. Historical snapshots retained; physical validation pending.",
            "Future revisions must state the date, affected test, reason for change, whether constants changed and whether historic results were migrated or remain under an earlier methodology version.")
    };

    private static DocumentationSection S(string id, string title, string summary, params string[] details) =>
        new(id, title, summary, details);

    public byte[] RenderPdf(DocumentationDocument document)
    {
        var pages = BuildPages(document);
        var logoPath = Path.Combine(AppContext.BaseDirectory, "Assets", "3dp-iceland-labs-logo-pdf.jpg");
        if (!File.Exists(logoPath))
            logoPath = Path.Combine(AppContext.BaseDirectory, "3dp-iceland-labs-logo-pdf.jpg");
        var logoBytes = File.Exists(logoPath) ? File.ReadAllBytes(logoPath) : Array.Empty<byte>();

        var objects = new List<byte[]>
        {
            A("<< /Type /Catalog /Pages 2 0 R >>"), A("__PAGES__"),
            A("<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica >>"),
            A("<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica-Bold >>"),
            BuildImageObject(logoBytes, 801, 482)
        };
        var pageNumbers = new List<int>();
        for (var pageIndex = 0; pageIndex < pages.Count; pageIndex++)
        {
            var pageNo = objects.Count + 1;
            var contentNo = pageNo + 1;
            pageNumbers.Add(pageNo);
            objects.Add(A($"<< /Type /Page /Parent 2 0 R /MediaBox [0 0 612 792] /Resources << /Font << /F1 3 0 R /F2 4 0 R >> /XObject << /Im1 5 0 R >> >> /Contents {contentNo} 0 R >>"));
            var stream = BuildPageStream(pages[pageIndex], pageIndex + 1, pages.Count, document, logoBytes.Length > 0);
            var bytes = Encoding.ASCII.GetBytes(stream);
            objects.Add(A($"<< /Length {bytes.Length} >>\nstream\n{stream}\nendstream"));
        }
        objects[1] = A($"<< /Type /Pages /Kids [{string.Join(" ", pageNumbers.Select(x => x + " 0 R"))}] /Count {pageNumbers.Count} >>");
        using var output = new MemoryStream();
        var offsets = new List<long> { 0 };
        Write(output, "%PDF-1.4\n% 3DPIceland Documentation Engine\n");
        for (var i = 0; i < objects.Count; i++)
        {
            offsets.Add(output.Position); Write(output, $"{i + 1} 0 obj\n"); output.Write(objects[i]); Write(output, "\nendobj\n");
        }
        var xref = output.Position;
        Write(output, $"xref\n0 {objects.Count + 1}\n0000000000 65535 f \n");
        foreach (var offset in offsets.Skip(1)) Write(output, $"{offset:0000000000} 00000 n \n");
        Write(output, $"trailer\n<< /Size {objects.Count + 1} /Root 1 0 R >>\nstartxref\n{xref}\n%%EOF\n");
        return output.ToArray();
    }

    private sealed record PdfLine(string Text, int Size = 10, bool Bold = false, int SpaceAfter = 5, int Indent = 0);
    private sealed record PdfPage(string Kind, IReadOnlyList<PdfLine> Lines, string Title = "");

    private static List<PdfPage> BuildPages(DocumentationDocument document)
    {
        var pages = new List<PdfPage>
        {
            new("cover", Array.Empty<PdfLine>()),
            new("toc", document.Sections.Where(x => x.VisibleInWhitepaper)
                .Select(x => new PdfLine(x.Title, 10, false, 7)).ToList(), "Contents"),
            new("matrix", Array.Empty<PdfLine>(), "Engineering test matrix"),
            new("diagram", Array.Empty<PdfLine>(), "Verified publication architecture"),
            new("graph", Array.Empty<PdfLine>(), "Interpreting repeatability and confidence")
        };

        foreach (var section in document.Sections.Where(x => x.VisibleInWhitepaper))
        {
            var current = NewChapterPage(section.Title, section.Summary);
            pages.Add(new PdfPage("content", current, section.Title));
            var yUsed = EstimateHeight(current);
            foreach (var raw in section.Details)
            {
                foreach (var line in FormatDetail(raw))
                {
                    var height = line.Size + line.SpaceAfter + 3;
                    if (yUsed + height > 575)
                    {
                        current = NewContinuationPage(section.Title);
                        pages.Add(new PdfPage("content", current, section.Title));
                        yUsed = EstimateHeight(current);
                    }
                    current.Add(line);
                    yUsed += height;
                }
            }
        }
        var flexuralLastPage = pages.FindLastIndex(page => page.Title == "5B. Manual and extended flexural testing");
        if (flexuralLastPage >= 0)
            pages.Insert(flexuralLastPage + 1, new PdfPage("flexural-schematic", Array.Empty<PdfLine>(), "Extended flexural test - schematic"));
        return pages;
    }

    private static List<PdfLine> NewChapterPage(string title, string summary) => new()
    {
        new(title, 19, true, 13), new(summary, 11, false, 17)
    };

    private static List<PdfLine> NewContinuationPage(string title) => new()
    {
        new(title + " (continued)", 15, true, 14)
    };

    private static int EstimateHeight(IEnumerable<PdfLine> lines) => lines.Sum(x => x.Size + x.SpaceAfter + 3);

    private static IEnumerable<PdfLine> FormatDetail(string raw)
    {
        if (raw.StartsWith("## "))
        {
            yield return new PdfLine(raw[3..], 13, true, 9);
            yield break;
        }
        var prefix = "";
        var bold = false;
        var indent = 0;
        var size = 10;
        var space = 8;
        if (raw.StartsWith("FORMULA: ")) { prefix = "Formula: "; raw = raw[9..]; bold = true; indent = 12; }
        else if (raw.StartsWith("NOTE: ")) { prefix = "Engineering note: "; raw = raw[6..]; bold = true; indent = 12; }
        else if (raw.StartsWith("DIAGRAM: ")) { prefix = "Data flow: "; raw = raw[9..]; bold = true; indent = 12; }
        var wrapped = Wrap(prefix + raw, indent > 0 ? 81 : 89).ToList();
        for (var i = 0; i < wrapped.Count; i++)
            yield return new PdfLine(wrapped[i], size, bold && i == 0, i == wrapped.Count - 1 ? space + (indent > 0 ? 10 : 0) : 3, indent);
    }

    private static IEnumerable<string> Wrap(string text, int width)
    {
        var words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var line = new StringBuilder();
        foreach (var word in words)
        {
            if (line.Length > 0 && line.Length + word.Length + 1 > width)
            {
                yield return line.ToString(); line.Clear();
            }
            if (line.Length > 0) line.Append(' ');
            line.Append(word);
        }
        if (line.Length > 0) yield return line.ToString();
    }

    private static string BuildPageStream(PdfPage page, int pageNumber, int pageCount, DocumentationDocument document, bool hasLogo)
    {
        return page.Kind switch
        {
            "cover" => BuildCoverStream(document, pageNumber, pageCount, hasLogo),
            "toc" => BuildTocStream(page, pageNumber, pageCount, document, hasLogo),
            "matrix" => BuildMatrixStream(pageNumber, pageCount, document, hasLogo),
            "diagram" => BuildDiagramStream(pageNumber, pageCount, document, hasLogo),
            "graph" => BuildGraphStream(pageNumber, pageCount, document, hasLogo),
            "flexural-schematic" => BuildFlexuralSchematicStream(pageNumber, pageCount, document, hasLogo),
            _ => BuildContentStream(page, pageNumber, pageCount, document, hasLogo)
        };
    }

    private static string BuildFlexuralSchematicStream(int pageNumber, int pageCount, DocumentationDocument document, bool hasLogo)
    {
        var sb = NewStandardPage("Extended flexural test - schematic", pageNumber, pageCount, document, hasLogo);
        Text(sb, "SCHEMATIC ONLY - NOT MEASURED PRODUCTION DATA", 58, 675, 12, true, 0.05, 0.39, 0.82);
        Text(sb, "Independent reference, maximum-force and fracture observations", 58, 650, 10, false, 0.16, 0.18, 0.21);
        sb.AppendLine("0.25 0.29 0.33 RG 1 w 68 270 m 540 270 l S 68 270 m 68 590 l S");
        Text(sb, "Force (N)", 72, 605, 11, true, 0.16, 0.18, 0.21);
        Text(sb, "Displacement (mm)", 380, 245, 11, true, 0.16, 0.18, 0.21);
        sb.AppendLine("0.05 0.39 0.82 RG 2 w 72 280 m 110 310 l 160 350 l 300 455 l 405 510 l 500 475 l S");
        sb.AppendLine("0.65 0.2 0.2 RG [4 4] 0 d 500 475 m 500 315 l S [] 0 d");
        foreach (var (x, y, label) in new[] { (110, 310, "1"), (160, 350, "2"), (300, 455, "3"), (405, 510, "4"), (500, 475, "5") })
        {
            sb.AppendLine($"0.05 0.39 0.82 rg {x - 3} {y - 3} 6 6 re f");
            Text(sb, label, x - 3, y + 12, 12, true, 0.05, 0.39, 0.82);
        }
        var legends = new[] { "1  D1 / F1: first modulus observation", "2  D2 / F2: second modulus observation",
            "3  Ref D / Ref F: approximately 3.5% strain reference", "4  Max D / Max F: completed-test maximum; no checkbox",
            "5  Break D / Break F: displacement and force just BEFORE fracture" };
        for (var i = 0; i < legends.Length; i++) Text(sb, legends[i], 64, 210 - i * 21, 10, false, 0.16, 0.18, 0.21);
        Text(sb, "Illustrative shape only. Record the actual completed-test maximum position and force.", 64, 91, 10, true, 0.16, 0.18, 0.21);
        Footer(sb, pageNumber, pageCount, document);
        return sb.ToString();
    }

    private static string BuildCoverStream(DocumentationDocument document, int pageNumber, int pageCount, bool hasLogo)
    {
        var sb = new StringBuilder();
        sb.AppendLine("1 1 1 rg 0 0 612 792 re f");
        sb.AppendLine("0.95 0.97 0.99 rg 0 0 612 205 re f");
        sb.AppendLine("0.05 0.39 0.82 rg 0 202 612 5 re f");
        if (hasLogo) sb.AppendLine("q 300 0 0 180 156 548 cm /Im1 Do Q");
        Text(sb, "ENGINEERING WHITEPAPER", 46, 477, 12, true, 0.05, 0.39, 0.82);
        Text(sb, "Mechanical Testing Methodology", 46, 432, 27, true, 0.10, 0.12, 0.15);
        Text(sb, "Comparative testing of FFF filament specimens", 46, 397, 14, false, 0.25, 0.29, 0.33);
        Text(sb, "Tensile  |  Layer adhesion  |  Torsion  |  Izod  |  Charpy  |  Legacy Impact  |  Stiffness", 46, 368, 10, false, 0.25, 0.29, 0.33);
        Text(sb, "Flexural - independent reference, maximum force and fracture", 46, 346, 10, false, 0.25, 0.29, 0.33);
        Text(sb, "Version " + document.Version, 46, 158, 13, true, 0.10, 0.12, 0.15);
        Text(sb, "Platform implementation: " + BuildInfo.ShortLabel, 46, 135, 10, false, 0.25, 0.29, 0.33);
        Text(sb, "Generated " + document.GeneratedAt.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture), 46, 116, 10, false, 0.25, 0.29, 0.33);
        Text(sb, "3DPIceland Labs", 46, 78, 13, true, 0.05, 0.39, 0.82);
        Text(sb, "Comparative engineering - transparent methods - verified publication", 46, 57, 9, false, 0.25, 0.29, 0.33);
        Footer(sb, pageNumber, pageCount, document);
        return sb.ToString();
    }

    private static string BuildTocStream(PdfPage page, int pageNumber, int pageCount, DocumentationDocument document, bool hasLogo)
    {
        var sb = NewStandardPage(page.Title, pageNumber, pageCount, document, hasLogo);
        var y = 682;
        var index = 1;
        foreach (var line in page.Lines)
        {
            Text(sb, index.ToString("00", CultureInfo.InvariantCulture), 48, y, 9, true, 0.05, 0.39, 0.82);
            Text(sb, line.Text, 78, y, 10, false, 0.12, 0.14, 0.17);
            sb.AppendLine($"0.84 0.87 0.90 RG 48 {y - 7} m 564 {y - 7} l S");
            y -= 27;
            index++;
        }
        Footer(sb, pageNumber, pageCount, document);
        return sb.ToString();
    }

    private static string BuildContentStream(PdfPage page, int pageNumber, int pageCount, DocumentationDocument document, bool hasLogo)
    {
        var sb = NewStandardPage(page.Title, pageNumber, pageCount, document, hasLogo);
        var y = 682;
        foreach (var line in page.Lines)
        {
            if (line.Indent > 0)
            {
                sb.AppendLine($"0.94 0.97 1.00 rg 48 {y - 4} 516 {line.Size + 6} re f");
                sb.AppendLine($"0.05 0.39 0.82 rg 48 {y - 4} 3 {line.Size + 6} re f");
            }
            var c = line.Size >= 13 ? (0.10, 0.12, 0.15) : (0.16, 0.18, 0.21);
            Text(sb, line.Text, 52 + line.Indent, y, line.Size, line.Bold, c.Item1, c.Item2, c.Item3);
            y -= line.Size + line.SpaceAfter + 3;
        }
        Footer(sb, pageNumber, pageCount, document);
        return sb.ToString();
    }

    private static string BuildMatrixStream(int pageNumber, int pageCount, DocumentationDocument document, bool hasLogo)
    {
        var sb = NewStandardPage("Engineering test matrix", pageNumber, pageCount, document, hasLogo);
        Text(sb, "The programme separates properties, orientations, inputs and verified outputs.", 48, 680, 10, false, 0.25, 0.29, 0.33);
        var xs = new[] { 48, 152, 272, 386, 564 };
        var yTop = 638;
        var rowH = 38;
        sb.AppendLine($"0.09 0.16 0.24 rg 48 {yTop} 516 34 re f");
        var headers = new[] { "Test", "Primary input", "Orientation", "Published output" };
        for (var i = 0; i < headers.Length; i++) Text(sb, headers[i], xs[i] + 8, yTop + 12, 9, true, 1, 1, 1);
        var rows = new[]
        {
            new[] { "Tensile", "Peak force (N)", "Flat", "Tensile strength (MPa)" },
            new[] { "Tensile", "Peak force (N)", "Upright", "Layer adhesion (MPa)" },
            new[] { "Torsion", "Peak torque (N m)", "5 Flat / 5 Upright", "Torque + nominal MPa" },
            new[] { "Flexural", "Force + deflection", "5 / one orientation", "Reference, max, fracture" },
            new[] { "Legacy Impact", "Pendulum return (%)", "Flat / upright", "Historical kJ/m2" },
            new[] { "Izod", "Direct kJ/m2", "Printed flat", "Izod mean, SD, CV" },
            new[] { "Charpy", "Direct kJ/m2", "Printed flat", "Charpy mean, SD, CV" },
            new[] { "Stiffness", "Revolutions + angle", "Beam fixture", "Stiffness index (MPa)" },
            new[] { "Compression", "Timed force (N)", "Printed cylinder", "Stress, reduction, retention" },
            new[] { "Recovery", "TVL contact offset", "After unloaded rest", "Residual height loss (%)" },
            new[] { "Shore", "A / D; 10 s", "50 x 50 x 8 mm", "Mean; location SD / CV" },
            new[] { "Heat Deflection", "Probe temperature", "Heated beam fixture", "Fixture temperature (C)" },
            new[] { "Statistics", "Verified sample set", "Per test/orientation", "Mean, SD, CV, confidence" }
        };
        for (var r = 0; r < rows.Length; r++)
        {
            var y = yTop - (r + 1) * rowH;
            if (r % 2 == 0) sb.AppendLine($"0.96 0.97 0.98 rg 48 {y} 516 {rowH} re f");
            for (var c = 0; c < 4; c++)
            {
                foreach (var (part, k) in Wrap(rows[r][c], c == 3 ? 24 : 18).Select((v, k) => (v, k)))
                    Text(sb, part, xs[c] + 8, y + 27 - k * 13, 9, c == 0, 0.15, 0.17, 0.20);
            }
        }
        for (var i = 0; i < xs.Length; i++) sb.AppendLine($"0.72 0.76 0.80 RG {xs[i]} {yTop - rows.Length * rowH} m {xs[i]} {yTop + 34} l S");
        for (var r = 0; r <= rows.Length; r++) { var y = yTop - r * rowH; sb.AppendLine($"0.72 0.76 0.80 RG 48 {y} m 564 {y} l S"); }
        sb.AppendLine($"0.72 0.76 0.80 RG 48 {yTop + 34} m 564 {yTop + 34} l S");
        var publicationY = Math.Min(144, yTop - rows.Length * rowH - 30);
        Text(sb, "Publication rule", 48, publicationY, 13, true, 0.10, 0.12, 0.15);
        Text(sb, "Published results use verified saved evidence; planned tests have no inferred results.", 48, publicationY - 20, 10, false, 0.20, 0.23, 0.27);
        Footer(sb, pageNumber, pageCount, document);
        return sb.ToString();
    }

    private static string BuildDiagramStream(int pageNumber, int pageCount, DocumentationDocument document, bool hasLogo)
    {
        var sb = NewStandardPage("Verified publication architecture", pageNumber, pageCount, document, hasLogo);
        Text(sb, "One calculation authority feeds every published surface.", 48, 680, 10, false, 0.25, 0.29, 0.33);
        Box(sb, 58, 548, 130, 74, "SQLite", "Raw measurements");
        Box(sb, 240, 548, 132, 74, "Native services", "Calculation engines");
        Box(sb, 424, 548, 130, 74, "Verification", "Material Summary");
        Arrow(sb, 188, 585, 240, 585); Arrow(sb, 372, 585, 424, 585);
        Box(sb, 58, 372, 130, 74, "Website", "Interactive database");
        Box(sb, 240, 372, 132, 74, "Reports", "HTML and PDF");
        Box(sb, 424, 372, 130, 74, "Documentation", "Whitepaper");
        Arrow(sb, 489, 548, 123, 446); Arrow(sb, 489, 548, 306, 446); Arrow(sb, 489, 548, 489, 446);
        Text(sb, "Architecture control", 48, 286, 13, true, 0.10, 0.12, 0.15);
        var notes = new[]
        {
            "SQLite remains the Single Source of Truth.",
            "Display layers do not independently recalculate engineering values.",
            "Verification Center gates publication before export.",
            "Methodology changes are versioned and documented."
        };
        var y = 258;
        foreach (var note in notes) { Text(sb, "- " + note, 58, y, 10, false, 0.18, 0.21, 0.24); y -= 25; }
        Footer(sb, pageNumber, pageCount, document);
        return sb.ToString();
    }

    private static string BuildGraphStream(int pageNumber, int pageCount, DocumentationDocument document, bool hasLogo)
    {
        var sb = NewStandardPage("Interpreting repeatability and confidence", pageNumber, pageCount, document, hasLogo);
        Text(sb, "3DPIceland internal consistency-score bands - not an industry standard.", 48, 680, 10, false, 0.25, 0.29, 0.33);
        var labels = new[] { "Excellent", "Very good", "Good", "Moderate", "Low", "Very low" };
        var ranges = new[] { "90-100", "85-89.9", "80-84.9", "70-79.9", "60-69.9", "Below 60" };
        var widths = new[] { 360, 340, 320, 280, 240, 160 };
        var y0 = 600;
        for (var i = 0; i < labels.Length; i++)
        {
            var y = y0 - i * 58;
            Text(sb, labels[i], 48, y + 16, 10, true, 0.15, 0.17, 0.20);
            sb.AppendLine($"0.91 0.93 0.95 rg 158 {y} 380 38 re f");
            var w = widths[i];
            sb.AppendLine($"0.05 0.39 0.82 rg 158 {y} {w} 38 re f");
            Text(sb, ranges[i] + " score", 166 + w, y + 13, 10, true, 0.12, 0.14, 0.17);
        }
        Text(sb, "Interpretation", 48, 218, 13, true, 0.10, 0.12, 0.15);
        Text(sb, "Consistency = 100 - mean Tensile/Izod/Charpy CV% - sample penalty.", 48, 192, 10, false, 0.20, 0.23, 0.27);
        Text(sb, "Read scores with sample count, fixture limits, orientation and fracture notes.", 48, 171, 10, false, 0.20, 0.23, 0.27);
        Footer(sb, pageNumber, pageCount, document);
        return sb.ToString();
    }

    private static StringBuilder NewStandardPage(string title, int pageNumber, int pageCount, DocumentationDocument document, bool hasLogo)
    {
        var sb = new StringBuilder();
        sb.AppendLine("1 1 1 rg 0 0 612 792 re f");
        sb.AppendLine("0.96 0.97 0.98 rg 0 728 612 64 re f");
        sb.AppendLine("0.05 0.39 0.82 rg 0 725 612 3 re f");
        if (hasLogo) sb.AppendLine("q 74 0 0 44 46 740 cm /Im1 Do Q");
        Text(sb, title, 136, 754, 12, true, 0.10, 0.12, 0.15);
        Text(sb, "3DPIceland Labs Engineering Whitepaper", 136, 738, 8, false, 0.32, 0.36, 0.40);
        return sb;
    }

    private static void Footer(StringBuilder sb, int pageNumber, int pageCount, DocumentationDocument document)
    {
        sb.AppendLine("0.78 0.81 0.84 RG 46 43 m 566 43 l S");
        Text(sb, "3DPIceland Labs - Mechanical Testing Methodology v" + document.Version, 46, 27, 8, false, 0.34, 0.38, 0.42);
        Text(sb, pageNumber + " / " + pageCount, 526, 27, 8, false, 0.34, 0.38, 0.42);
    }

    private static void Box(StringBuilder sb, int x, int y, int w, int h, string title, string subtitle)
    {
        sb.AppendLine($"0.96 0.98 1.00 rg {x} {y} {w} {h} re f");
        sb.AppendLine($"0.05 0.39 0.82 RG 1.5 w {x} {y} {w} {h} re S");
        Text(sb, title, x + 12, y + 45, 12, true, 0.08, 0.12, 0.18);
        Text(sb, subtitle, x + 12, y + 24, 8, false, 0.25, 0.29, 0.33);
    }

    private static void Arrow(StringBuilder sb, int x1, int y1, int x2, int y2)
    {
        sb.AppendLine($"0.05 0.39 0.82 RG 1.5 w {x1} {y1} m {x2} {y2} l S");
        sb.AppendLine($"0.05 0.39 0.82 rg {x2} {y2} m {x2 - 8} {y2 + 4} l {x2 - 8} {y2 - 4} l h f");
    }

    private static void Text(StringBuilder sb, string value, int x, int y, int size, bool bold, double r, double g, double b)
    {
        sb.AppendLine($"{r.ToString("0.00", CultureInfo.InvariantCulture)} {g.ToString("0.00", CultureInfo.InvariantCulture)} {b.ToString("0.00", CultureInfo.InvariantCulture)} rg");
        sb.AppendLine($"BT /{(bold ? "F2" : "F1")} {size} Tf {x} {y} Td ({Pdf(value)}) Tj ET");
    }

    private static byte[] BuildImageObject(byte[] jpeg, int width, int height)
    {
        if (jpeg.Length == 0) return A("<< /Length 0 >>\nstream\n\nendstream");
        var header = Encoding.ASCII.GetBytes($"<< /Type /XObject /Subtype /Image /Width {width} /Height {height} /ColorSpace /DeviceRGB /BitsPerComponent 8 /Filter /DCTDecode /Length {jpeg.Length} >>\nstream\n");
        var footer = Encoding.ASCII.GetBytes("\nendstream");
        var result = new byte[header.Length + jpeg.Length + footer.Length];
        Buffer.BlockCopy(header, 0, result, 0, header.Length);
        Buffer.BlockCopy(jpeg, 0, result, header.Length, jpeg.Length);
        Buffer.BlockCopy(footer, 0, result, header.Length + jpeg.Length, footer.Length);
        return result;
    }

    private static string Pdf(string value) => new string(value.Normalize(NormalizationForm.FormD)
        .Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark && c < 128).ToArray())
        .Replace("\\", "\\\\").Replace("(", "\\(").Replace(")", "\\)");

    private static byte[] A(string value) => Encoding.ASCII.GetBytes(value);
    private static void Write(Stream stream, string value) { var bytes = Encoding.ASCII.GetBytes(value); stream.Write(bytes); }
}
