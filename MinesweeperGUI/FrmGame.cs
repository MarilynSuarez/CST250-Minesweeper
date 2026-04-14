using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using MinesweeperClassLibrary.BusinessLogicLayer;
using MinesweeperClassLibrary.Models;

namespace MinesweeperGUI
{
    public partial class FrmGame : Form
    {
        private readonly int boardSize;
        private readonly int difficultyInput;

        private BoardModel? board;
        private BoardLogic? logic;
        private Button[,]? buttons;

        private Panel? pnlBoard;
        private Label? lblStartTimeText;
        private Label? lblStartTimeValue;
        private Label? lblScoreText;
        private Label? lblScoreValue;
        private Button? btnRestart;
        private System.Windows.Forms.Timer? gameTimer;

        private DateTime startTime;
        private bool gameOver = false;

        public FrmGame(int size, int difficulty)
        {
            InitializeComponent();

            boardSize = size;
            difficultyInput = difficulty;

            BuildLayout();
            InitializeGame();
        }

        private void BuildLayout()
        {
            Text = "Minesweeper Game";
            StartPosition = FormStartPosition.CenterScreen;

            int buttonSize = boardSize <= 8 ? 45 : 35;
            int boardPixelSize = boardSize * buttonSize;

            ClientSize = new Size(boardPixelSize + 170, Math.Max(boardPixelSize + 20, 420));

            pnlBoard = new Panel
            {
                Name = "pnlBoard",
                Location = new Point(10, 10),
                Size = new Size(boardPixelSize, boardPixelSize),
                BorderStyle = BorderStyle.FixedSingle
            };
            Controls.Add(pnlBoard);

            lblStartTimeText = new Label
            {
                Text = "Start Time:",
                AutoSize = true,
                Location = new Point(boardPixelSize + 25, 30)
            };
            Controls.Add(lblStartTimeText);

            lblStartTimeValue = new Label
            {
                Text = "00:00",
                AutoSize = true,
                Location = new Point(boardPixelSize + 25, 55)
            };
            Controls.Add(lblStartTimeValue);

            lblScoreText = new Label
            {
                Text = "Score:",
                AutoSize = true,
                Location = new Point(boardPixelSize + 25, 95)
            };
            Controls.Add(lblScoreText);

            lblScoreValue = new Label
            {
                Text = "0",
                AutoSize = true,
                Location = new Point(boardPixelSize + 25, 120)
            };
            Controls.Add(lblScoreValue);

            btnRestart = new Button
            {
                Name = "btnRestart",
                Text = "Restart",
                Size = new Size(75, 28),
                Location = new Point(boardPixelSize + 25, 160)
            };
            btnRestart.Click += btnRestart_Click;
            Controls.Add(btnRestart);

            gameTimer = new System.Windows.Forms.Timer
            {
                Interval = 1000
            };
            gameTimer.Tick += GameTimer_Tick;

            FormClosed += FrmGame_FormClosed;
        }

        private void InitializeGame()
        {
            logic = new BoardLogic();

            board = new BoardModel(boardSize);
            board.Difficulty = ConvertDifficultyToLevel(difficultyInput);

            logic.SetupBombs(board);
            logic.CountBombsNearby(board);

            startTime = DateTime.Now;
            gameOver = false;

            if (lblScoreValue != null)
            {
                lblScoreValue.Text = "0";
            }

            CreateButtons();
            DisplayBoard();

            gameTimer?.Start();
        }

        private int ConvertDifficultyToLevel(int difficultyValue)
        {
            if (difficultyValue <= 10)
            {
                return 1;
            }

            if (difficultyValue <= 18)
            {
                return 2;
            }

            return 3;
        }

        private void CreateButtons()
        {
            if (pnlBoard == null)
            {
                return;
            }

            pnlBoard.Controls.Clear();
            buttons = new Button[boardSize, boardSize];

            int buttonSize = pnlBoard.Width / boardSize;

            for (int row = 0; row < boardSize; row++)
            {
                for (int column = 0; column < boardSize; column++)
                {
                    Button btn = new Button
                    {
                        Width = buttonSize,
                        Height = buttonSize,
                        Left = column * buttonSize,
                        Top = row * buttonSize,
                        Tag = new Point(row, column),
                        Font = new Font("Segoe UI", 10, FontStyle.Bold)
                    };

                    btn.MouseUp += Cell_Click;

                    pnlBoard.Controls.Add(btn);
                    buttons[row, column] = btn;
                }
            }
        }

        private void Cell_Click(object? sender, MouseEventArgs e)
        {
            if (gameOver || board == null || logic == null || buttons == null)
            {
                return;
            }

            Button? btn = sender as Button;
            if (btn == null || btn.Tag == null)
            {
                return;
            }

            Point point = (Point)btn.Tag;
            int row = point.X;
            int column = point.Y;

            CellModel cell = board.Cells[row, column];

            if (e.Button == MouseButtons.Right)
            {
                if (!cell.IsVisited)
                {
                    cell.IsFlagged = !cell.IsFlagged;
                }

                DisplayBoard();
                return;
            }

            if (cell.IsFlagged)
            {
                return;
            }

            logic.VisitCell(board, row, column);

            if (!board.Cells[row, column].IsBomb &&
                board.Cells[row, column].NumberOfBombNeighbors == 0)
            {
                RevealConnectedEmptyCells(row, column);
            }

            DisplayBoard();
            UpdateScoreDisplay();

            GameState state = logic.DetermineGameState(board);

            if (state == GameState.Lost)
            {
                RevealAllCells();
                DisplayBoard();
                gameOver = true;
                gameTimer?.Stop();
                MessageBox.Show("You hit a bomb! Game Over.");
            }
            else if (state == GameState.Won)
            {
                RevealAllCells();
                DisplayBoard();
                gameOver = true;
                gameTimer?.Stop();
                UpdateScoreDisplay();
                MessageBox.Show("Congratulations! You won! Your score is " + (lblScoreValue?.Text ?? "0") + "!");
            }
        }

