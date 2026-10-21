using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PS07C3
{
    public class Txt
    {
        public static void Avanza(KeyPressEventArgs e, Control siguiente, TextBox actual)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;

                if (!string.IsNullOrEmpty(actual.Text))
                {
                    siguiente.Focus();
                }
            }
        }
        public static void SoloNumerosConDecimal(KeyPressEventArgs e, TextBox txt, Control siguiente = null)
        {
            // Cambiar el foco al siguiente control si es válido
            if ((int)e.KeyChar == (int)Keys.Enter)
            {
                e.Handled = true;
                if (!string.IsNullOrWhiteSpace(txt.Text) && siguiente != null)
                {
                    siguiente.Focus();
                }
                return;
            }

            // Permitir numeros y teclas de control 
            if (char.IsDigit(e.KeyChar) || char.IsControl(e.KeyChar))
                return;

            // Permitir punto o coma, pero solo uno de ellos en todo el texto
            if ((e.KeyChar == '.' || e.KeyChar == ',') && !txt.Text.Contains(".") && !txt.Text.Contains(","))
                return;

            // Bloquear cualquier otro caracter
            e.Handled = true;
        }

        public static void FormatearDecimal(TextBox txt)
        {
            if (txt == null) return;

            string texto = txt.Text.Trim();
            if (string.IsNullOrEmpty(texto)) return;

            // Reemplaza comas por puntos para asegurar la compatibilidad con InvariantCulture
            string textoNormalizado = texto.Replace(',', '.');

            if (!decimal.TryParse(textoNormalizado, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal valor))
            {
                MessageBox.Show("Ingrese un número válido.", "PVTA", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt.Focus();
                return;
            }

            // Asigna el valor formateado con dos decimales 
            txt.Text = valor.ToString("N2");
        }
    }
}
