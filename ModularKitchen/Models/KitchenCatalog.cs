namespace ModularKitchen.Models;

public record ModuleVariant(string Code, string Name, string Material);

public record CategoryRow(string Id, string Title, double HeightFraction, ModuleVariant[] Variants);

public static class KitchenCatalog
{
    public static readonly CategoryRow[] Rows =
    {
        new CategoryRow("AL", "ALACENA", 0.34, new[]
        {
            new ModuleVariant("AL01", "ROBLE NATURAL",   "wood-light"),
            new ModuleVariant("AL02", "LACA BLANCA",     "white"),
            new ModuleVariant("AL03", "LACA NEGRA",      "black"),
            new ModuleVariant("AL04", "NOGAL FUMÉ",      "wood-dark"),
            new ModuleVariant("AL05", "ABIERTO·LIBROS",  "open-shelf"),
            new ModuleVariant("AL06", "PERSIANA ALU",    "alu"),
            new ModuleVariant("AL07", "CAÑA TRENZADA",   "rattan"),
            new ModuleVariant("AL08", "VIDRIO REEDED",   "glass"),
            new ModuleVariant("AL09", "METAL NEGRO",     "metal-black"),
            new ModuleVariant("AL10", "LACA OLIVA",      "olive"),
            new ModuleVariant("AL11", "LACA BURDEOS",    "burgundy"),
            new ModuleVariant("AL12", "LACA AZUL TINTA", "ink-blue"),
        }),
        new CategoryRow("EB", "ENCIMERA·BASE", 0.44, new[]
        {
            new ModuleVariant("EB01", "MÁRMOL CALACATTA",   "marble"),
            new ModuleVariant("EB02", "CUARZO NEGRO",       "quartz-black"),
            new ModuleVariant("EB03", "ACERO INOX",         "steel"),
            new ModuleVariant("EB04", "HORMIGÓN PULIDO",    "concrete"),
            new ModuleVariant("EB05", "ROBLE MACIZO",       "wood-light"),
            new ModuleVariant("EB06", "TERRAZZO ITALIANO",  "terrazzo"),
            new ModuleVariant("EB07", "TRAVERTINO ROMA",    "travertine"),
            new ModuleVariant("EB08", "CERÁMICA NEGRA",     "ceramic-black"),
            new ModuleVariant("EB09", "GRANITO",            "granite"),
            new ModuleVariant("EB10", "NOGAL ÓLEO",         "wood-dark"),
            new ModuleVariant("EB11", "MÁRMOL VERDE",       "marble-green"),
            new ModuleVariant("EB12", "LACA TIERRA",        "terracotta"),
        }),
        new CategoryRow("ZS", "ZÓCALO·SUELO", 0.22, new[]
        {
            new ModuleVariant("ZS01", "PARQUET ESPIGA",  "parquet"),
            new ModuleVariant("ZS02", "MICROCEMENTO",    "concrete"),
            new ModuleVariant("ZS03", "TARIMA ROBLE",    "wood-light"),
            new ModuleVariant("ZS04", "BALDOSA HIDRO",   "tile"),
            new ModuleVariant("ZS05", "PIEDRA NATURAL",  "stone"),
            new ModuleVariant("ZS06", "TERRAZZO SUELO",  "terrazzo"),
            new ModuleVariant("ZS07", "GRES NEGRO",      "ceramic-black"),
            new ModuleVariant("ZS08", "LISTÓN NOGAL",    "wood-dark"),
            new ModuleVariant("ZS09", "MÁRMOL PULIDO",   "marble"),
        }),
    };

    public static int TotalCombinations =>
        Rows.Aggregate(1, (acc, r) => acc * r.Variants.Length);
}
