using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PS07C3
{
    public partial class frmMenu : Form
    {
        public frmMenu()
        {
            InitializeComponent();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lblHora.Text = DateTime.Now.ToString("hh:mm:ss");
            lblFecha.Text = DateTime.Now.ToShortDateString();
        }

        private void frmMenu_Load(object sender, EventArgs e)
        {
            this.Text = "Menu"; // cambiamos el texto del formulario
            this.KeyPreview = true; // activa las teclas de funcion
            timer1.Enabled = true; // activa el relog

            // Show company title, user name and sucursal on the menu
            lblTitulo.Text = string.IsNullOrWhiteSpace(cnn.miRNCnombre) ? "Mi Tienda Preferida" : cnn.miRNCnombre;
            lblNombre.Text = cnn.miNombre;
            lblSucursal.Text = cnn.miSucursal;

            // Also include sucursal in the title if available
            if (!string.IsNullOrWhiteSpace(cnn.miSucursal))
            {
                lblTitulo.Text = lblTitulo.Text + " - Tienda " + cnn.miSucursal;
            }

            AplicarPermiso(cnn.miUsuario);
        }

        private void AplicarPermiso(string _usuario)
        {
            DataTable permisos = ObtenerPermisos(_usuario);
            foreach (ToolStripMenuItem item in menuStrip1.Items)
            {
                AplicaPermisoMenuItem(item, permisos);
            }

        }

        private void AplicaPermisoMenuItem(ToolStripMenuItem menuItem, DataTable permisos)
        {
            // If permisos table is not available or missing expected columns,
            // do not change the menu item's Enabled state (keep designer/default).
            if (permisos == null || !permisos.Columns.Contains("OpcionMenu") || !permisos.Columns.Contains("Habilitado"))
            {
                // nothing to do here; leave menuItem.Enabled as configured in designer
            }
            else
            {
                string value = menuItem.Name ?? "";
                if (!string.IsNullOrWhiteSpace(value))
                {
                    // Escape single quotes by doubling them for DataTable expressions
                    string escaped = value.Replace("'", "''");
                    string filter = $"OpcionMenu='{escaped}'";

                    DataRow[] filas = permisos.Select(filter);
                    if (filas.Length > 0)
                    {
                        // Set Enabled only when an explicit permission row exists
                        menuItem.Enabled = Convert.ToBoolean(filas[0]["Habilitado"]);
                    }
                    // If no matching permission row is found, leave menuItem.Enabled unchanged
                }
                // If the menu item has no Name, leave its Enabled state unchanged
            }

            // aplica recursivamente a los submenus
            foreach (ToolStripMenuItem subItem in menuItem.DropDownItems.OfType<ToolStripMenuItem>())
            {
                AplicaPermisoMenuItem(subItem, permisos);
            }
        }

        private void frmMenu_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape) // pregunta si se presiona la tecla escape
            {
                this.Close();
            }
        }

        private DataTable ObtenerPermisos(string _usuario)
        {
            // Ensure returned column names match the code expectations (OpcionMenu, Habilitado)
            string sq = @"SELECT OpcionMenu, Habilitado FROM UsuarioPermisos WHERE USERS = @USUARIO";

            using (SqlConnection cn = new SqlConnection(cnn.db))
            using (SqlCommand cmd = new SqlCommand(sq, cn))
            {
                cmd.Parameters.AddWithValue("@USUARIO", _usuario);
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        private void sucursalesAlmToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void usuarioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //frmUsers frm = new frmUsers();
            //frm.ShowDialog();
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pOSSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmPOS frm = new frmPOS();
            frm.ShowDialog();
        }

        private void categoriasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Open the Categorias form as a modal dialog
            using (var frm = new frmCategorias())
            {
                frm.ShowDialog();
            }
        }

        private void consultaInventarioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (var frm = new frmProductos())
            {
                frm.ShowDialog(this);
            }
        }

        private void aperturaDeCajaTopStripMenuItem_Click(object sender, EventArgs e)
        {
            frmCajasMvto frm = new frmCajasMvto();
            frm.ShowDialog();
        }

        private void cajaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmCajas frm = new frmCajas();
            frm.ShowDialog();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblUsuario_Click(object sender, EventArgs e)
        {

        }
    }
}
