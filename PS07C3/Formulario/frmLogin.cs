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
        string _storedPassword = string.Empty;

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
            var user = txtUsuario.Text.Trim();
            var pass = txtPassword.Text;

            if (string.IsNullOrEmpty(user))
            {
                MessageBox.Show("Ingrese el usuario.", "Faltan datos", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtUsuario.Focus();
                return;
            }

            if (string.IsNullOrEmpty(pass))
            {
                MessageBox.Show("Ingrese la contraseña.", "Faltan datos", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtPassword.Focus();
                return;
            }

            // Ensure we have loaded user data before validating password.
            if (!ExisteData)
            {
                getUser(user);
            }

            if (!ExisteData)
            {
                MessageBox.Show("Usuario no encontrado o inactivo.", "Acceso denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Simple plaintext check; update if you store hashed passwords.
            if (_storedPassword == pass)
            {
                frmMenu frm = new frmMenu();
                frm.ShowDialog();
            }
            else
            {
                MessageBox.Show("Usuario o contraseña incorrectos.", "Acceso denegado",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                // store the password returned from the DB for verification
                _storedPassword = _usuario.Clave ?? string.Empty;
                cnn.miSucursal = _usuario.Sucursal;
                cnn.miUsuario = _usuario.Users;
                cnn.miNombre = _usuario.Nombre;
                // mark that user exists; still try to fetch company info
                ExisteData = true;

                InfoCiaModel infoEmpresa = controlador.BuscarInfoCia();

                if (infoEmpresa != null)
                {
                    cnn.miRnc = infoEmpresa.Rnc;
                    cnn.miRNCnombre = infoEmpresa.Cianombre;
                    cnn.miDireccion = infoEmpresa.Direction;
                    cnn.miTelefono = infoEmpresa.Telefono;
                    cnn.miCorreo = infoEmpresa.Correo;
                    cnn.miCteContado = infoEmpresa.ClienteContado;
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
