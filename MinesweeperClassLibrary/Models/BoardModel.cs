namespace MinesweeperClassLibrary.Models
{
    public class BoardModel
    {
        public int Size { get; set; } = 0;
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public CellModel[,] Cells { get; set; }
        public int Difficulty { get; set; } = 1;
        public int RewardsRemaining { get; set; } = 0;
        public GameState GameState { get; set; } = GameState.InProgress;

        public BoardModel()
        {
            Cells = new CellModel[0, 0];
        }

        public BoardModel(int size)
        {
            Size = size;
            Difficulty = 1;
            RewardsRemaining = 0;
            GameState = GameState.InProgress;
            Cells = new CellModel[size, size];

            for (int row = 0; row < size; row++)
            {
                for (int column = 0; column < size; column++)
                {
                    Cells[row, column] = new CellModel
                    {
                        Row = row,
                        Column = column
                    };
                }
                }
        }
    }
}