        private void RevealConnectedEmptyCells(int startRow, int startColumn)
        {
            if (board == null || logic == null)
            {
                return;
            }

            Queue<Point> queue = new Queue<Point>();
            queue.Enqueue(new Point(startRow, startColumn));

            while (queue.Count > 0)
            {
                Point current = queue.Dequeue();
                int row = current.X;
                int column = current.Y;

                for (int r = row - 1; r <= row + 1; r++)
                {
                    for (int c = column - 1; c <= column + 1; c++)
                    {
                        if (r >= 0 && r < board.Size && c >= 0 && c < board.Size)
                        {
                            CellModel cell = board.Cells[r, c];

                            if (!cell.IsVisited && !cell.IsBomb && !cell.IsFlagged)
                            {
                                logic.VisitCell(board, r, c);

                                if (cell.NumberOfBombNeighbors == 0)
                                {
                                    queue.Enqueue(new Point(r, c));
                                }
                            }
                        }
                    }
                }
            }
        }

        private void RevealAllCells()
        {
            if (board == null)
            {
                return;
            }

            for (int row = 0; row < board.Size; row++)
            {
                for (int column = 0; column < board.Size; column++)
                {
                    board.Cells[row, column].IsVisited = true;
                }
            }
        }

        private void DisplayBoard()
        {
            if (board == null || buttons == null)
            {
                return;
            }

            for (int row = 0; row < boardSize; row++)
            {
                for (int column = 0; column < boardSize; column++)
                {
                    CellModel cell = board.Cells[row, column];
                    Button btn = buttons[row, column];

                    btn.BackgroundImage = null;
                    btn.BackgroundImageLayout = ImageLayout.Stretch;

                    if (!cell.IsVisited)
                    {
                        btn.Enabled = true;
                        btn.ForeColor = Color.Black;

                        if (cell.IsFlagged)
                        {
                            btn.Text = "F";
                            btn.BackColor = Color.Yellow;
                        }
                        else
                        {
                            btn.Text = "";
                            btn.BackColor = Color.LightGray;
                        }
                    }
                    else
                    {
                        btn.Enabled = false;

                        if (cell.IsBomb)
                        {
                            string bombPath = Path.Combine(Application.StartupPath, "Assets", "bomb.png");

                            btn.Text = "";
                            btn.BackColor = Color.White;
                            btn.ForeColor = Color.Black;

                            if (File.Exists(bombPath))
                            {
                                using (Image tempImage = Image.FromFile(bombPath))
                                {
                                    btn.BackgroundImage = new Bitmap(tempImage);
                                }

                                btn.BackgroundImageLayout = ImageLayout.Stretch;
                            }
                            else
                            {
                                btn.Text = "B";
                                btn.BackColor = Color.Red;
                                btn.ForeColor = Color.White;
                            }
                        }
                        else
                        {
                            btn.Text = cell.NumberOfBombNeighbors == 0
                                ? ""
                                : cell.NumberOfBombNeighbors.ToString();

                            btn.BackColor = Color.White;
                            btn.ForeColor = Color.Black;
                        }
                    }
                }
            }
        }

        private void UpdateScoreDisplay()
        {
            if (board == null || lblScoreValue == null)
            {
                return;
            }

            int revealedSafeCells = 0;

            for (int row = 0; row < board.Size; row++)
            {
                for (int column = 0; column < board.Size; column++)
                {
                    if (board.Cells[row, column].IsVisited && !board.Cells[row, column].IsBomb)
                    {
                        revealedSafeCells++;
                    }
                }
            }

            int secondsElapsed = Math.Max(1, (int)(DateTime.Now - startTime).TotalSeconds);
            int difficultyLevel = board.Difficulty;

            int score = (revealedSafeCells * 100 * difficultyLevel) / secondsElapsed;
            lblScoreValue.Text = score.ToString();
        }

        private void GameTimer_Tick(object? sender, EventArgs e)
        {
            if (lblStartTimeValue == null)
            {
                return;
            }

            TimeSpan elapsed = DateTime.Now - startTime;
            lblStartTimeValue.Text = elapsed.ToString(@"mm\:ss");
            UpdateScoreDisplay();
        }

        private void btnRestart_Click(object? sender, EventArgs e)
        {
            gameTimer?.Stop();

            FrmStartGame? startForm = Application.OpenForms.OfType<FrmStartGame>().FirstOrDefault();

            if (startForm != null)
            {
                startForm.Show();
            }
            else
            {
                new FrmStartGame().Show();
            }

            Close();
        }

        private void FrmGame_FormClosed(object? sender, FormClosedEventArgs e)
        {
            FrmStartGame? startForm = Application.OpenForms.OfType<FrmStartGame>().FirstOrDefault();

            if (startForm != null && !gameOver)
            {
                startForm.Show();
            }
        }
    }
}