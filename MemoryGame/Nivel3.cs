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
    public partial class Nivel3 : Form
    {

        PictureBox primeraCarta = null;
        PictureBox segundaCarta = null;
        Image reverso;
        private bool esperando = false;
        private int parejasEncontradas = 0;
        private int totalParejas;

        public Nivel3()
        {
            InitializeComponent();
        }

        private void Nivel3_Load(object sender, EventArgs e)
        {
            reverso = Properties.Resources.CARTASO;
            List<Image> imagenesUnicas = new List<Image>()
            {
                Properties.Resources.c6df5615646912e3b7e42b8e55a669c9,
                Properties.Resources._133_1338825_park,
                Properties.Resources.other_alter_egos_tron_kyle_cc,
                Properties.Resources._212217, 
                Properties.Resources.KennyMcCormick,
                Properties.Resources.other_alter_egos_cartmanburger_kyle_cc,
            };

            List<Image> imagenesTablero = new List<Image>();
            foreach (var img in imagenesUnicas)
            {
                imagenesTablero.Add(img);
                imagenesTablero.Add(img);
            }

            var pictureBoxes = tbNivel3.Controls.OfType<PictureBox>().ToList();

            totalParejas = imagenesUnicas.Count;
            Random r = new Random();
            imagenesTablero = imagenesTablero.OrderBy(x => r.Next()).ToList();

            for (int i = 0; i < pictureBoxes.Count; i++)
            {
                pictureBoxes[i].Image = reverso;
                pictureBoxes[i].Tag = imagenesTablero[i];
                pictureBoxes[i].Click += pbCarta_Click;
            }
        }


        private async void pbCarta_Click(object sender, EventArgs e)
        {
            if (esperando) return;

            PictureBox carta = (PictureBox)sender;

            if (carta == primeraCarta || !carta.Enabled) return;

            carta.Image = (Image)carta.Tag;
            carta.Enabled = false;

            if (primeraCarta == null)
            {
                primeraCarta = carta;
            }
            else
            {

                segundaCarta = carta;
                esperando = true;
                await Task.Delay(800);
                compararCartas();
                esperando = false;
            }
        }


        private void compararCartas()
        {
            if (primeraCarta.Tag == segundaCarta.Tag)
            {
                parejasEncontradas++;
                if (parejasEncontradas == totalParejas)
                {
                    MensajeA mensaje = new MensajeA(" ¡Felicidades! Has completado el Nivel", 3);
                    mensaje.Show();
                }
            }
            else
            {
                primeraCarta.Image = reverso;
                segundaCarta.Image = reverso;

                primeraCarta.Enabled = true;
                segundaCarta.Enabled = true;
            }
            primeraCarta = null;
            segundaCarta = null;
        }

        private void pictureBox13_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {

        }

        private void Nivel3_Load_1(object sender, EventArgs e)
        {

        }

        private void pictureBox9_Click_1(object sender, EventArgs e)
        {

        }

        private void btnRein_Click(object sender, EventArgs e)
        {
            Nivel3 reinNivel = new Nivel3();
            reinNivel.Show();
            this.Close();
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            Home reinNivel = new Home();
            reinNivel.Show();
            this.Close();
        }
    }
}
