using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MenuStrip
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void txtEditor_TextChanged(object sender, EventArgs e)
        {

        }

        private void nuevoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            txtEditor.Clear();
            txtEditor.Enabled = true;
            txtEditor.Visible = true;
        }

        

        private void Form1_Load(object sender, EventArgs e)
        {
           // txtEditor.Enabled= false;
            //txtEditor.Visible= false;
            //txtEditor.Multiline = true;
            pbrGuardado.Value= 0;
            lblEstadoEdicion.Text = "Sin Cambios";
            lblCursor.Text = "Pos:0";
            lblHoraSistema.Text = DateTime.Now.ToString ("HH: mm: ss");
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
        }

        private void btnRojo_Click(object sender, EventArgs e)
        {
            textBox1.ForeColor= Color.Red;
        }

        private void toolStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            pbrGuardado.Value=0;
            lblCursor.Text = $"Pos:{textBox1.SelectionStart}";
            lblHoraSistema.Text = DateTime.Now.ToString("HH:mm:ss");

            if (textBox1.Text.Length == 0)
            {
                lblEstadoEdicion.Text = "Sin cambios";
                lblEstadoEdicion.ForeColor = Color.DarkGreen;
            }
            else
            {
                lblEstadoEdicion.Text = "Editando...";
                lblEstadoEdicion.ForeColor = Color.DarkOrange;
            }

        }

        private void lblEstadoEdicion_Click(object sender, EventArgs e)
        {

        }

        private void pbrGuardado_Click(object sender, EventArgs e)
        {

        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            lblHoraSistema.Text = DateTime.Now.ToString("HH:mm:ss");

            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                lblEstadoEdicion.Text = "Escribe algo primero";
                lblEstadoEdicion.ForeColor = Color.DarkRed;
                return;
            }

            pbrGuardado.Value = 0;
            while (pbrGuardado.Value < pbrGuardado.Maximum)
            {
                pbrGuardado.Value = Math.Min(pbrGuardado.Maximum, pbrGuardado.Value + 10);
                Application.DoEvents();
                System.Threading.Thread.Sleep(25);
            }

            lblEstadoEdicion.Text = "Guardado (100%)";
            lblEstadoEdicion.ForeColor = Color.DarkGreen;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            pbrGuardado.Value = 0;
            lblEstadoEdicion.Text = "Sin cambios";
            lblEstadoEdicion.ForeColor = Color.DarkGreen;
            lblCursor.Text = "Pos: 0";
            lblHoraSistema.Text = DateTime.Now.ToString("HH:mm:ss");
        }
        private void opcSalir_Click(object sender, EventArgs e)
        {

        }

        private void opcVer_Click(object sender, EventArgs e)
        {

        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }
    }
}
