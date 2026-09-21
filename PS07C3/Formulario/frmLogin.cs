using PS07C3.Formulario;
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
        // Constructor: initializes UI components for the login form.
        public frmLogin()
        {
            InitializeComponent();
        }

        // Flag that indicates whether user data exists (true) or not (false).
        Boolean ExisteData;

        // Form load event: prepare form behavior and initial state.
        private void frmLogin_Load(object sender, EventArgs e)
        {
            // Allow the form to capture key presses before the focused control
            // so we can handle shortcuts (e.g., Escape to exit).
            this.KeyPreview = true; // ACTIVA LAS TECLAS DE FUNCIONES

            // Set the window title
            this.Text = "Entrada";

            // No user data loaded yet
            ExisteData = false;
        }

        // Handle key down events at form level (e.g., press Escape to exit application).
        private void frmLogin_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                // Exit the application when Escape is pressed
                Application.Exit();
            }
        }

        // When user types in the username textbox, handle Enter key to move focus.
        private void txtUsuario_KeyPress(object sender, KeyPressEventArgs e)
        {
            // If Enter was pressed
            if ((int)e.KeyChar == (int)Keys.Enter)
            {
                // Prevent the ding sound / default behavior
                e.Handled = true;

                // If username is not empty, move focus to password box
                if (txtUsuario.Text.Trim() != string.Empty)
                {
                    txtPassword.Focus();
                }
            }
        }

        // When the user leaves the username textbox, attempt to load user data.
        private void txtUsuario_Leave(object sender, EventArgs e)
        {
            if (txtUsuario.Text.Trim() != string.Empty)
            {
                // Try to find the user in the data store (implementation below).
                getUser(txtUsuario.Text);
            }
        }

        // When user types in the password textbox, handle Enter to submit.
        private void txtPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((int)e.KeyChar == (int)Keys.Enter)
            {
                e.Handled = true;
                if (txtPassword.Text.Trim() != string.Empty)
                {
                    // Trigger the Enter button click programmatically
                    btnEntrar.PerformClick();
                }
            }
        }

        // Login button click: validate inputs and show main menu when successful.
        private void btnEntrar_Click(object sender, EventArgs e)
        {
            // Basic input validation: username and password must not be empty
            if (txtUsuario.Text.Trim() != string.Empty)
            {
                if (txtPassword.Text.Trim() != string.Empty)
                {
                    // If user data was found earlier, open the main menu
                    if (ExisteData)
                    {
                        frmMenu frm = new frmMenu();
                        frm.ShowDialog();
                    }
                }
            }
        }

        // Exit button: close the application
        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // Placeholder: attempt to retrieve user data by username.
        // Currently this method just sets ExisteData = false; implement lookup here.
        private void getUser(string username)
        {
            ExisteData = false;
        }

        // Click handler for label1 (unused) - left intentionally empty.
        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
