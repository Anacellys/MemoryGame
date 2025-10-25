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
    public partial class Nivel2 : Form
    {
        PictureBox primeraCarta = null;
        PictureBox segundaCarta = null;
        Image reverso;
        private bool esperando = false;
        private int parejasEncontradas = 0;
        private int totalParejas;

       
        public Nivel2()
        {
            InitializeComponent();
        }


        private void Nivel2cs_Load(object sender, EventArgs e)
        {

            reverso = Properties.Resources.CARTASO;
            List<Image> imagenesUnicas = new List<Image>()
            {
                Properties.Resources.kkenny,
                Properties.Resources._4kenny,
                Properties.Resources._3Kenny,
                Properties.Resources.kenn,
            };

            List<Image> imagenesTablero = new List<Image>();
            foreach (var img in imagenesUnicas)
            {
                imagenesTablero.Add(img);
                imagenesTablero.Add(img);
            }

            var pictureBoxes = tbNivel2.Controls.OfType<PictureBox>().ToList();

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


        private void pictureBox1_Click(object sender, EventArgs e)
        {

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
                    MensajeA mensaje = new MensajeA( " ¡Felicidades! Has completado el Nivel", 3  );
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

        private void tbNivel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Nivel3 nivel3 = new Nivel3();
            nivel3.ShowDialog();
            this.Hide();
        }

        private void btnRein_Click(object sender, EventArgs e)
        {
            Nivel2 reinNivel = new Nivel2();
            reinNivel.Show();
            this.Close();
        }
    }
}
