using BlazorAppMagic.Models.Map;

namespace BlazorAppMagic.Models;

public enum GameState { Playing, Won, Lost }

/// <summary>All the game logic, independent of the Blazor display.</summary>
/// <remarks>Code is in English; the messages shown to the player are in French.</remarks>
public sealed class GameEngine
{
    private const double BaseMoveCooldown = 0.07;
    private const double InvincibilityDuration = 1.0;

    private Random _rng = new();
    private double _moveCooldown;
    private double _invincibility;

    public GameSettings Settings { get; private set; } = new();
    public Maze Maze { get; private set; } = null!;
    public Position Player { get; private set; }
    public GameState State { get; private set; }
    public string Message { get; private set; } = "";
    public int Steps { get; private set; }

    // --- Health (health bar) ---
    public int Health { get; private set; }
    public int MaxHealth => Settings.MaxHealth;
    public double HealthPercent => MaxHealth == 0 ? 0 : 100.0 * Health / MaxHealth;

    // --- Time (no limit: only counts how long the player has been exploring) ---
    public double ElapsedSeconds { get; private set; }

    // --- Rooms ---
    public Room? CurrentRoom => PlayerTile.Room;
    /// <summary>Raised when the hero enters a room (hook for future fights).</summary>
    public event Action<Room>? RoomEntered;

    public bool IsInvincible => _invincibility > 0;
    public Tile PlayerTile => Maze[Player];

    public void NewGame(GameSettings settings)
    {
        Settings = settings;
        _rng = settings.Seed is int seed ? new Random(seed) : new Random();
        Maze = new MazeGenerator(_rng).Generate(settings);

        Player = Maze.Start;
        Health = settings.MaxHealth;
        ElapsedSeconds = 0;
        State = GameState.Playing;
        Steps = 0;
        _moveCooldown = 0;
        _invincibility = 0;
        Message = $"Aventurier, trouve la porte du donjon 🚪 en {Maze.Exit}.";

        Reveal();
    }

    /// <summary>Moves the player (ZQSD). Returns true if the player moved.</summary>
    public bool MovePlayer(Direction direction)
    {
        if (State != GameState.Playing || _moveCooldown > 0) return false;

        var next = Player.Move(direction);
        if (!Maze.IsWalkable(next)) return false;

        bool keepGoing = Step(next);

        // Slippery floor: slide to the next wall (or until leaving the ice).
        // No sliding inside rooms, to keep control during fights.
        int guard = 0;
        while (keepGoing && PlayerTile.Info.Slippery && PlayerTile.Room is null
               && Maze.IsWalkable(Player.Move(direction)) && guard++ < 100)
        {
            keepGoing = Step(Player.Move(direction));
        }

        _moveCooldown = BaseMoveCooldown + PlayerTile.Info.SlowdownMs / 1000.0;
        return true;
    }

    /// <summary>Takes one step. Returns false if the movement must stop.</summary>
    private bool Step(Position destination)
    {
        var previousRoom = PlayerTile.Room;
        Player = destination;
        Steps++;
        Reveal();

        var room = PlayerTile.Room;
        if (room is not null && room != previousRoom)
        {
            Message = room.IsCleared
                ? $"🛡️ Tu traverses la salle {room.Id}, désormais calme."
                : $"⚔️ Tu entres dans la salle {room.Id} ({room.Width}×{room.Height}). Un lieu taillé pour le combat…";
            RoomEntered?.Invoke(room);
        }

        if (Player == Maze.Exit)
        {
            State = GameState.Won;
            Message = $"⚔️ Tu as vaincu le dédale en {Steps} pas et {FormatTime(ElapsedSeconds)}. Gloire à toi !";
            return false;
        }

        return true;
    }

    /// <summary>Called regularly by the page (dt = elapsed seconds).</summary>
    public void Tick(double dt)
    {
        if (State != GameState.Playing) return;

        ElapsedSeconds += dt;
        _moveCooldown = Math.Max(0, _moveCooldown - dt);
        _invincibility = Math.Max(0, _invincibility - dt);
    }

    // ---------- Health: API ready for future fights ----------

    /// <summary>Removes health. No respawn: the hero stays where he is.</summary>
    public void TakeDamage(int damage, string? source = null)
    {
        if (State != GameState.Playing || damage <= 0 || IsInvincible) return;

        Health = Math.Max(0, Health - damage);
        _invincibility = InvincibilityDuration;

        if (Health == 0)
        {
            State = GameState.Lost;
            Message = source is null
                ? "☠️ Tes forces t'abandonnent… Ta quête s'achève ici."
                : $"☠️ Terrassé par {source}… Ta quête s'achève ici.";
        }
        else
        {
            Message = source is null
                ? $"🩸 Tu perds {damage} PV."
                : $"🩸 {source} t'inflige {damage} PV de dégâts.";
        }
    }

    public void Heal(int amount)
    {
        if (State != GameState.Playing || amount <= 0) return;
        Health = Math.Min(MaxHealth, Health + amount);
        Message = $"✨ Tu récupères {amount} PV.";
    }

    // ---------- Fog of war ----------

    public bool IsVisible(Position p) =>
        !Settings.FogOfWar
        || p.SquaredDistance(Player) <= Settings.VisionRadius * Settings.VisionRadius
        || (PlayerTile.Room is Room room && room.Contains(p));

    private void Reveal()
    {
        int r = Settings.VisionRadius;
        for (int dx = -r; dx <= r; dx++)
        for (int dy = -r; dy <= r; dy++)
        {
            var p = new Position(Player.X + dx, Player.Y + dy);
            if (Maze.IsInside(p) && dx * dx + dy * dy <= r * r)
                Maze[p].Explored = true;
        }

        // A room is fully revealed as soon as the hero enters it.
        if (PlayerTile.Room is Room room)
        {
            for (int x = room.X - 1; x <= room.X + room.Width; x++)
            for (int y = room.Y - 1; y <= room.Y + room.Height; y++)
            {
                var p = new Position(x, y);
                if (Maze.IsInside(p)) Maze[p].Explored = true;
            }
        }
    }

    public static string FormatTime(double seconds) =>
        TimeSpan.FromSeconds(Math.Floor(seconds)).ToString(@"m\:ss");
}
