namespace BlazorAppMagic.Models.Map;

public enum Biome { Forest, Desert, Ice, Volcano, Swamp }

public enum Material
{
    // Walls
    Hedge, Sandstone, IceBlock, Obsidian, MossyStone,
    // Floors
    Grass, Sand, Snow, Basalt, Mud
}

/// <param name="Name">Name displayed in the interface (French).</param>
/// <param name="CssClass">CSS class, also used as the tile image name.</param>
/// <param name="Slippery">The player slides until the next obstacle.</param>
/// <param name="SlowdownMs">Extra waiting time after a step on this floor.</param>
public sealed record MaterialInfo(string Name, string CssClass, bool Slippery = false, int SlowdownMs = 0);

/// <param name="Name">Name displayed in the interface (French).</param>
public sealed record BiomeInfo(string Name, string Emoji, Material Wall, Material Floor);

/// <summary>Configuration data for biomes and materials (easy to extend).</summary>
public static class Catalog
{
    public static readonly IReadOnlyDictionary<Material, MaterialInfo> Materials = new Dictionary<Material, MaterialInfo>
    {
        [Material.Hedge]      = new("Haie", "mat-hedge"),
        [Material.Sandstone]  = new("Grès", "mat-sandstone"),
        [Material.IceBlock]   = new("Bloc de glace", "mat-ice-block"),
        [Material.Obsidian]   = new("Obsidienne", "mat-obsidian"),
        [Material.MossyStone] = new("Pierre moussue", "mat-mossy-stone"),

        [Material.Grass]  = new("Herbe", "mat-grass"),
        [Material.Sand]   = new("Sable", "mat-sand", SlowdownMs: 60),
        [Material.Snow]   = new("Glace", "mat-snow", Slippery: true),
        [Material.Basalt] = new("Basalte", "mat-basalt"),
        [Material.Mud]    = new("Boue", "mat-mud", SlowdownMs: 220),
    };

    public static readonly IReadOnlyDictionary<Biome, BiomeInfo> Biomes = new Dictionary<Biome, BiomeInfo>
    {
        [Biome.Forest]  = new("Forêt Sombre",     "🌲", Material.Hedge,      Material.Grass),
        [Biome.Desert]  = new("Sables Oubliés",   "🏜️", Material.Sandstone,  Material.Sand),
        [Biome.Ice]     = new("Toundra Gelée",    "❄️", Material.IceBlock,   Material.Snow),
        [Biome.Volcano] = new("Forge Volcanique", "🌋", Material.Obsidian,   Material.Basalt),
        [Biome.Swamp]   = new("Marais Maudit",    "🍄", Material.MossyStone, Material.Mud),
    };
}
