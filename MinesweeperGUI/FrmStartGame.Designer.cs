namespace MinesweeperGUI
{
    partial class FrmStartGame
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            trkSize = new TrackBar();
            lblDifficulty = new Label();
            trkDifficulty = new TrackBar();
            btnPlay = new Button();
            lblSize = new Label();
            ((System.ComponentModel.ISupportInitialize)trkSize).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trkDifficulty).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(32, 19);
            label1.Name = "label1";
            label1.Size = new Size(128, 20);
            label1.TabIndex = 0;
            label1.Text = "Play Minesweeper";
            // 
            // trkSize
            // 
            trkSize.Location = new Point(32, 103);
            trkSize.Maximum = 12;
            trkSize.Minimum = 5;
            trkSize.Name = "trkSize";
            trkSize.Size = new Size(130, 56);
            trkSize.TabIndex = 1;
            trkSize.Value = 8;
            // 
            // lblDifficulty
            // 
            lblDifficulty.AutoSize = true;
            lblDifficulty.Location = new Point(32, 182);
            lblDifficulty.Name = "lblDifficulty";
            lblDifficulty.Size = new Size(104, 20);
            lblDifficulty.TabIndex = 2;
            lblDifficulty.Text = "Difficulty: 10%";
            // 
            // trkDifficulty
            // 
            trkDifficulty.Location = new Point(32, 230);
            trkDifficulty.Maximum = 25;
            trkDifficulty.Minimum = 5;
            trkDifficulty.Name = "trkDifficulty";
            trkDifficulty.Size = new Size(130, 56);
            trkDifficulty.TabIndex = 3;
            trkDifficulty.Value = 10;
            // 
            // btnPlay
            // 
            btnPlay.Location = new Point(143, 319);
            btnPlay.Name = "btnPlay";
            btnPlay.Size = new Size(94, 29);
            btnPlay.TabIndex = 4;
            btnPlay.Text = "Play";
            btnPlay.UseVisualStyleBackColor = true;
            btnPlay.Click += btnPlay_Click;
            // 
            // lblSize
            // 
            lblSize.AutoSize = true;
            lblSize.Location = new Point(32, 67);
            lblSize.Name = "lblSize";
            lblSize.Size = new Size(51, 20);
            lblSize.TabIndex = 5;
            lblSize.Text = "Size: 8";
            // 
            // FrmStartGame
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblSize);
            Controls.Add(btnPlay);
            Controls.Add(trkDifficulty);
            Controls.Add(lblDifficulty);
            Controls.Add(trkSize);
            Controls.Add(label1);
            Name = "FrmStartGame";
            Text = "Start New Game";
            ((System.ComponentModel.ISupportInitialize)trkSize).EndInit();
            ((System.ComponentModel.ISupportInitialize)trkDifficulty).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TrackBar trkSize;
        private Label lblDifficulty;
        private TrackBar trkDifficulty;
        private Button btnPlay;
        private Label lblSize;
    }
}
