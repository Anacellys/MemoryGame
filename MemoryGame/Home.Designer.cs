namespace MemoryGame
{
    partial class Home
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
            this.label1 = new System.Windows.Forms.Label();
            this.btnNvl1 = new System.Windows.Forms.Button();
            this.btnNvl2 = new System.Windows.Forms.Button();
            this.btn = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Impact", 24F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label1.Location = new System.Drawing.Point(314, 100);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(210, 39);
            this.label1.TabIndex = 0;
            this.label1.Text = "Memory Game ";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // btnNvl1
            // 
            this.btnNvl1.AutoSize = true;
            this.btnNvl1.BackColor = System.Drawing.Color.Red;
            this.btnNvl1.Location = new System.Drawing.Point(136, 203);
            this.btnNvl1.Name = "btnNvl1";
            this.btnNvl1.Size = new System.Drawing.Size(115, 56);
            this.btnNvl1.TabIndex = 3;
            this.btnNvl1.Text = "Nivel1";
            this.btnNvl1.UseVisualStyleBackColor = false;
            this.btnNvl1.Click += new System.EventHandler(this.button3_Click);
            // 
            // btnNvl2
            // 
            this.btnNvl2.AutoSize = true;
            this.btnNvl2.BackColor = System.Drawing.Color.Lime;
            this.btnNvl2.Location = new System.Drawing.Point(347, 193);
            this.btnNvl2.Name = "btnNvl2";
            this.btnNvl2.Size = new System.Drawing.Size(115, 56);
            this.btnNvl2.TabIndex = 4;
            this.btnNvl2.Text = "Nivel 2";
            this.btnNvl2.UseVisualStyleBackColor = false;
            this.btnNvl2.Click += new System.EventHandler(this.btnNvl2_Click);
            // 
            // btn
            // 
            this.btn.AutoSize = true;
            this.btn.BackColor = System.Drawing.Color.Orange;
            this.btn.Location = new System.Drawing.Point(539, 193);
            this.btn.Name = "btn";
            this.btn.Size = new System.Drawing.Size(115, 56);
            this.btn.TabIndex = 6;
            this.btn.Text = "Nivel 3";
            this.btn.UseVisualStyleBackColor = false;
            this.btn.Click += new System.EventHandler(this.btn_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.Location = new System.Drawing.Point(186, 356);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(210, 50);
            this.pictureBox1.TabIndex = 9;
            this.pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox2.BackgroundImage = global::MemoryGame.Properties.Resources.person;
            this.pictureBox2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox2.Location = new System.Drawing.Point(173, 265);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(499, 284);
            this.pictureBox2.TabIndex = 7;
            this.pictureBox2.TabStop = false;
            // 
            // Home
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.MidnightBlue;
            this.BackgroundImage = global::MemoryGame.Properties.Resources.nieve;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.btn);
            this.Controls.Add(this.btnNvl2);
            this.Controls.Add(this.btnNvl1);
            this.Controls.Add(this.label1);
            this.Cursor = System.Windows.Forms.Cursors.Hand;
            this.DoubleBuffered = true;
            this.Name = "Home";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Home";
            this.Load += new System.EventHandler(this.Home_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnNvl1;
        private System.Windows.Forms.Button btnNvl2;
        private System.Windows.Forms.Button btn;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
    }
}