using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MemoryGame
{
    public partial class Home : Form
    {
        public Home()
        {
            InitializeComponent();
        }

        private void Home_Load(object sender, EventArgs e)
        {

        }
        private void SetupBackgroundOverlay()
        {
            Panel overlayPanel = new Panel();
            overlayPanel.Dock = DockStyle.Fill;
            int alphaValue = 150;
            overlayPanel.BackColor = Color.FromArgb(alphaValue, 0, 0, 0);
            this.Controls.Add(overlayPanel);

            overlayPanel.SendToBack();


        }

        private void label1_Click(object sender, EventArgs e)
        {
            
        }

        private void button3_Click(object sender, EventArgs e)
        {
          Nivel1cs n1 = new Nivel1cs();
            n1.Show();
            this.Hide();
        }

        private void btnNvl2_Click(object sender, EventArgs e)
        {
            Nivel2 nivel2 = new Nivel2();
            nivel2.Show();
            this.Hide();
        }

        private void btn_Click(object sender, EventArgs e)
        {
            Nivel3 nivel3 = new Nivel3();
            nivel3.Show();
            this.Hide();
        }
    }
}
