using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace VisorDeImagenes
{
    public partial class Form1 : Form
    {
        private string[] archivosImagen;
        private int indiceActual = 0;
        private string carpetaImagenes = @"C:\Users\admin\Pictures"; 
        private Image imagenOriginal;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            if (Directory.Exists(carpetaImagenes))
            {
                archivosImagen = Directory.GetFiles(carpetaImagenes, "*.*")
                    .Where(f => f.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase)
                             || f.EndsWith(".png", StringComparison.OrdinalIgnoreCase)
                             || f.EndsWith(".bmp", StringComparison.OrdinalIgnoreCase))
                    .ToArray();

                if (archivosImagen.Length > 0)
                {
                    comboBox1.Items.AddRange(archivosImagen.Select(f => Path.GetFileName(f)).ToArray());
                    comboBox1.SelectedIndex = 0;
                    CargarImagen(0);
                }
            }
            else
            {
                MessageBox.Show("El directorio de imágenes no existe.");
            }
        }

        private void CargarImagen(int indice)
        {
            if (archivosImagen == null || archivosImagen.Length == 0) return;

            indiceActual = indice;
            imagenOriginal = Image.FromFile(archivosImagen[indice]);
            MostrarImagen();

            comboBox1.SelectedIndex = indice;
            toolStripStatusLabel1.Text = archivosImagen[indice];
        }

        private void MostrarImagen()
        {
            if (imagenOriginal == null) return;

            if (checkBoxGrises.Checked)
            {
                pictureBox1.Image = ConvertirAGrises(imagenOriginal);
            }
            else
            {
                pictureBox1.Image = new Bitmap(imagenOriginal);
            }
        }

        private Bitmap ConvertirAGrises(Image img)
        {
            Bitmap bmp = new Bitmap(img.Width, img.Height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                var cm = new System.Drawing.Imaging.ColorMatrix(new float[][]
                {
                    new float[]{0.3f,0.3f,0.3f,0,0},
                    new float[]{0.59f,0.59f,0.59f,0,0},
                    new float[]{0.11f,0.11f,0.11f,0,0},
                    new float[]{0,0,0,1,0},
                    new float[]{0,0,0,0,1}
                });

                var ia = new System.Drawing.Imaging.ImageAttributes();
                ia.SetColorMatrix(cm);

                g.DrawImage(img, new Rectangle(0, 0, img.Width, img.Height),
                    0, 0, img.Width, img.Height, GraphicsUnit.Pixel, ia);
            }
            return bmp;
        }

        private void btnAnterior_Click(object sender, EventArgs e)
        {
            if (indiceActual > 0)
                CargarImagen(indiceActual - 1);
        }

        private void btnSiguiente_Click(object sender, EventArgs e)
        {
            if (indiceActual < archivosImagen.Length - 1)
                CargarImagen(indiceActual + 1);
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            CargarImagen(comboBox1.SelectedIndex);
        }

        private void checkBoxNormal_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxNormal.Checked)
            {
                checkBoxGrises.Checked = false;
                MostrarImagen();
            }
        }

        private void checkBoxGrises_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxGrises.Checked)
            {
                checkBoxNormal.Checked = false;
                MostrarImagen();
            }
        }

        private void radioButtonCentrada_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButtonCentrada.Checked)
                pictureBox1.SizeMode = PictureBoxSizeMode.CenterImage;
        }

        private void radioButtonAjustar_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButtonAjustar.Checked)
                pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
        }

        private void radioButtonZoom_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButtonZoom.Checked)
                pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
        }

        private void guardarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (pictureBox1.Image != null)
            {
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "Imagen JPG|*.jpg|Imagen PNG|*.png";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    pictureBox1.Image.Save(sfd.FileName);
                }
            }
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void girarIzquierdaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (pictureBox1.Image != null)
            {
                pictureBox1.Image.RotateFlip(RotateFlipType.Rotate270FlipNone);
                pictureBox1.Refresh();
            }
        }

        private void girarDerechaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (pictureBox1.Image != null)
            {
                pictureBox1.Image.RotateFlip(RotateFlipType.Rotate90FlipNone);
                pictureBox1.Refresh();
            }
        }

        private void copiarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (pictureBox1.Image != null)
            {
                Clipboard.SetImage(pictureBox1.Image);
            }
        }
    }
}
