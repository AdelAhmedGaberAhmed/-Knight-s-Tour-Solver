# ♞ Knight's Tour Solver

A C# console application that solves the **Knight's Tour** puzzle using **Warnsdorff's rule**.

The goal of the puzzle is to move a chess knight around an N × N board so that it visits
**every square exactly once**. The program asks for a board size and a starting square, finds
a path, and prints the order in which each square was visited.

## Features

- Any board size from 1 × 1 to 50 × 50
- Any starting square
- Fast heuristic solver (no backtracking)
- Input validation with clear error messages
- Shows the partial path, and the reason, when no tour is found
- Clean three-layer architecture with no external libraries

## Example

```
Knight's Tour Solver
Rows and columns are numbered from 0.

Enter board size (1-50): 8
Enter starting row (0-7): 0
Enter starting column (0-7): 0

Solving...

Knight's Tour Result:
 1  4 35 20 57  6 43 22
34 19  2  5 42 21 56  7
 3 36 49 64 51 58 23 44
18 33 52 41 48 63  8 55
37 14 47 50 59 54 45 24
32 17 40 53 46 27 62  9
13 38 15 30 11 60 25 28
16 31 12 39 26 29 10 61

Tour completed successfully!
```

The knight starts on the square marked `1`, jumps to `2`, then `3`, and so on up to `64`.

## Getting started

### Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download)

### Run

Download or clone this repository, open a terminal in its root folder, and run:

```bash
dotnet run --project KnightTour.ConsoleApp
```

You can also open `KnightTour.sln` in an IDE and run the `KnightTour.ConsoleApp` project.
Visual Studio needs the 2026 version for .NET 10.

> **Using .NET 8?** Change `net10.0` to `net8.0` in the three `.csproj` files.

## How it works

Warnsdorff's rule is simple: **always move to the square that has the fewest onward moves.**
This visits hard-to-reach squares early, before the knight gets cut off from them.

When two squares are equally good, the program chooses the one farthest from the centre of
the board.

| | Time | Space |
|---|---|---|
| Warnsdorff's rule (this project) | O(N²) | O(N²) |
| Exhaustive backtracking | Exponential in the worst case | O(N²) |

## Project structure

```
KnightTour/
├── KnightTour.sln
├── KnightTour.ConsoleApp/    Presentation layer: input and output
├── KnightTour.Business/      Business layer: movement rules and solver
└── KnightTour.Domain/        Domain layer: Board and Position
```

## Limitations

- Boards of size 2, 3 and 4 have no knight's tour.
- On odd-sized boards, a tour can only start where `row + column` is even.
- Warnsdorff's rule is a heuristic, so it can get stuck even when a tour exists.

Out of all starting squares that can have a tour on sizes 1 to 50, the program solves
**32,286 of 32,500 (99.3%)**. On the standard 8 × 8 board it solves **all 64**.

## Documentation

For the program flow, class reference and design decisions, see
[DOCUMENTATION.md](DOCUMENTATION.md).
