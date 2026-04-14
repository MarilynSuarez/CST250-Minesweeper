using MinesweeperClassLibrary.Models;

namespace MinesweeperClassLibrary.BusinessLogicLayer
{
    public class BoardLogic
    {
        private readonly Random random = new Random();

        public void SetupBombs(BoardModel board)
        {
            int bombsToPlace = GetBombCount(board);

            int bombsPlaced = 0;

            while (bombsPlaced < bombsToPlace)
            {
                int row = random.Next(0, board.Size);
                int column = random.Next(0, board.Size);

                if (!board.Cells[row, column].IsBomb)
                {
                    board.Cells[row, column].IsBomb = true;
                    bombsPlaced++;
                }
            }
        }

        public void CountBombsNearby(BoardModel board)
        {
            for (int row = 0; row < board.Size; row++)
            {
                for (int column = 0; column < board.Size; column++)
                {
                    if (board.Cells[row, column].IsBomb)
                    {
                        board.Cells[row, column].NumberOfBombNeighbors = 9;
                    }
                    else
                    {
                        int bombCount = 0;

                        for (int r = row - 1; r <= row + 1; r++)
                        {
                            for (int c = column - 1; c <= column + 1; c++)
                            {
                                if (r >= 0 && r < board.Size && c >= 0 && c < board.Size)
                                {
                                    if (!(r == row && c == column) && board.Cells[r, c].IsBomb)
                                    {
                                        bombCount++;
                                    }
                                }
                            }
                        }

                        board.Cells[row, column].NumberOfBombNeighbors = bombCount;
                    }
                }
            }
        }

        public GameState DetermineGameState(BoardModel board)
        {
            for (int row = 0; row < board.Size; row++)
            {
                for (int column = 0; column < board.Size; column++)
                {
                    if (board.Cells[row, column].IsBomb && board.Cells[row, column].IsVisited)
                    {
                        return GameState.Lost;
                    }
                }
            }

            for (int row = 0; row < board.Size; row++)
            {
                for (int column = 0; column < board.Size; column++)
                {
                    if (!board.Cells[row, column].IsBomb && !board.Cells[row, column].IsVisited)
                    {
                        return GameState.InProgress;
                    }
                }
            }

            return GameState.Won;
        }

        public void VisitCell(BoardModel board, int row, int column)
        {
            // Check bounds 
            if (row >= 0 && row < board.Size && column >= 0 && column < board.Size)
            {
                if (!board.Cells[row, column].IsVisited)
                {
                    board.Cells[row, column].IsVisited = true;
                }
            }
        }

        public void UseSpecialBonus(BoardModel board)
        {
        }

        public int DetermineFinalScore(BoardModel board)
        {
            return 0;
        }

        private int GetBombCount(BoardModel board)
        {
            return board.Difficulty switch
            {
                1 => (board.Size * board.Size) / 10,
                2 => (board.Size * board.Size) / 6,
                3 => (board.Size * board.Size) / 4,
                _ => (board.Size * board.Size) / 10
            };
        }
    }
}