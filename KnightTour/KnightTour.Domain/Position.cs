namespace KnightTour.Domain;

/// <summary>
/// A square on the chessboard, identified by a zero-based row and column.
/// A Position on its own may lie outside a board; use <see cref="Board.Contains"/> to check.
/// </summary>
public readonly record struct Position(int Row, int Column);
