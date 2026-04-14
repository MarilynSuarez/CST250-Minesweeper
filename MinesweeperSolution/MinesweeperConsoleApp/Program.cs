using MinesweeperClassLibrary.BusinessLogicLayer;
using MinesweeperClassLibrary.Models;
using MinesweeperConsoleApp.Helpers;

namespace MinesweeperConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            RunBoardDemo(8, 1);

            Console.WriteLine();
            Console.WriteLine("Press any key to exit.");
            Console.ReadKey();
        }

        private static void RunBoardDemo(int boardSize, int difficulty)
        {
            BoardModel board = new BoardModel(boardSize);
            board.Difficulty = difficulty;

            BoardLogic boardLogic = new BoardLogic();
            boardLogic.SetupBombs(board);
            boardLogic.CountBombsNearby(board);

            Console.WriteLine("Hello, welcome to Minesweeper");
            Console.WriteLine($"Board Size: {boardSize} x {boardSize}");
            Console.WriteLine($"Difficulty: {difficulty}");
            Console.WriteLine();

            Console.WriteLine("Here is the answer key for the board");
            BoardPrinter.PrintAnswers(board);
            Console.WriteLine();

            GameState currentGameState = GameState.InProgress;

            while (currentGameState == GameState.InProgress)
            {
                Console.WriteLine("Here is the current board");
                BoardPrinter.PrintBoard(board);
                Console.WriteLine();

                int row = GetValidNumber("Enter the row number: ", 0, board.Size - 1);
                int column = GetValidNumber("Enter the column number: ", 0, board.Size - 1);

                boardLogic.VisitCell(board, row, column);

                currentGameState = boardLogic.DetermineGameState(board);
                board.GameState = currentGameState;

                Console.WriteLine();

                if (currentGameState == GameState.InProgress)
                {
                    Console.WriteLine("Game in progress");
                    Console.WriteLine();
                    BoardPrinter.PrintBoard(board);
                    Console.WriteLine();
                }
                else if (currentGameState == GameState.Won)
                {
                    Console.WriteLine("Congratulations! You won!");
                    Console.WriteLine();
                    Console.WriteLine("Final board:");
                    BoardPrinter.PrintBoard(board);
                }
                else if (currentGameState == GameState.Lost)
                {
                    Console.WriteLine("Game over! You hit a bomb.");
                    Console.WriteLine();
                    Console.WriteLine("Final board:");
                    BoardPrinter.PrintBoard(board);
                }
            }
        }

        private static int GetValidNumber(string prompt, int min, int max)
        {
            int value;
            bool isValid;

            do
            {
                Console.Write(prompt);
                string? userInput = Console.ReadLine();

                isValid = int.TryParse(userInput, out value);

                if (!isValid || value < min || value > max)
                {
                    Console.WriteLine($"Invalid input. Enter a number from {min} to {max}.");
                }

            } while (!isValid || value < min || value > max);

            return value;
        }
    }
}