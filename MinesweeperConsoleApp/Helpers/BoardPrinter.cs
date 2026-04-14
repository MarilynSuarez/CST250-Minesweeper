using MinesweeperClassLibrary.Models;

namespace MinesweeperConsoleApp.Helpers
{
    public static class BoardPrinter
    {
        public static void PrintAnswers(BoardModel board)
        {
            PrintColumnHeaders(board);
            PrintTopBorder(board);

            for (int row = 0; row < board.Size; row++)
            {
                PrintRow(board, row);
                PrintMiddleBorder(board);
            }
        }

        public static void PrintBoard(BoardModel board)
        {
            PrintColumnHeaders(board);
            PrintTopBorder(board);

            for (int row = 0; row < board.Size; row++)
            {
                PrintPlayableRow(board, row);
                PrintMiddleBorder(board);
            }
        }

        private static void PrintColumnHeaders(BoardModel board)
        {
            Console.Write("    ");

            for (int column = 0; column < board.Size; column++)
            {
                Console.Write($"{column,3} ");
            }

            Console.WriteLine();
        }

        private static void PrintTopBorder(BoardModel board)
        {
            Console.Write("   +");

            for (int column = 0; column < board.Size; column++)
            {
                Console.Write("---+");
            }

            Console.WriteLine();
        }

        private static void PrintMiddleBorder(BoardModel board)
        {
            Console.Write("   +");

            for (int column = 0; column < board.Size; column++)
            {
                Console.Write("---+");
            }

            Console.WriteLine();
        }

        private static void PrintRow(BoardModel board, int row)
        {
            Console.Write($"{row,2} |");

            for (int column = 0; column < board.Size; column++)
            {
                PrintCell(board.Cells[row, column]);
                Console.Write("|");
            }

            Console.WriteLine();
        }

        private static void PrintPlayableRow(BoardModel board, int row)
        {
            Console.Write($"{row,2} |");

            for (int column = 0; column < board.Size; column++)
            {
                PrintPlayableCell(board.Cells[row, column]);
                Console.Write("|");
            }

            Console.WriteLine();
        }

        private static void PrintCell(CellModel cell)
        {
            if (cell.IsBomb)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write(" B ");
            }
            else if (cell.NumberOfBombNeighbors > 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write($" {cell.NumberOfBombNeighbors} ");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write(" . ");
            }

            Console.ResetColor();
        }

        private static void PrintPlayableCell(CellModel cell)
        {
            if (!cell.IsVisited)
            {
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.Write(" ? ");
            }
            else if (cell.IsBomb)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write(" B ");
            }
            else if (cell.NumberOfBombNeighbors > 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write($" {cell.NumberOfBombNeighbors} ");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write(" . ");
            }

            Console.ResetColor();
        }
    }
}