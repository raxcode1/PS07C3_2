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
        { this.KeyPreview = true; // ACTIVA LAS TECLAS DE FUNCIONES
            this.Text = "Entrada";
            ExisteData = false;
        }

        private void frmLogin_KeyDown(object sender, KeyEventArgs)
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
                e.Handled = true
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
                    btnEntrar.PerformClick();
                }
            }
        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            if (txtUsuario.Text.Trim() != string.Empty)
            {
                if (txtPassword.Text.Trim() != string.Empty)
                    if (ExisteData)
                    {
                        frmMenu frm = new frmMenu();
                        frm.ShowDialog();
                    }
                }
            }
        }

    private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

    private void getUser(string username)
        {
            ExisteData = false;
        }
    }
}
