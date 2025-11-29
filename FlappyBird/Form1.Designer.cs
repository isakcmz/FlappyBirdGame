namespace FlappyBird
{
    partial class Form1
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            pictureBoxZemin = new PictureBox();
            pictureBoxKus = new PictureBox();
            pictureBoxEngelUst = new PictureBox();
            pictureBoxEngelAlt = new PictureBox();
            label1 = new Label();
            labelScore = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
            labelGameOver = new Label();
            pictureBoxOyna = new PictureBox();
            label2 = new Label();
            labelEniyiSkor = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBoxZemin).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxKus).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxEngelUst).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxEngelAlt).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxOyna).BeginInit();
            SuspendLayout();
            // 
            // pictureBoxZemin
            // 
            pictureBoxZemin.Dock = DockStyle.Bottom;
            pictureBoxZemin.Image = (Image)resources.GetObject("pictureBoxZemin.Image");
            pictureBoxZemin.Location = new Point(0, 457);
            pictureBoxZemin.Name = "pictureBoxZemin";
            pictureBoxZemin.Size = new Size(448, 62);
            pictureBoxZemin.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBoxZemin.TabIndex = 0;
            pictureBoxZemin.TabStop = false;
            // 
            // pictureBoxKus
            // 
            pictureBoxKus.Image = (Image)resources.GetObject("pictureBoxKus.Image");
            pictureBoxKus.Location = new Point(23, 78);
            pictureBoxKus.Name = "pictureBoxKus";
            pictureBoxKus.Size = new Size(64, 47);
            pictureBoxKus.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxKus.TabIndex = 1;
            pictureBoxKus.TabStop = false;
            // 
            // pictureBoxEngelUst
            // 
            pictureBoxEngelUst.Image = (Image)resources.GetObject("pictureBoxEngelUst.Image");
            pictureBoxEngelUst.Location = new Point(341, 0);
            pictureBoxEngelUst.Name = "pictureBoxEngelUst";
            pictureBoxEngelUst.Size = new Size(53, 150);
            pictureBoxEngelUst.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBoxEngelUst.TabIndex = 2;
            pictureBoxEngelUst.TabStop = false;
            // 
            // pictureBoxEngelAlt
            // 
            pictureBoxEngelAlt.Image = (Image)resources.GetObject("pictureBoxEngelAlt.Image");
            pictureBoxEngelAlt.Location = new Point(341, 308);
            pictureBoxEngelAlt.Name = "pictureBoxEngelAlt";
            pictureBoxEngelAlt.Size = new Size(53, 150);
            pictureBoxEngelAlt.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBoxEngelAlt.TabIndex = 3;
            pictureBoxEngelAlt.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.FromArgb(222, 216, 149);
            label1.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 162);
            label1.Location = new Point(12, 485);
            label1.Name = "label1";
            label1.Size = new Size(75, 25);
            label1.TabIndex = 4;
            label1.Text = "SCORE :";
            label1.Visible = false;
            // 
            // labelScore
            // 
            labelScore.AutoSize = true;
            labelScore.BackColor = Color.FromArgb(222, 216, 149);
            labelScore.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 162);
            labelScore.Location = new Point(88, 485);
            labelScore.Name = "labelScore";
            labelScore.Size = new Size(22, 25);
            labelScore.TabIndex = 5;
            labelScore.Text = "0";
            labelScore.Visible = false;
            // 
            // timer1
            // 
            timer1.Enabled = true;
            timer1.Interval = 20;
            timer1.Tick += timer1_Tick;
            // 
            // labelGameOver
            // 
            labelGameOver.AutoSize = true;
            labelGameOver.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 162);
            labelGameOver.ForeColor = Color.Indigo;
            labelGameOver.Location = new Point(95, 197);
            labelGameOver.Name = "labelGameOver";
            labelGameOver.Size = new Size(256, 50);
            labelGameOver.TabIndex = 6;
            labelGameOver.Text = "GAME OVER !";
            labelGameOver.Visible = false;
            // 
            // pictureBoxOyna
            // 
            pictureBoxOyna.Cursor = Cursors.Hand;
            pictureBoxOyna.Image = (Image)resources.GetObject("pictureBoxOyna.Image");
            pictureBoxOyna.Location = new Point(186, 332);
            pictureBoxOyna.Name = "pictureBoxOyna";
            pictureBoxOyna.Size = new Size(69, 66);
            pictureBoxOyna.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxOyna.TabIndex = 7;
            pictureBoxOyna.TabStop = false;
            pictureBoxOyna.Click += pictureBoxOyna_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(160, 247);
            label2.Name = "label2";
            label2.Size = new Size(84, 20);
            label2.TabIndex = 8;
            label2.Text = "En İyi Skor :";
            label2.Visible = false;
            // 
            // labelEniyiSkor
            // 
            labelEniyiSkor.AutoSize = true;
            labelEniyiSkor.Location = new Point(244, 247);
            labelEniyiSkor.Name = "labelEniyiSkor";
            labelEniyiSkor.Size = new Size(17, 20);
            labelEniyiSkor.TabIndex = 9;
            labelEniyiSkor.Text = "0";
            labelEniyiSkor.Visible = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(113, 197, 207);
            ClientSize = new Size(448, 519);
            Controls.Add(labelEniyiSkor);
            Controls.Add(label2);
            Controls.Add(pictureBoxOyna);
            Controls.Add(labelGameOver);
            Controls.Add(labelScore);
            Controls.Add(label1);
            Controls.Add(pictureBoxEngelAlt);
            Controls.Add(pictureBoxEngelUst);
            Controls.Add(pictureBoxKus);
            Controls.Add(pictureBoxZemin);
            ForeColor = SystemColors.ControlText;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Flappy Bird";
            Load += Form1_Load;
            KeyDown += Form1_KeyDown;
            KeyUp += Form1_KeyUp;
            ((System.ComponentModel.ISupportInitialize)pictureBoxZemin).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxKus).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxEngelUst).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxEngelAlt).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxOyna).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBoxZemin;
        private PictureBox pictureBoxKus;
        private PictureBox pictureBoxEngelUst;
        private PictureBox pictureBoxEngelAlt;
        private Label label1;
        private System.Windows.Forms.Timer timer1;
        public Label labelScore;
        private Label labelGameOver;
        private PictureBox pictureBoxOyna;
        private Label label2;
        private Label labelEniyiSkor;
    }
}
