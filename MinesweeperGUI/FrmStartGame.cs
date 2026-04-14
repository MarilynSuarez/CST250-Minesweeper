using System;
using System.Windows.Forms;

namespace MinesweeperGUI
{
    public partial class FrmStartGame : Form
    {
        public FrmStartGame()
        {
            InitializeComponent();

            lblSize.Text = "Size: " + trkSize.Value.ToString();
            lblDifficulty.Text = "Difficulty: " + trkDifficulty.Value.ToString() + "%";
        }

        private void trkSize_Scroll(object sender, EventArgs e)
        {
            lblSize.Text = "Size: " + trkSize.Value.ToString();
        }

        private void trkDifficulty_Scroll(object sender, EventArgs e)
        {
            lblDifficulty.Text = "Difficulty: " + trkDifficulty.Value.ToString() + "%";
        }

        private void btnPlay_Click(object sender, EventArgs e)
        {
            int size = trkSize.Value;
            int difficulty = trkDifficulty.Value;

            FrmGame gameForm = new FrmGame(size, difficulty);
            gameForm.Show();

            this.Hide();
        }

        private void label3_Click(object sender, EventArgs e)
        {
        }
    }
}
