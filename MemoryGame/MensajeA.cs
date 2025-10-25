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
    public partial class MensajeA : Form

    {
        private Timer temporizador;
        public MensajeA(string mensaje, int duracionSegundos)
        {
            InitializeComponent();

            lblMensaje.Text = mensaje;

            temporizador = new Timer();
            temporizador.Interval = duracionSegundos * 1000;
            temporizador.Tick += CerrarAutomaticamente;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void MensajeA_Load(object sender, EventArgs e)
        {
            temporizador.Start();
        }

        private void CerrarAutomaticamente(object sender, EventArgs e)
        {
            temporizador.Stop();
            this.Close(); 
        }
    }
}
