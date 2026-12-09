using KnightTour.Domain;

namespace KnightTour.ConsoleApp;

/// <summary>Draws a board as a grid of move numbers.</summary>
internal static class BoardPrinter
{
    private const string UnvisitedMarker = ".";

    public static void Print(Board board)
    {
        // Every column is as wide as the largest move number, so the grid lines up.
        int cellWidth = board.SquareCount.ToString().Length;

        for (int row = 0; row < board.Size; row++)
        {
            var cells = new string[board.Size];

            for (int column = 0; column < board.Size; column++)
            {
                cells[column] = FormatCell(board, new Position(row, column)).PadLeft(cellWidth);
            }

            Console.WriteLine(string.Join(' ', cells));
        }
    }

    private static string FormatCell(Board board, Position position) =>
        board.IsVisited(position)
            ? board.GetMoveNumber(position).ToString()
            : UnvisitedMarker;
}
