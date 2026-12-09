namespace KnightTour.Domain;

/// <summary>
/// An N x N chessboard that remembers the order in which its squares were visited.
/// </summary>
public sealed class Board
{
    private const int NotVisited = 0;

    // Each cell holds the move number (1, 2, 3, ...) or NotVisited.
    private readonly int[,] _moveNumbers;

    public Board(int size)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(size, 1);

        Size = size;
        _moveNumbers = new int[size, size];
    }

    public int Size { get; }

    public int SquareCount => Size * Size;

    public int VisitedCount { get; private set; }

    public bool IsFullyVisited => VisitedCount == SquareCount;

    public bool Contains(Position position) =>
        position.Row >= 0 && position.Row < Size &&
        position.Column >= 0 && position.Column < Size;

    public bool IsVisited(Position position) => GetMoveNumber(position) != NotVisited;

    /// <summary>Returns the move number of a square, or 0 if it has not been visited.</summary>
    public int GetMoveNumber(Position position)
    {
        EnsureContains(position);
        return _moveNumbers[position.Row, position.Column];
    }

    /// <summary>Marks a square with the next move number.</summary>
    public void Visit(Position position)
    {
        if (IsVisited(position))
        {
            throw new InvalidOperationException($"{position} has already been visited.");
        }

        VisitedCount++;
        _moveNumbers[position.Row, position.Column] = VisitedCount;
    }

    private void EnsureContains(Position position)
    {
        if (!Contains(position))
        {
            throw new ArgumentOutOfRangeException(nameof(position), $"{position} is outside the board.");
        }
    }
}
