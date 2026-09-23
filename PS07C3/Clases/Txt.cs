using System;
using System.Collections.Generic;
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
    }
}
