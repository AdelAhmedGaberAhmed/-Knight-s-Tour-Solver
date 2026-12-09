using KnightTour.Domain;

namespace KnightTour.Business;

/// <summary>
/// The movement rules: how a knight moves and which moves are currently allowed.
/// </summary>
internal static class KnightMoveRules
{
    // The eight L-shaped knight moves, as (row change, column change).
    private static readonly (int Row, int Column)[] MoveOffsets =
    [
        (-2, -1), (-2, 1),
        (-1, -2), (-1, 2),
        ( 1, -2), ( 1, 2),
        ( 2, -1), ( 2, 1)
    ];

    /// <summary>Returns every square the knight can legally jump to from <paramref name="from"/>.</summary>
    public static IEnumerable<Position> GetValidMoves(Board board, Position from)
    {
        foreach (var offset in MoveOffsets)
        {
            var target = new Position(from.Row + offset.Row, from.Column + offset.Column);

            if (IsValidTarget(board, target))
            {
                yield return target;
            }
        }
    }

    // The bounds check must come first: only squares on the board can be asked if they were visited.
    private static bool IsValidTarget(Board board, Position target) =>
        board.Contains(target) && !board.IsVisited(target);
}
