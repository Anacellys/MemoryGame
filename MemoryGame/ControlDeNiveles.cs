using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MemoryGame
{
    internal class ControlDeNiveles
    {
        // === Variables internas del juego ===
        private PictureBox primeraCarta = null;
        private PictureBox segundaCarta = null;
        private Image reverso;
        private int parejasEncontradas = 0;
        private int totalParejas;

        private List<Image> imagenesNivel;       
        private TableLayoutPanel tablero;       

        public ControlDeNiveles(TableLayoutPanel tb, List<Image> imagenes)
        {
            tablero = tb;
            imagenesNivel = imagenes;
        }

        public void IniciarNivel()
        {
            reverso = Properties.Resources.CARTASO;

            // 1. Duplicar imágenes para formar pares
            List<Image> imagenesTablero = new List<Image>();
            foreach (var img in imagenesNivel)
            {
                imagenesTablero.Add(img);
                imagenesTablero.Add(img);
            }

            // 2. Obtener los PictureBox del tablero
            var pictureBoxes = tablero.Controls.OfType<PictureBox>().ToList();
            totalParejas = imagenesNivel.Count;

            // 3. Verificar coincidencia entre imágenes y cartas
            if (pictureBoxes.Count != imagenesTablero.Count)
            {
                MessageBox.Show($"⚠️ Error: Hay {pictureBoxes.Count} cartas, pero {imagenesTablero.Count} imágenes duplicadas. Ajusta el tablero o las imágenes.");
                return;
            }//Borrar 

            Random r = new Random();
            imagenesTablero = imagenesTablero.OrderBy(x => r.Next()).ToList();

         
            for (int i = 0; i < pictureBoxes.Count; i++)
            {
                pictureBoxes[i].Image = reverso;
                pictureBoxes[i].Tag = imagenesTablero[i];
                pictureBoxes[i].Click += Carta_Click;
            }
        }

        // === Evento al hacer clic en una carta ===
        private async void Carta_Click(object sender, EventArgs e)
        {
           
            PictureBox carta = (PictureBox)sender;

            // Ignorar si ya está volteada o es la misma
            if (carta == primeraCarta || !carta.Enabled) return;

            carta.Image = (Image)carta.Tag;
            carta.Enabled = false;

            if (primeraCarta == null)
            {
                primeraCarta = carta;
            }
            else
            {
                segundaCarta = carta; segundaCarta.Enabled = true;

                
                CompararCartas();

            }
        }

        // === Lógica de comparación ===
        private void CompararCartas()
        {
            if (primeraCarta.Tag == segundaCarta.Tag)
            {
                parejasEncontradas++;

                if (parejasEncontradas == totalParejas)
                {
                    MessageBox.Show("🎉 ¡Felicidades! Has completado este nivel.", "Juego Terminado",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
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
    }
}
