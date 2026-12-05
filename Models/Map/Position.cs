namespace BlazorAppMagic.Models.Map;

/// <summary>
/// A point in an orthonormal coordinate system: origin (0,0) at the BOTTOM left,
/// X grows to the right, Y grows UPWARDS (like in maths).
/// </summary>
public readonly record struct Position(int X, int Y)
{
    public Position Move(Direction direction, int steps = 1) => direction switch
    {
        Direction.Up    => new Position(X, Y + steps),
        Direction.Down  => new Position(X, Y - steps),
        Direction.Left  => new Position(X - steps, Y),
        Direction.Right => new Position(X + steps, Y),
        _ => this
    };

    /// <summary>Manhattan distance (number of grid steps).</summary>
    public int ManhattanDistance(Position other) => Math.Abs(X - other.X) + Math.Abs(Y - other.Y);

    /// <summary>Squared Euclidean distance (avoids the square root).</summary>
    public int SquaredDistance(Position other)
    {
        int dx = X - other.X, dy = Y - other.Y;
        return dx * dx + dy * dy;
    }

    public override string ToString() => $"({X}, {Y})";
}

public enum Direction { Up, Down, Left, Right }

public static class Directions
{
    public static readonly Direction[] All =
        { Direction.Up, Direction.Down, Direction.Left, Direction.Right };

    public static Direction Opposite(this Direction d) => d switch
    {
        Direction.Up   => Direction.Down,
        Direction.Down => Direction.Up,
        Direction.Left => Direction.Right,
        _              => Direction.Left
    };
}
