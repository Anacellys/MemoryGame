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
    public partial class GameMomory : Form
    {
        public GameMomory()
        {
            InitializeComponent();
        }

        private void GameMomory_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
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

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            Home homeForm = new Home();
            homeForm.Show();
            this.Hide();
        }
    }
}
