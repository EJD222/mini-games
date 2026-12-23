namespace DropAndCatchGame
{
    partial class DropAndCatchMainGame
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DropAndCatchMainGame));
            this.txtScore = new System.Windows.Forms.Label();
            this.txtMiss = new System.Windows.Forms.Label();
            this.GameTimer = new System.Windows.Forms.Timer(this.components);
            this.Player = new System.Windows.Forms.PictureBox();
            this.ItemCatch3 = new System.Windows.Forms.PictureBox();
            this.ItemCatch2 = new System.Windows.Forms.PictureBox();
            this.ItemCatch1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.Player)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ItemCatch3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ItemCatch2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ItemCatch1)).BeginInit();
            this.SuspendLayout();
            // 
            // txtScore
            // 
            this.txtScore.AutoSize = true;
            this.txtScore.BackColor = System.Drawing.Color.Transparent;
            this.txtScore.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.txtScore.Font = new System.Drawing.Font("Soft Marshmallow", 20.25F);
            this.txtScore.ForeColor = System.Drawing.Color.Black;
            this.txtScore.Location = new System.Drawing.Point(104, 27);
            this.txtScore.Name = "txtScore";
            this.txtScore.Size = new System.Drawing.Size(27, 29);
            this.txtScore.TabIndex = 4;
            this.txtScore.Text = "0";
            // 
            // txtMiss
            // 
            this.txtMiss.AutoSize = true;
            this.txtMiss.BackColor = System.Drawing.Color.Transparent;
            this.txtMiss.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.txtMiss.Font = new System.Drawing.Font("Soft Marshmallow", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMiss.ForeColor = System.Drawing.Color.Black;
            this.txtMiss.Location = new System.Drawing.Point(488, 27);
            this.txtMiss.Name = "txtMiss";
            this.txtMiss.Size = new System.Drawing.Size(27, 29);
            this.txtMiss.TabIndex = 5;
            this.txtMiss.Text = "0";
            // 
            // GameTimer
            // 
            this.GameTimer.Enabled = true;
            this.GameTimer.Interval = 20;
            this.GameTimer.Tick += new System.EventHandler(this.MainGameTimerEvent);
            // 
            // Player
            // 
            this.Player.BackColor = System.Drawing.Color.Transparent;
            this.Player.Image = global::DropAndCatchGame.Properties.Resources.StandardPan;
            this.Player.Location = new System.Drawing.Point(222, 521);
            this.Player.Name = "Player";
            this.Player.Size = new System.Drawing.Size(85, 80);
            this.Player.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.Player.TabIndex = 3;
            this.Player.TabStop = false;
            // 
            // ItemCatch3
            // 
            this.ItemCatch3.BackColor = System.Drawing.Color.Transparent;
            this.ItemCatch3.Cursor = System.Windows.Forms.Cursors.Default;
            this.ItemCatch3.Image = ((System.Drawing.Image)(resources.GetObject("ItemCatch3.Image")));
            this.ItemCatch3.Location = new System.Drawing.Point(384, 105);
            this.ItemCatch3.Name = "ItemCatch3";
            this.ItemCatch3.Size = new System.Drawing.Size(55, 60);
            this.ItemCatch3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.ItemCatch3.TabIndex = 2;
            this.ItemCatch3.TabStop = false;
            this.ItemCatch3.Tag = "ItemsToCatch";
            // 
            // ItemCatch2
            // 
            this.ItemCatch2.BackColor = System.Drawing.Color.Transparent;
            this.ItemCatch2.Image = ((System.Drawing.Image)(resources.GetObject("ItemCatch2.Image")));
            this.ItemCatch2.Location = new System.Drawing.Point(239, 105);
            this.ItemCatch2.Name = "ItemCatch2";
            this.ItemCatch2.Size = new System.Drawing.Size(55, 60);
            this.ItemCatch2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.ItemCatch2.TabIndex = 1;
            this.ItemCatch2.TabStop = false;
            this.ItemCatch2.Tag = "ItemsToCatch";
            // 
            // ItemCatch1
            // 
            this.ItemCatch1.BackColor = System.Drawing.Color.Transparent;
            this.ItemCatch1.Image = ((System.Drawing.Image)(resources.GetObject("ItemCatch1.Image")));
            this.ItemCatch1.Location = new System.Drawing.Point(93, 105);
            this.ItemCatch1.Name = "ItemCatch1";
            this.ItemCatch1.Size = new System.Drawing.Size(55, 60);
            this.ItemCatch1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.ItemCatch1.TabIndex = 0;
            this.ItemCatch1.TabStop = false;
            this.ItemCatch1.Tag = "ItemsToCatch";
            // 
            // DropAndCatchMainGame
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.BackgroundImage = global::DropAndCatchGame.Properties.Resources.GudetamaBackground;
            this.ClientSize = new System.Drawing.Size(529, 601);
            this.Controls.Add(this.txtMiss);
            this.Controls.Add(this.txtScore);
            this.Controls.Add(this.Player);
            this.Controls.Add(this.ItemCatch3);
            this.Controls.Add(this.ItemCatch2);
            this.Controls.Add(this.ItemCatch1);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "DropAndCatchMainGame";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Catching Gudetama";
            this.Load += new System.EventHandler(this.DropAndCatch_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.KeyIsDown);
            this.KeyUp += new System.Windows.Forms.KeyEventHandler(this.KeyIsUp);
            ((System.ComponentModel.ISupportInitialize)(this.Player)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ItemCatch3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ItemCatch2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ItemCatch1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox ItemCatch1;
        private System.Windows.Forms.PictureBox ItemCatch2;
        private System.Windows.Forms.PictureBox ItemCatch3;
        private System.Windows.Forms.PictureBox Player;
        private System.Windows.Forms.Label txtScore;
        private System.Windows.Forms.Label txtMiss;
        private System.Windows.Forms.Timer GameTimer;
    }
}

