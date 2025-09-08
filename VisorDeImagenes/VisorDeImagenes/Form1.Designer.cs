using System.Drawing;
using System.Windows.Forms;

namespace VisorDeImagenes
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private PictureBox pictureBox1;
        private ComboBox comboBox1;
        private Button btnAnterior;
        private Button btnSiguiente;
        private GroupBox groupBoxVision;
        private CheckBox checkBoxNormal;
        private CheckBox checkBoxGrises;
        private GroupBox groupBoxTamaño;
        private RadioButton radioButtonCentrada;
        private RadioButton radioButtonAjustar;
        private RadioButton radioButtonZoom;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel toolStripStatusLabel1;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem archivoToolStripMenuItem;
        private ToolStripMenuItem guardarToolStripMenuItem;
        private ToolStripMenuItem salirToolStripMenuItem;
        private ToolStripMenuItem visionToolStripMenuItem;
        private ToolStripMenuItem tamañoToolStripMenuItem;
        private ContextMenuStrip contextMenuStrip1;
        private ToolStripMenuItem girarIzquierdaToolStripMenuItem;
        private ToolStripMenuItem girarDerechaToolStripMenuItem;
        private ToolStripMenuItem copiarToolStripMenuItem;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            pictureBox1 = new PictureBox();
            comboBox1 = new ComboBox();
            btnAnterior = new Button();
            btnSiguiente = new Button();
            groupBoxVision = new GroupBox();
            checkBoxNormal = new CheckBox();
            checkBoxGrises = new CheckBox();
            groupBoxTamaño = new GroupBox();
            radioButtonCentrada = new RadioButton();
            radioButtonAjustar = new RadioButton();
            radioButtonZoom = new RadioButton();
            statusStrip1 = new StatusStrip();
            toolStripStatusLabel1 = new ToolStripStatusLabel();
            menuStrip1 = new MenuStrip();
            archivoToolStripMenuItem = new ToolStripMenuItem();
            guardarToolStripMenuItem = new ToolStripMenuItem();
            salirToolStripMenuItem = new ToolStripMenuItem();
            visionToolStripMenuItem = new ToolStripMenuItem();
            tamañoToolStripMenuItem = new ToolStripMenuItem();
            contextMenuStrip1 = new ContextMenuStrip(components);
            girarIzquierdaToolStripMenuItem = new ToolStripMenuItem();
            girarDerechaToolStripMenuItem = new ToolStripMenuItem();
            copiarToolStripMenuItem = new ToolStripMenuItem();

            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            groupBoxVision.SuspendLayout();
            groupBoxTamaño.SuspendLayout();
            statusStrip1.SuspendLayout();
            menuStrip1.SuspendLayout();
            contextMenuStrip1.SuspendLayout();
            SuspendLayout();

            // pictureBox1
            pictureBox1.Location = new Point(12, 50);
            pictureBox1.Size = new Size(500, 300);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.ContextMenuStrip = contextMenuStrip1;

            // comboBox1
            comboBox1.Location = new Point(12, 360);
            comboBox1.Size = new Size(300, 23);
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;

            // btnAnterior
            btnAnterior.Text = "Anterior";
            btnAnterior.Location = new Point(320, 360);
            btnAnterior.Click += btnAnterior_Click;

            // btnSiguiente
            btnSiguiente.Text = "Siguiente";
            btnSiguiente.Location = new Point(400, 360);
            btnSiguiente.Click += btnSiguiente_Click;

            // groupBoxVision
            groupBoxVision.Text = "Visión";
            groupBoxVision.Location = new Point(520, 50);
            groupBoxVision.Size = new Size(200, 80);
            groupBoxVision.Controls.Add(checkBoxNormal);
            groupBoxVision.Controls.Add(checkBoxGrises);

            // checkBoxNormal
            checkBoxNormal.Text = "Normal";
            checkBoxNormal.Location = new Point(10, 20);
            checkBoxNormal.Checked = true;
            checkBoxNormal.CheckedChanged += checkBoxNormal_CheckedChanged;

            // checkBoxGrises
            checkBoxGrises.Text = "Escala de grises";
            checkBoxGrises.Location = new Point(10, 45);
            checkBoxGrises.CheckedChanged += checkBoxGrises_CheckedChanged;

            // groupBoxTamaño
            groupBoxTamaño.Text = "Tamaño";
            groupBoxTamaño.Location = new Point(520, 150);
            groupBoxTamaño.Size = new Size(200, 100);
            groupBoxTamaño.Controls.Add(radioButtonCentrada);
            groupBoxTamaño.Controls.Add(radioButtonAjustar);
            groupBoxTamaño.Controls.Add(radioButtonZoom);

            // radioButtonCentrada
            radioButtonCentrada.Text = "Centrada";
            radioButtonCentrada.Location = new Point(10, 20);
            radioButtonCentrada.CheckedChanged += radioButtonCentrada_CheckedChanged;

            // radioButtonAjustar
            radioButtonAjustar.Text = "Ajustar";
            radioButtonAjustar.Location = new Point(10, 45);
            radioButtonAjustar.CheckedChanged += radioButtonAjustar_CheckedChanged;

            // radioButtonZoom
            radioButtonZoom.Text = "Zoom";
            radioButtonZoom.Location = new Point(10, 70);
            radioButtonZoom.Checked = true;
            radioButtonZoom.CheckedChanged += radioButtonZoom_CheckedChanged;

            // statusStrip1
            statusStrip1.Items.Add(toolStripStatusLabel1);
            statusStrip1.Location = new Point(0, 430);

            // menuStrip1
            menuStrip1.Items.AddRange(new ToolStripItem[] {
                archivoToolStripMenuItem, visionToolStripMenuItem, tamañoToolStripMenuItem
            });
            menuStrip1.Location = new Point(0, 0);

            // archivoToolStripMenuItem
            archivoToolStripMenuItem.Text = "Archivo";
            archivoToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] {
                guardarToolStripMenuItem, salirToolStripMenuItem
            });

            guardarToolStripMenuItem.Text = "Guardar";
            guardarToolStripMenuItem.Click += guardarToolStripMenuItem_Click;

            salirToolStripMenuItem.Text = "Salir";
            salirToolStripMenuItem.Click += salirToolStripMenuItem_Click;

            // visionToolStripMenuItem
            visionToolStripMenuItem.Text = "Visión";

            // tamañoToolStripMenuItem
            tamañoToolStripMenuItem.Text = "Tamaño";

            // contextMenuStrip1
            contextMenuStrip1.Items.AddRange(new ToolStripItem[] {
                girarIzquierdaToolStripMenuItem, girarDerechaToolStripMenuItem, copiarToolStripMenuItem
            });

            girarIzquierdaToolStripMenuItem.Text = "Girar izquierda";
            girarIzquierdaToolStripMenuItem.Click += girarIzquierdaToolStripMenuItem_Click;

            girarDerechaToolStripMenuItem.Text = "Girar derecha";
            girarDerechaToolStripMenuItem.Click += girarDerechaToolStripMenuItem_Click;

            copiarToolStripMenuItem.Text = "Copiar";
            copiarToolStripMenuItem.Click += copiarToolStripMenuItem_Click;

            // Form1
            ClientSize = new Size(750, 450);
            Controls.Add(pictureBox1);
            Controls.Add(comboBox1);
            Controls.Add(btnAnterior);
            Controls.Add(btnSiguiente);
            Controls.Add(groupBoxVision);
            Controls.Add(groupBoxTamaño);
            Controls.Add(statusStrip1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Text = "Visor de Imágenes";
            Load += Form1_Load;

            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            groupBoxVision.ResumeLayout(false);
            groupBoxTamaño.ResumeLayout(false);
            statusStrip1.ResumeLayout(false);
            menuStrip1.ResumeLayout(false);
            contextMenuStrip1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
