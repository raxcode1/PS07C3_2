using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PS07C3
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        Boolean ExisteData;

        private void frmLogin_Load(object sender, EventArgs e)
        {
            this.KeyPreview = true; // ACTIVA LAS TECLAS DE FUNCIONES
            this.Text = "Entrada";
            ExisteData = false;
        }

        private void frmLogin_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                Application.Exit();
            }
        }

        private void txtUsuario_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((int)e.KeyChar == (int)Keys.Enter)
            {
                e.Handled = true;
                if (txtUsuario.Text.Trim() != string.Empty)
                {
                    txtPassword.Focus();
                }
            }
        }

        private void txtUsuario_Leave(object sender, EventArgs e)
        {
            if (txtUsuario.Text.Trim() != string.Empty)
            {
                getUser(txtUsuario.Text);
            }
        }

        private void txtPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((int)e.KeyChar == (int)Keys.Enter)
            {
                e.Handled = true;
                if (txtPassword.Text.Trim() != string.Empty)
                {
                    btnEnter.PerformClick();
                }
            }
        }

        private void btnEnter_Click(object sender, EventArgs e)
        {
            if (txtUsuario.Text.Trim() != string.Empty)
            {
                if (txtPassword.Text.Trim() != string.Empty)
                {
                    if (ExisteData)
                    {
                        frmMenu frm = new frmMenu();
                        frm.ShowDialog();
                    }
                }
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void getUser(string username)
        {
            LoginController controlador = new LoginController(cnn.db);
            LoginModel _usuario = controlador.GetUser(username);

            if (_usuario != null)
            {
                string password = _usuario.Clave;
                cnn.miSucursal = _usuario.Sucursal;
                cnn.miUsuario = _usuario.Users;
                cnn.miNombre = _usuario.Nombre;

                InfoCiaModel infoEmpresa = controlador.BuscarInfoCia();

                if (infoEmpresa != null)
                {
                    cnn.miRnc = infoEmpresa.Rnc;
                    cnn.miDireccion = infoEmpresa.Direction;
                    cnn.miTelefono = infoEmpresa.Telefono;
                    cnn.miCorreo = infoEmpresa.Correo;
                    cnn.miCteContado = infoEmpresa.ClienteContado;
                    ExisteData = true;
                }
            }
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
