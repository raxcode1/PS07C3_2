using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using static PS07C3.Estilo;
using static PS07C3.tabCtrl;

namespace PS07C3
{
    public partial class frmCategorias : Form
    {
        public frmCategorias()
        {
            InitializeComponent();
            InicializaUI();
        }

        private void frmCategorias_Load(object sender, EventArgs e)
        {
            this.KeyPreview = true;
            txtCategoria.Text = Busco.BuscaUltimoNumero("20");
        }

        private void frmCategorias_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            }
        }

        private void txtCategoria_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void txtCategoria_Leave(object sender, EventArgs e)
        {

        }

        private void txtCategoria_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void txtNombre_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void txtDescripcion_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void txtSubcategoria_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void txtSubcategoria_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void txtSubcategoria_Leave(object sender, EventArgs e)
        {

        }

        private void dgv_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {

        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {

        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {

        }

        private void btnSalir_Click(object sender, EventArgs e)
        {

        }

        private void btnInserta_Click(object sender, EventArgs e)
        {

        }

        private void btnLimpiarDetalle_Click(object sender, EventArgs e)
        {

        }

        private void btnBorrarLinea_Click(object sender, EventArgs e)
        {

        }

        private void btnEditarLinea_Click(object sender, EventArgs e)
        {

        }

        private void btnArticulo_Click(object sender, EventArgs e)
        {

        }

        private void btnSucursal_Click(object sender, EventArgs e)
        {

        }

        // =========================================================
        // METODOS
        // =========================================================
        #region ==[ DISENO DE FORMULARIO ]==

        // permite que el usuario arrastre y mueva el formulario haciendo clic y
        // arrastrando desde cualquier parte de la pantalla

        [DllImport("user32.dll")]
        public static extern void ReleaseCapture();

        [DllImport("user32.dll")]
        public static extern void SendMessage(IntPtr hWnd, int wMsg, int wParam, int lParam);

        private void InicializaUI()
        {
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);

            panelHeader.BackColor = System.Drawing.Color.FromArgb(0, 102, 180);

            lblTitulo.BackColor = System.Drawing.Color.FromArgb(0, 102, 180);
            lblTitulo.ForeColor = System.Drawing.Color.White;
            lblTitulo.Font = new System.Drawing.Font("Segoe UI", 18, FontStyle.Bold);

            botonesMinMax();

            panelHeader.MouseDown += MoverFormulario;
            lblTitulo.MouseDown += MoverFormulario;

            Estilo.AplicarEstiloGrid(dgv);
            Estilo.AgregarSombra(dgv.Parent, dgv);

            Botons.EstiloBoton(btnGuardar, Colors._guardar, System.Drawing.Color.White, 0);
            Botons.EstiloBoton(btnLimpiar, Colors._limpiar, System.Drawing.Color.White, 0);
            Botons.EstiloBoton(btnBorrar, Colors._borrar, System.Drawing.Color.White, 0);
            Botons.EstiloBoton(btnSalir, Colors._close, System.Drawing.Color.White, 0);


            AsignarDrag(panelHeader);
        }

        private void botonesMinMax()
        {
            btnMinimizar.Text = "—";
            btnMinimizar.FlatStyle = FlatStyle.Flat;
            btnMinimizar.FlatAppearance.BorderSize = 0;
            btnMinimizar.ForeColor = System.Drawing.Color.White;
            btnMinimizar.Click += btnMinimizar_Click;

            btnMaximizar.Text = "⬜"; // alt + 9633
            btnMaximizar.FlatStyle = FlatStyle.Flat;
            btnMaximizar.FlatAppearance.BorderSize = 0;
            btnMaximizar.ForeColor = System.Drawing.Color.White;
            btnMaximizar.Click += btnMaximizar_Click;
        }

        private void btnMinimizar_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void btnMaximizar_Click(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Normal)
            {
                this.WindowState = FormWindowState.Maximized;
                btnMaximizar.Text = "❐"; // normal
                // btnMaximizar.Text = "\u274F";  o puedes usar alt +274F
            }
            else
            {
                this.WindowState = FormWindowState.Normal;
                btnMaximizar.Text = "⬜"; // maximizar alt + 9633
            }
        }

        private void MoverFormulario(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(this.Handle, 0x112, 0xf012, 0);
            }
        }

        private void AsignarDrag(Control parent)
        {
            foreach (Control ctrl in parent.Controls)
            {
                if (!(ctrl is System.Windows.Forms.Button))
                {
                    ctrl.MouseDown += MoverFormulario;
                }

                if (ctrl.HasChildren)
                    AsignarDrag(ctrl);
            }
        }

        #endregion


    }
}
