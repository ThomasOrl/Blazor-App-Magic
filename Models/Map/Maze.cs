namespace BlazorAppMagic.Models.Map;

public sealed class Tile
{
    public bool IsWall { get; set; } = true;
    public Biome Biome { get; set; }
    public bool Explored { get; set; }

    /// <summary>The room this tile belongs to (null = corridor or wall).</summary>
    public Room? Room { get; set; }

    public Material Material => IsWall ? Catalog.Biomes[Biome].Wall : Catalog.Biomes[Biome].Floor;
    public MaterialInfo Info => Catalog.Materials[Material];
}

/// <summary>
/// A rectangular area wider than the corridors, meant for future fights.
/// (X, Y) = bottom-left corner, in the maze coordinate system.
/// </summary>
public sealed record Room(int Id, int X, int Y, int Width, int Height)
{
    public Position Center => new(X + Width / 2, Y + Height / 2);

    public bool Contains(Position p) =>
        p.X >= X && p.X < X + Width && p.Y >= Y && p.Y < Y + Height;

    /// <summary>True if both rectangles touch, taking a margin into account.</summary>
    public bool Overlaps(Room other, int margin) =>
        X - margin < other.X + other.Width && other.X - margin < X + Width &&
        Y - margin < other.Y + other.Height && other.Y - margin < Y + Height;

    /// <summary>For later: has the room already been cleared?</summary>
    public bool IsCleared { get; set; }
}

/// <summary>The maze grid, indexed by (X, Y) with Y pointing up.</summary>
public sealed class Maze
{
    private readonly Tile[,] _tiles;

    public int Width { get; }
    public int Height { get; }
    public Position Start { get; internal set; }
    public Position Exit { get; internal set; }
    public List<Position> DeadEnds { get; } = new();
    public List<Room> Rooms { get; } = new();
    internal int[,] DistancesFromStart { get; set; } = new int[0, 0];

    public Maze(int width, int height)
    {
        Width = width;
        Height = height;
        _tiles = new Tile[width, height];
        for (int x = 0; x < width; x++)
            for (int y = 0; y < height; y++)
                _tiles[x, y] = new Tile();
    }

    public Tile this[Position p] => _tiles[p.X, p.Y];

    public bool IsInside(Position p) => p.X >= 0 && p.Y >= 0 && p.X < Width && p.Y < Height;

    public bool IsWalkable(Position p) => IsInside(p) && !this[p].IsWall;

    public IEnumerable<Position> WalkableNeighbours(Position p) =>
        Directions.All.Select(d => p.Move(d)).Where(IsWalkable);

    public int Degree(Position p) => WalkableNeighbours(p).Count();

    /// <summary>Number of steps from the start (-1 if unreachable).</summary>
    public int DistanceFromStart(Position p) => DistancesFromStart[p.X, p.Y];

    public IEnumerable<Position> AllPositions()
    {
        for (int x = 0; x < Width; x++)
            for (int y = 0; y < Height; y++)
                yield return new Position(x, y);
    }
}
