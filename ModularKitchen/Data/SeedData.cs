using Microsoft.EntityFrameworkCore;

namespace ModularKitchen.Data;

public static class SeedData
{
    public static async Task SeedAsync(AppDbContext db)
    {
        // Categories — idempotent by Slug
        var categoriesByslug = new Dictionary<string, Category>
        {
            ["cocina"]  = new Category { Name = "Cocina",  Slug = "cocina"  },
            ["bano"]    = new Category { Name = "Baño",    Slug = "bano"    },
            ["placard"] = new Category { Name = "Placard", Slug = "placard" },
            ["modular"] = new Category { Name = "Modular", Slug = "modular" },
        };
        foreach (var (slug, cat) in categoriesByslug)
        {
            var existing = await db.Categories.FirstOrDefaultAsync(c => c.Slug == slug);
            if (existing is null) db.Categories.Add(cat);
            else categoriesByslug[slug] = existing;
        }
        await db.SaveChangesAsync();

        // Tags — idempotent by Label
        var tagsByLabel = new Dictionary<string, Tag>
        {
            ["MÁS VENDIDO"] = new Tag { Label = "MÁS VENDIDO", Color = "#f08125", TextColor = "#ffffff" },
            ["NUEVO"]       = new Tag { Label = "NUEVO",       Color = "#2e9e57", TextColor = "#ffffff" },
            ["OFERTA"]      = new Tag { Label = "OFERTA",      Color = "#d83a3a", TextColor = "#ffffff" },
            ["ECO"]         = new Tag { Label = "ECO",         Color = "#7fbf3a", TextColor = "#1a1a1a" },
            ["PREMIUM"]     = new Tag { Label = "PREMIUM",     Color = "#1a1a1a", TextColor = "#f5d27a" },
            ["ARTESANAL"]   = new Tag { Label = "ARTESANAL",   Color = "#a87242", TextColor = "#fff5e6" },
            ["ENTREGA 48H"] = new Tag { Label = "ENTREGA 48H", Color = "#3a6ed8", TextColor = "#ffffff" },
            ["A MEDIDA"]    = new Tag { Label = "A MEDIDA",    Color = "#7a3aa8", TextColor = "#ffffff" },
            ["KIT DIY"]     = new Tag { Label = "KIT DIY",     Color = "#0d8a8a", TextColor = "#ffffff" },
            ["EXPOSICIÓN"]  = new Tag { Label = "EXPOSICIÓN",  Color = "#e0c050", TextColor = "#1a1a1a" },
        };
        foreach (var (label, tag) in tagsByLabel)
        {
            var existing = await db.Tags.FirstOrDefaultAsync(t => t.Label == label);
            if (existing is null) db.Tags.Add(tag);
            else tagsByLabel[label] = existing;
        }
        await db.SaveChangesAsync();

        // Products — idempotent by exact Name
        var seedProducts = new[]
        {
            // ===== Existing demo set =====
            new Product
            {
                Name = "Módulo bajo cocina 80 cm",
                Description = "2 puertas + 1 cajón",
                Price = 82400m, Stock = 12,
                Category = categoriesByslug["cocina"],
                ImageUrl = "https://picsum.photos/seed/prod-cocina-base/600/450",
                Tags = new() { tagsByLabel["MÁS VENDIDO"], tagsByLabel["ENTREGA 48H"] }
            },
            new Product
            {
                Name = "Interior placard 180 cm",
                Description = "2 cajones + 6 estantes + barral",
                Price = 168500m, Stock = 5,
                Category = categoriesByslug["placard"],
                ImageUrl = "https://picsum.photos/seed/prod-placard-int/600/450",
                Tags = new() { tagsByLabel["NUEVO"] }
            },
            new Product
            {
                Name = "Vanitory suspendido 60 cm",
                Description = "1 cajón + bacha de apoyo",
                Price = 96300m, Stock = 8,
                Category = categoriesByslug["bano"],
                ImageUrl = "https://picsum.photos/seed/prod-vanitory/600/450",
                Tags = new() { tagsByLabel["ECO"] }
            },
            new Product
            {
                Name = "Despensero extraíble 30 cm",
                Description = "5 estantes con guías",
                Price = 76200m, Stock = 16,
                Category = categoriesByslug["cocina"],
                ImageUrl = "https://picsum.photos/seed/prod-despensero/600/450",
                Tags = new() { tagsByLabel["ARTESANAL"] }
            },
            new Product
            {
                Name = "Alacena modular 90 cm",
                Description = "Frente roble · 2 puertas batientes",
                Price = 94800m, Stock = 9,
                Category = categoriesByslug["cocina"],
                ImageUrl = "https://picsum.photos/seed/prod-alacena-90/600/450",
                Tags = new() { tagsByLabel["PREMIUM"] }
            },
            new Product
            {
                Name = "Vanitory doble 120 cm",
                Description = "2 cajones + estante interior",
                Price = 184600m, Stock = 3,
                Category = categoriesByslug["bano"],
                ImageUrl = "https://picsum.photos/seed/prod-vanitory-120/600/450",
                Tags = new() { tagsByLabel["PREMIUM"], tagsByLabel["NUEVO"] }
            },
            new Product
            {
                Name = "Placard 240 cm con espejo",
                Description = "3 puertas corredizas + interior completo",
                Price = 312500m, Stock = 2,
                Category = categoriesByslug["placard"],
                ImageUrl = "https://picsum.photos/seed/prod-placard-240/600/450",
                Tags = new() { tagsByLabel["OFERTA"], tagsByLabel["MÁS VENDIDO"] }
            },
            new Product
            {
                Name = "Isla central 160 cm",
                Description = "Bajomesada + estantería abierta",
                Price = 245900m, Stock = 4,
                Category = categoriesByslug["cocina"],
                ImageUrl = "https://picsum.photos/seed/prod-isla-160/600/450",
                Tags = new() { tagsByLabel["ENTREGA 48H"], tagsByLabel["ECO"] }
            },

            // ===== Categoría MODULAR =====
            new Product
            {
                Name = "Sistema modular Linear V03",
                Description = "Composición lineal · 6 columnas · 3 franjas",
                Price = 489000m, Stock = 3,
                Category = categoriesByslug["modular"],
                ImageUrl = "https://picsum.photos/seed/mod-linear-v03/600/450",
                Tags = new() { tagsByLabel["MÁS VENDIDO"], tagsByLabel["A MEDIDA"] }
            },
            new Product
            {
                Name = "Módulo columna ciega 40 cm",
                Description = "Frente liso · interior con 4 estantes regulables",
                Price = 64900m, Stock = 22,
                Category = categoriesByslug["modular"],
                ImageUrl = "https://picsum.photos/seed/mod-columna-40/600/450",
                Tags = new() { tagsByLabel["ENTREGA 48H"] }
            },
            new Product
            {
                Name = "Módulo abierto · libros 60 cm",
                Description = "Estantería abierta · 4 niveles · roble natural",
                Price = 71200m, Stock = 14,
                Category = categoriesByslug["modular"],
                ImageUrl = "https://picsum.photos/seed/mod-libros-60/600/450",
                Tags = new() { tagsByLabel["NUEVO"], tagsByLabel["ECO"] }
            },
            new Product
            {
                Name = "Módulo persiana aluminio 50 cm",
                Description = "Cierre por persiana · interior con bandeja",
                Price = 88400m, Stock = 6,
                Category = categoriesByslug["modular"],
                ImageUrl = "https://picsum.photos/seed/mod-persiana-50/600/450",
                Tags = new() { tagsByLabel["PREMIUM"] }
            },
            new Product
            {
                Name = "Módulo vidrio reeded 45 cm",
                Description = "Frente vidrio acanalado · iluminación LED interior",
                Price = 112900m, Stock = 4,
                Category = categoriesByslug["modular"],
                ImageUrl = "https://picsum.photos/seed/mod-vidrio-45/600/450",
                Tags = new() { tagsByLabel["NUEVO"], tagsByLabel["PREMIUM"] }
            },
            new Product
            {
                Name = "Módulo caña trenzada 50 cm",
                Description = "Frente artesanal · ratán natural sobre marco roble",
                Price = 96700m, Stock = 7,
                Category = categoriesByslug["modular"],
                ImageUrl = "https://picsum.photos/seed/mod-rattan-50/600/450",
                Tags = new() { tagsByLabel["ARTESANAL"], tagsByLabel["ECO"] }
            },
            new Product
            {
                Name = "Encimera mármol calacatta 240 cm",
                Description = "Pieza única · canto recto · 20 mm de espesor",
                Price = 386000m, Stock = 2,
                Category = categoriesByslug["modular"],
                ImageUrl = "https://picsum.photos/seed/mod-marmol-240/600/450",
                Tags = new() { tagsByLabel["PREMIUM"] }
            },
            new Product
            {
                Name = "Encimera terrazzo italiano 180 cm",
                Description = "Mezcla pétrea · acabado pulido satinado",
                Price = 268500m, Stock = 5,
                Category = categoriesByslug["modular"],
                ImageUrl = "https://picsum.photos/seed/mod-terrazzo-180/600/450",
                Tags = new() { tagsByLabel["NUEVO"] }
            },
            new Product
            {
                Name = "Encimera hormigón pulido 200 cm",
                Description = "Acabado microcemento gris · sellado al agua",
                Price = 224800m, Stock = 6,
                Category = categoriesByslug["modular"],
                ImageUrl = "https://picsum.photos/seed/mod-hormigon-200/600/450",
                Tags = new() { tagsByLabel["MÁS VENDIDO"] }
            },
            new Product
            {
                Name = "Zócalo parquet espiga 60×60",
                Description = "Listón roble · patrón espiga francesa",
                Price = 18400m, Stock = 48,
                Category = categoriesByslug["modular"],
                ImageUrl = "https://picsum.photos/seed/mod-parquet-60/600/450",
                Tags = new() { tagsByLabel["KIT DIY"], tagsByLabel["ECO"] }
            },
            new Product
            {
                Name = "Tirador metal negro 128 mm",
                Description = "Acero recubierto mate · pack ×4",
                Price = 7200m, Stock = 120,
                Category = categoriesByslug["modular"],
                ImageUrl = "https://picsum.photos/seed/mod-tirador-128/600/450",
                Tags = new() { tagsByLabel["KIT DIY"], tagsByLabel["ENTREGA 48H"] }
            },
            new Product
            {
                Name = "Composición Linear V03 · showroom",
                Description = "Pieza de exposición · marcas leves de uso · garantía 6 meses",
                Price = 329000m, Stock = 1,
                Category = categoriesByslug["modular"],
                ImageUrl = "https://picsum.photos/seed/mod-showroom-v03/600/450",
                Tags = new() { tagsByLabel["EXPOSICIÓN"], tagsByLabel["OFERTA"] }
            },
            new Product
            {
                Name = "Composición esquina 220×180 cm",
                Description = "Configuración en L · 8 módulos + encimera continua",
                Price = 612400m, Stock = 0,
                Category = categoriesByslug["modular"],
                ImageUrl = "https://picsum.photos/seed/mod-esquina-220/600/450",
                Tags = new() { tagsByLabel["A MEDIDA"], tagsByLabel["PREMIUM"] }
            },

            // ===== Más COCINA =====
            new Product
            {
                Name = "Bajomesada angular 120 cm",
                Description = "Esquinero · bandeja giratoria interior",
                Price = 134700m, Stock = 7,
                Category = categoriesByslug["cocina"],
                ImageUrl = "https://picsum.photos/seed/coc-angular-120/600/450",
                Tags = new() { tagsByLabel["MÁS VENDIDO"] }
            },
            new Product
            {
                Name = "Cajonera apilable 60 cm",
                Description = "3 cajones con freno · guías metálicas",
                Price = 88200m, Stock = 14,
                Category = categoriesByslug["cocina"],
                ImageUrl = "https://picsum.photos/seed/coc-cajonera-60/600/450",
                Tags = new() { tagsByLabel["ENTREGA 48H"] }
            },
            new Product
            {
                Name = "Mesada acero inoxidable 240 cm",
                Description = "AISI 304 · bacha integrada doble",
                Price = 298500m, Stock = 3,
                Category = categoriesByslug["cocina"],
                ImageUrl = "https://picsum.photos/seed/coc-acero-240/600/450",
                Tags = new() { tagsByLabel["PREMIUM"] }
            },
            new Product
            {
                Name = "Especiero extraíble 15 cm",
                Description = "Mecanismo soft-close · 6 niveles",
                Price = 38400m, Stock = 32,
                Category = categoriesByslug["cocina"],
                ImageUrl = "https://picsum.photos/seed/coc-especiero-15/600/450",
                Tags = new() { tagsByLabel["KIT DIY"], tagsByLabel["NUEVO"] }
            },
            new Product
            {
                Name = "Botellero horizontal 30 cm",
                Description = "Estante para 8 botellas · roble",
                Price = 42600m, Stock = 18,
                Category = categoriesByslug["cocina"],
                ImageUrl = "https://picsum.photos/seed/coc-botellero-30/600/450",
                Tags = new() { tagsByLabel["ARTESANAL"] }
            },
            new Product
            {
                Name = "Frente refrigerador integrado 60 cm",
                Description = "Panel ciego · bisagras pivote · acabado roble",
                Price = 156800m, Stock = 4,
                Category = categoriesByslug["cocina"],
                ImageUrl = "https://picsum.photos/seed/coc-frente-frigo/600/450",
                Tags = new() { tagsByLabel["A MEDIDA"], tagsByLabel["PREMIUM"] }
            },
            new Product
            {
                Name = "Columna horno empotrada 60 cm",
                Description = "Hueco normalizado + cajón calientaplatos",
                Price = 142300m, Stock = 5,
                Category = categoriesByslug["cocina"],
                ImageUrl = "https://picsum.photos/seed/coc-columna-horno/600/450",
                Tags = new() { tagsByLabel["ENTREGA 48H"] }
            },
            new Product
            {
                Name = "Cubertero modular 90 cm",
                Description = "Bambú natural · divisores reposicionables",
                Price = 24500m, Stock = 45,
                Category = categoriesByslug["cocina"],
                ImageUrl = "https://picsum.photos/seed/coc-cubertero-90/600/450",
                Tags = new() { tagsByLabel["ECO"], tagsByLabel["KIT DIY"] }
            },

            // ===== Más BAÑO =====
            new Product
            {
                Name = "Espejo retroiluminado 80×60 cm",
                Description = "LED frío · sensor táctil · antivaho",
                Price = 78400m, Stock = 11,
                Category = categoriesByslug["bano"],
                ImageUrl = "https://picsum.photos/seed/ban-espejo-80/600/450",
                Tags = new() { tagsByLabel["NUEVO"], tagsByLabel["PREMIUM"] }
            },
            new Product
            {
                Name = "Columna baño 30 cm",
                Description = "5 estantes · puerta espejada",
                Price = 92100m, Stock = 6,
                Category = categoriesByslug["bano"],
                ImageUrl = "https://picsum.photos/seed/ban-columna-30/600/450",
                Tags = new() { tagsByLabel["MÁS VENDIDO"] }
            },
            new Product
            {
                Name = "Vanitory mini 40 cm",
                Description = "Suspendido · 1 puerta · lavatorio cerámico",
                Price = 64800m, Stock = 13,
                Category = categoriesByslug["bano"],
                ImageUrl = "https://picsum.photos/seed/ban-vanitory-40/600/450",
                Tags = new() { tagsByLabel["ENTREGA 48H"] }
            },
            new Product
            {
                Name = "Botiquín espejo triple 90 cm",
                Description = "3 cuerpos · 2 con espejo · iluminación interior",
                Price = 124500m, Stock = 4,
                Category = categoriesByslug["bano"],
                ImageUrl = "https://picsum.photos/seed/ban-botiquin-90/600/450",
                Tags = new() { tagsByLabel["NUEVO"] }
            },
            new Product
            {
                Name = "Mueble bajobacha 70 cm",
                Description = "Recorte para sifón · 2 cajones soft-close",
                Price = 109800m, Stock = 7,
                Category = categoriesByslug["bano"],
                ImageUrl = "https://picsum.photos/seed/ban-bajobacha-70/600/450",
                Tags = new() { tagsByLabel["A MEDIDA"] }
            },
            new Product
            {
                Name = "Toallero abierto 30 cm",
                Description = "Estructura roble · 2 niveles + barra inferior",
                Price = 34200m, Stock = 24,
                Category = categoriesByslug["bano"],
                ImageUrl = "https://picsum.photos/seed/ban-toallero-30/600/450",
                Tags = new() { tagsByLabel["ECO"], tagsByLabel["ARTESANAL"] }
            },
            new Product
            {
                Name = "Vanitory exposición 60 cm",
                Description = "Showroom · acabados intactos · garantía 6 meses",
                Price = 58900m, Stock = 1,
                Category = categoriesByslug["bano"],
                ImageUrl = "https://picsum.photos/seed/ban-expo-60/600/450",
                Tags = new() { tagsByLabel["EXPOSICIÓN"], tagsByLabel["OFERTA"] }
            },

            // ===== Más PLACARD =====
            new Product
            {
                Name = "Placard juvenil 200 cm",
                Description = "2 puertas batientes · 4 cajones · barral",
                Price = 224800m, Stock = 5,
                Category = categoriesByslug["placard"],
                ImageUrl = "https://picsum.photos/seed/pla-juvenil-200/600/450",
                Tags = new() { tagsByLabel["MÁS VENDIDO"] }
            },
            new Product
            {
                Name = "Vestidor abierto 300 cm",
                Description = "Sistema sin puertas · 2 cajoneras + 6 estantes + 2 barras",
                Price = 458600m, Stock = 2,
                Category = categoriesByslug["placard"],
                ImageUrl = "https://picsum.photos/seed/pla-vestidor-300/600/450",
                Tags = new() { tagsByLabel["PREMIUM"], tagsByLabel["A MEDIDA"] }
            },
            new Product
            {
                Name = "Placard infantil 150 cm",
                Description = "Doble barra a baja altura · cajón juguetes",
                Price = 168900m, Stock = 6,
                Category = categoriesByslug["placard"],
                ImageUrl = "https://picsum.photos/seed/pla-infantil-150/600/450",
                Tags = new() { tagsByLabel["NUEVO"], tagsByLabel["ECO"] }
            },
            new Product
            {
                Name = "Cajonera placard 80 cm",
                Description = "5 cajones · interior melamina blanca",
                Price = 92400m, Stock = 9,
                Category = categoriesByslug["placard"],
                ImageUrl = "https://picsum.photos/seed/pla-cajonera-80/600/450",
                Tags = new() { tagsByLabel["ENTREGA 48H"] }
            },
            new Product
            {
                Name = "Zapatero giratorio 40 cm",
                Description = "12 pares · mecanismo central giratorio",
                Price = 76300m, Stock = 11,
                Category = categoriesByslug["placard"],
                ImageUrl = "https://picsum.photos/seed/pla-zapatero-40/600/450",
                Tags = new() { tagsByLabel["NUEVO"], tagsByLabel["KIT DIY"] }
            },
            new Product
            {
                Name = "Cabecero con cajones 160 cm",
                Description = "Cabecera tapizada + 2 cajones bajocama",
                Price = 198400m, Stock = 4,
                Category = categoriesByslug["placard"],
                ImageUrl = "https://picsum.photos/seed/pla-cabecero-160/600/450",
                Tags = new() { tagsByLabel["ARTESANAL"], tagsByLabel["PREMIUM"] }
            },
            new Product
            {
                Name = "Placard esquinero 180×180 cm",
                Description = "Configuración en L · interior espejado",
                Price = 386500m, Stock = 0,
                Category = categoriesByslug["placard"],
                ImageUrl = "https://picsum.photos/seed/pla-esquina-180/600/450",
                Tags = new() { tagsByLabel["A MEDIDA"] }
            },
            new Product
            {
                Name = "Frente corredizo lacado 240 cm",
                Description = "3 hojas · sistema riel inferior · laca blanca",
                Price = 268700m, Stock = 3,
                Category = categoriesByslug["placard"],
                ImageUrl = "https://picsum.photos/seed/pla-corredizo-240/600/450",
                Tags = new() { tagsByLabel["OFERTA"], tagsByLabel["ENTREGA 48H"] }
            },

            // ===== Más MODULAR =====
            new Product
            {
                Name = "Módulo estante flotante 90 cm",
                Description = "Roble macizo · soportes ocultos",
                Price = 34800m, Stock = 28,
                Category = categoriesByslug["modular"],
                ImageUrl = "https://picsum.photos/seed/mod-flotante-90/600/450",
                Tags = new() { tagsByLabel["KIT DIY"], tagsByLabel["ARTESANAL"] }
            },
            new Product
            {
                Name = "Módulo cajón profundo 60 cm",
                Description = "Cajón único alto · capacidad XL",
                Price = 78900m, Stock = 11,
                Category = categoriesByslug["modular"],
                ImageUrl = "https://picsum.photos/seed/mod-cajon-60/600/450",
                Tags = new() { tagsByLabel["MÁS VENDIDO"] }
            },
            new Product
            {
                Name = "Módulo nogal fumé 60 cm",
                Description = "Frente liso · veta horizontal pronunciada",
                Price = 134200m, Stock = 5,
                Category = categoriesByslug["modular"],
                ImageUrl = "https://picsum.photos/seed/mod-nogal-60/600/450",
                Tags = new() { tagsByLabel["PREMIUM"] }
            },
            new Product
            {
                Name = "Encimera travertino romano 220 cm",
                Description = "Pieza única · canto bocel · sellado mate",
                Price = 412800m, Stock = 1,
                Category = categoriesByslug["modular"],
                ImageUrl = "https://picsum.photos/seed/mod-travertino-220/600/450",
                Tags = new() { tagsByLabel["PREMIUM"], tagsByLabel["A MEDIDA"] }
            },
            new Product
            {
                Name = "Iluminación LED bajo alacena 60 cm",
                Description = "Tira LED 4000K · sensor de movimiento · fuente incluida",
                Price = 12400m, Stock = 60,
                Category = categoriesByslug["modular"],
                ImageUrl = "https://picsum.photos/seed/mod-led-60/600/450",
                Tags = new() { tagsByLabel["KIT DIY"], tagsByLabel["ENTREGA 48H"] }
            },
        };

        var existingNames = await db.Products.Select(p => p.Name).ToListAsync();
        foreach (var p in seedProducts)
        {
            if (!existingNames.Contains(p.Name))
                db.Products.Add(p);
        }
        await db.SaveChangesAsync();
    }
}
