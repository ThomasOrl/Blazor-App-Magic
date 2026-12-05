namespace BlazorAppMagic.Models.Map;

/// <summary>
/// Generates a maze with the "recursive backtracker" algorithm (depth-first search).
/// This algorithm naturally produces long corridors and many dead ends.
/// </summary>
public sealed class MazeGenerator
{
    private readonly Random _rng;

    public MazeGenerator(Random rng) => _rng = rng;

    public Maze Generate(GameSettings settings)
    {
        // One logical "cell" = 1 floor tile, separated by wall tiles.
        int width = settings.CellsX * 2 + 1;
        int height = settings.CellsY * 2 + 1;
        var maze = new Maze(width, height);

        CarveCorridors(maze);
        CarveRooms(maze, settings.RoomCount);
        AddLoops(maze, settings.LoopRatio);
        AssignBiomes(maze, settings.BiomeCount);

        maze.Start = new Position(1, 1); // bottom-left corner
        maze.DistancesFromStart = ComputeDistances(maze, maze.Start);
        maze.Exit = FarthestTile(maze);

        FindDeadEnds(maze);
        return maze;
    }

    private void CarveCorridors(Maze maze)
    {
        var start = new Position(1, 1);
        maze[start].IsWall = false;
        var stack = new Stack<Position>();
        stack.Push(start);

        while (stack.Count > 0)
        {
            var current = stack.Peek();
            var options = Directions.All.Where(d =>
            {
                var n = current.Move(d, 2);
                return n.X > 0 && n.Y > 0 && n.X < maze.Width - 1 && n.Y < maze.Height - 1 && maze[n].IsWall;
            }).ToList();

            if (options.Count == 0)
            {
                stack.Pop(); // dead end: backtrack
                continue;
            }

            var dir = options[_rng.Next(options.Count)];
            maze[current.Move(dir)].IsWall = false;     // break the wall in between
            var next = current.Move(dir, 2);
            maze[next].IsWall = false;
            stack.Push(next);
        }
    }

    /// <summary>
    /// Carves rectangular rooms (3×3 to 7×5 tiles) on top of the maze.
    /// Rooms are aligned on cells (odd coordinates): they stay connected to the
    /// existing corridors, so the whole maze remains reachable.
    /// </summary>
    private void CarveRooms(Maze maze, int count)
    {
        int attempts = 0;
        while (maze.Rooms.Count < count && attempts++ < 300)
        {
            int cellsWide = _rng.Next(2, 5);          // 2..4 cells => 3, 5 or 7 tiles
            int cellsHigh = _rng.Next(2, 4);          // 2..3 cells => 3 or 5 tiles
            int width = cellsWide * 2 - 1;
            int height = cellsHigh * 2 - 1;

            // Bottom-left corner on an odd coordinate (a maze cell).
            int x = 1 + 2 * _rng.Next(0, (maze.Width - 1 - width) / 2 + 1);
            int y = 1 + 2 * _rng.Next(0, (maze.Height - 1 - height) / 2 + 1);
            if (x + width > maze.Width - 1 || y + height > maze.Height - 1) continue;

            var room = new Room(maze.Rooms.Count + 1, x, y, width, height);

            // Not too close to the entrance, and not stuck to another room.
            if (x < 6 && y < 6) continue;
            if (maze.Rooms.Any(r => r.Overlaps(room, margin: 3))) continue;

            for (int dx = 0; dx < width; dx++)
            for (int dy = 0; dy < height; dy++)
            {
                var tile = maze[new Position(x + dx, y + dy)];
                tile.IsWall = false;
                tile.Room = room;
            }
            maze.Rooms.Add(room);
        }
    }

    /// <summary>
    /// Opens a few walls to create loops, WITHOUT ever touching existing dead ends.
    /// </summary>
    private void AddLoops(Maze maze, double ratio)
    {
        var candidates = new List<(Position wall, Position a, Position b)>();
        for (int x = 1; x < maze.Width - 1; x++)
        for (int y = 1; y < maze.Height - 1; y++)
        {
            var p = new Position(x, y);
            if (!maze[p].IsWall) continue;
            if (x % 2 == 0 && y % 2 == 1) candidates.Add((p, new Position(x - 1, y), new Position(x + 1, y)));
            else if (x % 2 == 1 && y % 2 == 0) candidates.Add((p, new Position(x, y - 1), new Position(x, y + 1)));
        }

        int toOpen = (int)(candidates.Count * ratio);
        foreach (var (wall, a, b) in candidates.OrderBy(_ => _rng.Next()))
        {
            if (toOpen <= 0) break;
            if (maze[a].IsWall || maze[b].IsWall) continue;
            if (maze.Degree(a) <= 1 || maze.Degree(b) <= 1) continue; // keep dead ends
            maze[wall].IsWall = false;
            toOpen--;
        }
    }

    /// <summary>Biomes from a Voronoi diagram: each tile takes the biome of the nearest seed.</summary>
    private void AssignBiomes(Maze maze, int count)
    {
        count = Math.Clamp(count, 1, Enum.GetValues<Biome>().Length);
        var types = Enum.GetValues<Biome>().OrderBy(_ => _rng.Next()).Take(count).ToArray();

        // One seed per vertical band, to spread biomes across the map.
        var seeds = types.Select((biome, i) =>
        {
            int xMin = i * maze.Width / count;
            int xMax = (i + 1) * maze.Width / count;
            return (biome, pos: new Position(_rng.Next(xMin, Math.Max(xMin + 1, xMax)), _rng.Next(maze.Height)));
        }).ToArray();

        foreach (var p in maze.AllPositions())
        {
            // A bit of noise for irregular borders.
            maze[p].Biome = seeds
                .MinBy(s => Math.Sqrt(p.SquaredDistance(s.pos)) + _rng.NextDouble() * 1.5)
                .biome;
        }
    }

    /// <summary>Breadth-first search (BFS): step distance from the origin to every tile.</summary>
    private static int[,] ComputeDistances(Maze maze, Position origin)
    {
        var dist = new int[maze.Width, maze.Height];
        for (int x = 0; x < maze.Width; x++)
            for (int y = 0; y < maze.Height; y++)
                dist[x, y] = -1;

        var queue = new Queue<Position>();
        dist[origin.X, origin.Y] = 0;
        queue.Enqueue(origin);
        while (queue.Count > 0)
        {
            var c = queue.Dequeue();
            foreach (var n in maze.WalkableNeighbours(c))
            {
                if (dist[n.X, n.Y] != -1) continue;
                dist[n.X, n.Y] = dist[c.X, c.Y] + 1;
                queue.Enqueue(n);
            }
        }
        return dist;
    }

    /// <summary>The exit is the walkable tile farthest from the start, never inside a room.</summary>
    private static Position FarthestTile(Maze maze) =>
        maze.AllPositions()
            .Where(p => maze.IsWalkable(p) && maze[p].Room is null)
            .MaxBy(maze.DistanceFromStart);

    private static void FindDeadEnds(Maze maze)
    {
        maze.DeadEnds.AddRange(maze.AllPositions().Where(p =>
            maze.IsWalkable(p) && p != maze.Start && p != maze.Exit && maze.Degree(p) == 1));
    }
}
