using KnightTour.Domain;

namespace KnightTour.Business;

/// <summary>
/// Solves the Knight's Tour with Warnsdorff's heuristic: always jump to the square
/// that has the fewest onward moves.
/// </summary>
/// <remarks>
/// <para>
/// Tie-breaking: if several squares have the same number of onward moves, the one
/// farthest from the centre of the board is chosen. If they are also equally far,
/// the first one in the knight's move order is chosen.
/// </para>
/// <para>
/// Time complexity is O(N^2) for an N x N board. The knight makes at most N^2 - 1 moves,
/// and each move looks at no more than 8 candidates with 8 onward moves each,
/// which is a constant amount of work. Space complexity is O(N^2) for the board.
/// </para>
/// <para>
/// This is very different from exhaustive backtracking, which takes exponential time in
/// the worst case (bounded by O(8^(N^2))). The price of the speed is that the heuristic
/// never backtracks, so it can fail even when a tour exists.
/// </para>
/// </remarks>
public sealed class KnightTourSolver
{
    /// <summary>
    /// Moves a knight from <paramref name="start"/> until the board is full or the knight is stuck.
    /// </summary>
    /// <returns>
    /// The board with its move numbers. <see cref="Board.IsFullyVisited"/> is true if a tour was found.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// The board size is less than 1, or the start square is outside the board.
    /// </exception>
    public Board Solve(int boardSize, Position start)
    {
        var board = new Board(boardSize);
        board.Visit(start);

        Position current = start;

        while (!board.IsFullyVisited)
        {
            Position? next = ChooseNextMove(board, current);

            if (next is null)
            {
                break; // Dead end: no unvisited square can be reached.
            }

            current = next.Value;
            board.Visit(current);
        }

        return board;
    }

    /// <summary>
    /// Tells whether any tour exists at all, so that "the heuristic failed" can be
    /// told apart from "this is impossible".
    /// </summary>
    public bool IsTourPossible(int boardSize, Position start)
    {
        // A single square is already a complete tour.
        if (boardSize == 1)
        {
            return true;
        }

        // Boards of size 2, 3 and 4 have no knight's tour.
        if (boardSize < 5)
        {
            return false;
        }

        // Every move changes square colour. An odd board has one more square of the
        // corner colour (row + column is even), so the tour must start on that colour.
        bool isOddBoard = boardSize % 2 != 0;
        bool startsOnCornerColour = (start.Row + start.Column) % 2 == 0;

        return !isOddBoard || startsOnCornerColour;
    }

    // Warnsdorff's rule. Returns null when there is nowhere left to go.
    private static Position? ChooseNextMove(Board board, Position current) =>
        KnightMoveRules.GetValidMoves(board, current)
            .OrderBy(move => CountOnwardMoves(board, move))
            .ThenByDescending(move => SquaredDistanceFromCentre(board, move))
            .Select(move => (Position?)move)
            .FirstOrDefault();

    private static int CountOnwardMoves(Board board, Position position) =>
        KnightMoveRules.GetValidMoves(board, position).Count();

    // Coordinates are doubled so that the centre is a whole number on even-sized boards.
    private static int SquaredDistanceFromCentre(Board board, Position position)
    {
        int rowDistance = 2 * position.Row - (board.Size - 1);
        int columnDistance = 2 * position.Column - (board.Size - 1);

        return rowDistance * rowDistance + columnDistance * columnDistance;
    }
}
