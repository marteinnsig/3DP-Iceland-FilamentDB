using System.Net;

namespace FilamentDbApp.Services.Website;

/// <summary>Reviewed primary-source reference prose; separate from saved app recommendations and test results.</summary>
public static class BaseMaterialReferenceContent
{
    private static readonly IReadOnlyDictionary<string, string> FullNames = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        ["POM"] = "Polyoxymethylene (acetal)",
        ["PVA"] = "Polyvinyl alcohol",
        ["PC/ABS"] = "Polycarbonate / acrylonitrile butadiene styrene",
        ["PES"] = "Polyethersulfone (PESU)",
        ["PSU"] = "Polysulfone",
        ["PPS"] = "Polyphenylene sulfide",
        ["PPSU"] = "Polyphenylsulfone",
        ["PEKK"] = "Polyetherketoneketone",
        ["PLA"] = "Polylactic acid",
        ["PETG"] = "Polyethylene terephthalate, glycol-modified",
        ["PET"] = "Polyethylene terephthalate",
        ["PCTG"] = "Polycyclohexylenedimethylene terephthalate, glycol-modified",
        ["PVB"] = "Polyvinyl butyral",
        ["ABS"] = "Acrylonitrile butadiene styrene",
        ["ASA"] = "Acrylonitrile styrene acrylate",
        ["HIPS"] = "High-impact polystyrene",
        ["PC"] = "Polycarbonate",
        ["PC/PBT"] = "Polycarbonate / polybutylene terephthalate",
        ["PMMA"] = "Polymethyl methacrylate",
        ["PP"] = "Polypropylene",
        ["PA6"] = "Polyamide 6 (Nylon 6)",
        ["PA11"] = "Polyamide 11 (Nylon 11)",
        ["PA12"] = "Polyamide 12 (Nylon 12)",
        ["TPU"] = "Thermoplastic polyurethane",
        ["TPE"] = "Thermoplastic elastomer",
        ["PEBA"] = "Polyether block amide",
        ["PEEK"] = "Polyether ether ketone",
        ["PEI"] = "Polyetherimide",
    };

    public static string FullName(string name) => FullNames.GetValueOrDefault(name.Trim(), string.Empty);

    private static readonly IReadOnlyDictionary<string, (string Description, string Url)> References =
        new Dictionary<string, (string, string)>(StringComparer.OrdinalIgnoreCase)
        {
            ["POM"] = ("Rigid engineering thermoplastic with sliding properties, wear resistance and low moisture absorption.", "https://www.ensingerplastics.com/en-us/thermoplastic-materials/pom-acetal"),
            ["PVA"] = ("Water-soluble material used mainly for removable supports; dry storage is important.", "https://help.prusa3d.com/article/water-soluble-bvoh-pva_167012"),
            ["PC/ABS"] = ("Engineering polymer blend combining toughness and heat resistance with a good surface finish.", "https://polymaker.com/product/polymaker-pc-abs"),
            ["PES"] = ("High-performance sulfone thermoplastic used for thermal stability and demanding electrical or mechanical applications.", "https://plastics-rubber.basf.com/global/en/performance_polymers/products/ultrason/ultrason_electronics_and_electrics"),
            ["PSU"] = ("Transparent engineering sulfone thermoplastic offering heat resistance and dimensional stability.", "https://plastics-rubber.basf.com/global/en/performance_polymers/products/ultrason/ultrason_household_and_catering"),
            ["PPS"] = ("High-performance polymer valued for chemical resistance and thermal and mechanical properties.", "https://www.3dxtech.com/products/thermax-pps"),
            ["PPSU"] = ("High-performance sulfone thermoplastic used where thermal, chemical and dimensional stability matter.", "https://plastics-rubber.basf.com/global/en/performance_polymers/products/ultrason/ultrason_electronics_and_electrics"),
            ["PEKK"] = ("High-performance thermoplastic with mechanical, thermal and chemical resistance; suitable grades support filament extrusion printing.", "https://www.arkema.com/global/en/markets-solutions/3d-printing/filament-extrusion/"),
            ["PLA"] = ("Easy-printing polyester for detailed models and prototypes; heat resistance is limited.", "https://help.prusa3d.com/article/pla_2062"),
            ["PETG"] = ("Tough copolyester used for functional parts, with relatively accessible printing conditions.", "https://help.prusa3d.com/article/petg_2059"),
            ["PET"] = ("Polyester; distinguish this base polymer from glycol-modified PETG and filled PET products.", "https://help.prusa3d.com/article/petg_2059"),
            ["PCTG"] = ("Copolyester offering toughness and clarity, with low printing shrinkage.", "https://fiberlogy.com/en/filaments/pctg-en/pctg-pctg-en/"),
            ["PVB"] = ("Material for design objects and translucent prints; suitable products can be smoothed using isopropyl alcohol.", "https://help.prusa3d.com/article/pvb_196708"),
            ["ABS"] = ("Tough engineering plastic used for functional parts; warping needs careful thermal control.", "https://help.prusa3d.com/article/abs_2058"),
            ["ASA"] = ("Weather- and UV-resistant engineering plastic often used outdoors; enclosure helps manage warping.", "https://help.prusa3d.com/article/asa_1809"),
            ["HIPS"] = ("Polystyrene used for models and soluble support structures.", "https://help.prusa3d.com/article/hips_167118"),
            ["PC"] = ("Tough, heat-resistant engineering plastic with demanding printing and moisture-control requirements.", "https://help.prusa3d.com/article/polycarbonate-pc_165812"),
            ["PC/PBT"] = ("Polycarbonate/polybutylene terephthalate blend used for heat resistance, chemical resistance and low-temperature toughness; properties depend on grade.", "https://polymaker.com/wp-content/uploads/TDS_Polymaker_PC-PBT_V5.5_2025-12-10_EN.pdf"),
            ["PMMA"] = ("Acrylic thermoplastic, also known as plexiglass, available as printing filament.", "https://www.pushplastic.com/products/pmma-filament-1-75mm-1kg?variant=44437789245601"),
            ["PP"] = ("Lightweight, chemically resistant plastic; bed adhesion and warping can be challenging.", "https://help.prusa3d.com/article/polypropylene-pp_167126"),
            ["PA6"] = ("A nylon subtype used for durable functional parts. Moisture control is important; keep nylon subtypes and filled grades distinct.", "https://help.prusa3d.com/article/polyamide-nylon_167188"),
            ["PA11"] = ("A nylon subtype used for durable functional parts. Moisture control is important; keep nylon subtypes and filled grades distinct.", "https://help.prusa3d.com/article/polyamide-nylon_167188"),
            ["PA12"] = ("A nylon subtype used for durable functional parts. Moisture control is important; keep nylon subtypes and filled grades distinct.", "https://help.prusa3d.com/article/polyamide-nylon_167188"),
            ["TPU"] = ("Flexible elastomer family; hardness and formulation strongly affect feeding, printing and final behaviour.", "https://help.prusa3d.com/article/flexible-materials_2057"),
            ["TPE"] = ("Flexible elastomer family; hardness and formulation strongly affect feeding, printing and final behaviour.", "https://help.prusa3d.com/article/flexible-materials_2057"),
            ["PEBA"] = ("Flexible polyether block amide associated with elastic recovery and energy return.", "https://spectrumfilaments.com/en/filament/peba/"),
            ["PEEK"] = ("High-performance polymer with thermal and chemical resistance; requires suitable high-temperature equipment.", "https://www.3dxtech.com/products/thermax-peek-1?variant=43809002717237"),
            ["PEI"] = ("High-performance engineering thermoplastic requiring high-temperature printing equipment.", "https://help.prusa3d.com/article/pei-ultem_725809"),
        };

    public static string Render(string name)
    {
        if (!References.TryGetValue(name.Trim(), out var item))
            return "<p>Formulation-specific material. Consult the exact product manufacturer’s technical datasheet for properties and care instructions.</p>";
        return "<p>" + WebUtility.HtmlEncode(item.Description) + "</p><p><a href=\"" + WebUtility.HtmlEncode(item.Url) + "\" target=\"_blank\" rel=\"noopener noreferrer\">Material background · manufacturer reference</a></p>";
    }
}
