using KnightTour.Business;
using KnightTour.Domain;

namespace KnightTour.ConsoleApp;

internal static class Program
{
    private const int MinBoardSize = 1;

    // The solver can go higher, but wider grids no longer fit in a console window.
    private const int MaxBoardSize = 50;

    private static int Main()
    {
        Console.WriteLine("Knight's Tour Solver");
        Console.WriteLine("Rows and columns are numbered from 0.");
        Console.WriteLine();

        try
        {
            Run();
            return 0;
        }
        catch (EndOfStreamException exception)
        {
            Console.WriteLine();
            Console.Error.WriteLine(exception.Message);
            return 1;
        }
    }

    private static void Run()
    {
        int size = ConsoleInput.ReadNumber("Enter board size", MinBoardSize, MaxBoardSize);
        int row = ConsoleInput.ReadNumber("Enter starting row", 0, size - 1);
        int column = ConsoleInput.ReadNumber("Enter starting column", 0, size - 1);
        var start = new Position(row, column);

        Console.WriteLine();
        Console.WriteLine("Solving...");
        Console.WriteLine();

        var solver = new KnightTourSolver();
        Board board = solver.Solve(size, start);

        if (board.IsFullyVisited)
        {
            PrintSuccess(board);
        }
        else
        {
            PrintFailure(board, solver.IsTourPossible(size, start));
        }
    }

    private static void PrintSuccess(Board board)
    {
        Console.WriteLine("Knight's Tour Result:");
        BoardPrinter.Print(board);
        Console.WriteLine();
        Console.WriteLine("Tour completed successfully!");
    }

    private static void PrintFailure(Board board, bool isTourPossible)
    {
        Console.WriteLine("Partial path (\".\" marks a square that was not visited):");
        BoardPrinter.Print(board);
        Console.WriteLine();
        Console.WriteLine(
            $"No tour was found. The knight got stuck after {board.VisitedCount} of {board.SquareCount} squares.");

        if (isTourPossible)
        {
            Console.WriteLine("A tour may still exist, because Warnsdorff's heuristic never backtracks.");
            Console.WriteLine("Try a different starting square.");
        }
        else
        {
            Console.WriteLine("No tour exists for this board size and starting square.");
            Console.WriteLine("Sizes 2 to 4 have no tour, and on odd sizes row + column must be even.");
        }
    }
}
