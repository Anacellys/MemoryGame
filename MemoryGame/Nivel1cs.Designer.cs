namespace MemoryGame
{
    partial class Nivel1cs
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
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.tbNivel1 = new System.Windows.Forms.TableLayoutPanel();
            this.pic6 = new System.Windows.Forms.PictureBox();
            this.pic5 = new System.Windows.Forms.PictureBox();
            this.pic4 = new System.Windows.Forms.PictureBox();
            this.pic3 = new System.Windows.Forms.PictureBox();
            this.pic2 = new System.Windows.Forms.PictureBox();
            this.pic1 = new System.Windows.Forms.PictureBox();
            this.button1 = new System.Windows.Forms.Button();
            this.btnRein = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.tbNivel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pic6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic1)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.BackgroundImage = global::MemoryGame.Properties.Resources.EricCartman;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.Location = new System.Drawing.Point(39, 187);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(119, 107);
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Impact", 27.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(42, 118);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(116, 45);
            this.label1.TabIndex = 1;
            this.label1.Text = "Nivel 1";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // tbNivel1
            // 
            this.tbNivel1.BackColor = System.Drawing.Color.Transparent;
            this.tbNivel1.ColumnCount = 2;
            this.tbNivel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tbNivel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tbNivel1.Controls.Add(this.pic6, 1, 2);
            this.tbNivel1.Controls.Add(this.pic5, 0, 2);
            this.tbNivel1.Controls.Add(this.pic4, 1, 1);
            this.tbNivel1.Controls.Add(this.pic3, 0, 1);
            this.tbNivel1.Controls.Add(this.pic2, 1, 0);
            this.tbNivel1.Controls.Add(this.pic1, 0, 0);
            this.tbNivel1.Location = new System.Drawing.Point(284, 58);
            this.tbNivel1.Name = "tbNivel1";
            this.tbNivel1.RowCount = 3;
            this.tbNivel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tbNivel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tbNivel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 102F));
            this.tbNivel1.Size = new System.Drawing.Size(321, 319);
            this.tbNivel1.TabIndex = 2;
            this.tbNivel1.Paint += new System.Windows.Forms.PaintEventHandler(this.tbNivel1_Paint);
            // 
            // pic6
            // 
            this.pic6.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pic6.Location = new System.Drawing.Point(163, 219);
            this.pic6.Name = "pic6";
            this.pic6.Size = new System.Drawing.Size(121, 97);
            this.pic6.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pic6.TabIndex = 5;
            this.pic6.TabStop = false;
            this.pic6.Click += new System.EventHandler(this.pbCarta_Click);
            // 
            // pic5
            // 
            this.pic5.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pic5.Location = new System.Drawing.Point(3, 219);
            this.pic5.Name = "pic5";
            this.pic5.Size = new System.Drawing.Size(121, 97);
            this.pic5.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pic5.TabIndex = 4;
            this.pic5.TabStop = false;
            this.pic5.Click += new System.EventHandler(this.pbCarta_Click);
            // 
            // pic4
            // 
            this.pic4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pic4.Location = new System.Drawing.Point(163, 111);
            this.pic4.Name = "pic4";
            this.pic4.Size = new System.Drawing.Size(121, 102);
            this.pic4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pic4.TabIndex = 3;
            this.pic4.TabStop = false;
            this.pic4.Click += new System.EventHandler(this.pbCarta_Click);
            // 
            // pic3
            // 
            this.pic3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pic3.Location = new System.Drawing.Point(3, 111);
            this.pic3.Name = "pic3";
            this.pic3.Size = new System.Drawing.Size(121, 102);
            this.pic3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pic3.TabIndex = 2;
            this.pic3.TabStop = false;
            this.pic3.Click += new System.EventHandler(this.pbCarta_Click);
            // 
            // pic2
            // 
            this.pic2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pic2.Location = new System.Drawing.Point(163, 3);
            this.pic2.Name = "pic2";
            this.pic2.Size = new System.Drawing.Size(121, 102);
            this.pic2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pic2.TabIndex = 1;
            this.pic2.TabStop = false;
            this.pic2.Click += new System.EventHandler(this.pbCarta_Click);
            // 
            // pic1
            // 
            this.pic1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pic1.Location = new System.Drawing.Point(3, 3);
            this.pic1.Name = "pic1";
            this.pic1.Size = new System.Drawing.Size(121, 102);
            this.pic1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pic1.TabIndex = 0;
            this.pic1.TabStop = false;
            this.pic1.Click += new System.EventHandler(this.pbCarta_Click);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.OrangeRed;
            this.button1.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.button1.Location = new System.Drawing.Point(637, 37);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(125, 39);
            this.button1.TabIndex = 3;
            this.button1.Text = "Siguiente";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnRein
            // 
            this.btnRein.BackColor = System.Drawing.Color.MediumTurquoise;
            this.btnRein.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRein.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnRein.Location = new System.Drawing.Point(637, 105);
            this.btnRein.Name = "btnRein";
            this.btnRein.Size = new System.Drawing.Size(125, 39);
            this.btnRein.TabIndex = 4;
            this.btnRein.Text = "Reiniciar";
            this.btnRein.UseVisualStyleBackColor = false;
            this.btnRein.Click += new System.EventHandler(this.btnRein_Click);
            // 
            // Nivel1cs
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::MemoryGame.Properties.Resources.FondoJuego;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnRein);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.tbNivel1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pictureBox1);
            this.Name = "Nivel1cs";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Nivel1cs";
            this.Load += new System.EventHandler(this.Nivel1cs_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.tbNivel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pic6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TableLayoutPanel tbNivel1;
        private System.Windows.Forms.PictureBox pic6;
        private System.Windows.Forms.PictureBox pic5;
        private System.Windows.Forms.PictureBox pic4;
        private System.Windows.Forms.PictureBox pic3;
        private System.Windows.Forms.PictureBox pic2;
        private System.Windows.Forms.PictureBox pic1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button btnRein;
    }
}