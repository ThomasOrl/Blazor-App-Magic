namespace BlazorAppMagic.Models;

/// <summary>Settings of a game.</summary>
public sealed record GameSettings
{
    public int CellsX { get; init; } = 15;          // => grid 31 tiles wide
    public int CellsY { get; init; } = 10;          // => grid 21 tiles high
    public int BiomeCount { get; init; } = 5;
    public double LoopRatio { get; init; } = 0.08;

    // --- Rooms (wider areas, reserved for future fights) ---
    public int RoomCount { get; init; } = 5;

    // --- Hero ---
    public int MaxHealth { get; init; } = 100;

    // --- Display ---
    public bool FogOfWar { get; init; } = true;
    public int VisionRadius { get; init; } = 5;
    public int? Seed { get; init; }                 // fixed => same maze every time
}
