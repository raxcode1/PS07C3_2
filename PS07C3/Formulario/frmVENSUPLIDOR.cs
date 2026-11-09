using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static PS07C3.Estilo;

namespace PS07C3
{
    public partial class frmVENSUPLIDOR : Form
    {
        public frmVENSUPLIDOR()
        {
            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            // B5: btnLimpiar y btnSalir estaban conectados a manejadores vacíos.
            btnLimpiar.Click -= btnLimpiar_Click;
            btnSalir.Click -= btnSalir_Click;
            btnLimpiar.Click += (s, e) =>
            {
                txtBuscar.Clear();
                dgv.Rows.Clear();
                EData = false;
                var1 = null;
                var2 = null;
                txtBuscar.Focus();
            };
            btnSalir.Click += (s, e) => { EData = false; this.Close(); };

            PropiedadesParaDgv();
            InicializaUI();
        }

        // permite que el usuario arrastre y mueva el formulario haciendo clic y
        // arrastrando desde cualquier parte de la pantalla

        [DllImport("user32.dll")]
        public static extern void ReleaseCapture();

        [DllImport("user32.dll")]
        public static extern void SendMessage(IntPtr hWnd, int wMsg, int wParam, int lParam);

        public string var1;
        public string var2;
        public bool EData;


        private void frmVENSUPLIDOR_Load(object sender, EventArgs e)
        {
            this.Text = "Consulta";
            this.KeyPreview = true;

            EData = false;
        }

        private void frmVENSUPLIDOR_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                EData = false;
                this.Close();
            }
        }

        private void txtBuscar_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            BuscaSuplidor(txtBuscar.Text);
        }

        private void btnSelecciona_Click(object sender, EventArgs e)
        {
            if (dgv.RowCount > 0)
            {
                EData = true;
                var1 = dgv.CurrentRow.Cells[0].Value.ToString();
                var2 = dgv.CurrentRow.Cells[1].Value.ToString();
                this.Close();
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {

        }

        private void btnSalir_Click(object sender, EventArgs e)
        {

        }





        private void PropiedadesParaDgv()
        {
            this.dgv.EnableHeadersVisualStyles = false;
            this.dgv.AllowUserToAddRows = false;
            this.dgv.AllowUserToDeleteRows = false;
            this.dgv.ColumnHeadersVisible = true;
            this.dgv.RowHeadersVisible = false;

            this.dgv.Columns.Add("A", "Codigo");
            this.dgv.Columns.Add("B", "Suplidor");

            DataGridViewColumn
            column = dgv.Columns[0]; column.Width = 170;
            column = dgv.Columns[1]; column.Width = 440;

            this.dgv.BorderStyle = BorderStyle.FixedSingle;
            this.dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(238, 239, 249);
            this.dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgv.DefaultCellStyle.SelectionBackColor = Color.DarkTurquoise;
            this.dgv.DefaultCellStyle.SelectionForeColor = Color.WhiteSmoke;
            this.dgv.BackgroundColor = Color.White;

            this.dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            this.dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(0, 6, 0, 6);
            this.dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.CornflowerBlue;
            this.dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        }

        #region [ INICIALIZA UI ] 
        private void InicializaUI()
        {
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Color.FromArgb(245, 247, 250);

            panelHeader.BackColor = Color.FromArgb(0, 102, 180);

            lblTitulo.BackColor = Color.FromArgb(0, 102, 180);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Font = new System.Drawing.Font("Segoe UI", 10, FontStyle.Bold);

            panelHeader.MouseDown += MoverFormulario;
            lblTitulo.MouseDown += MoverFormulario;

            Estilo.AplicarEstiloGrid(dgv);
            Estilo.AgregarSombra(dgv.Parent, dgv);

            Botons.EstiloBoton(btnBuscar, Colors._buscar, Color.White, 0);
            Botons.EstiloBoton(btnSelecciona, Colors._guardar, Color.White, 0);
            Botons.EstiloBoton(btnLimpiar, Colors._limpiar, Color.White, 0);
            Botons.EstiloBoton(btnSalir, Colors._close, Color.White, 0);

            RedondearForm();

            AsignarDrag(panelHeader);
        }

        private void MoverFormulario(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(this.Handle, 0x112, 0xf012, 0);
            }
        }

        private void BuscaSuplidor(string _posicion)
        {
            this.dgv.Rows.Clear();
            this.dgv.Refresh();

            using (SqlConnection cxn = new SqlConnection(cnn.db))
            {
                string query = $@"SELECT NOMBREEMPRESA AS COLUMNA2,
                                         IDPROVEEDOR AS COLUMNA1
                                    FROM PROVEEDORES
                                   WHERE NOMBREEMPRESA LIKE @buscar";
                cxn.Open(); // abre la base de datos
                SqlCommand cmd = new SqlCommand(query, cxn);
                cmd.Parameters.AddWithValue("@buscar", "%" + _posicion + "%");
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read()) // aqui se ejecuta un loop hasta el final del contenedor o recordset
                {
                    dgv.Rows.Add(); // agrega una linea al contador de linea
                    int nrow = dgv.Rows.Count - 1; // restamos 1 para saber en cual linea escribir en el DGV

                    // agregamos valores a las columnas y filas
                    dgv[0, nrow].Value = dr["COLUMNA1"].ToString();
                    dgv[1, nrow].Value = dr["COLUMNA2"].ToString();
                }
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

        private void RedondearForm()
        {
            int radio = 20; // qué tan curva la esquina
            GraphicsPath path = new GraphicsPath();

            path.StartFigure();
            path.AddArc(0, 0, radio, radio, 180, 90);
            path.AddArc(this.Width - radio, 0, radio, radio, 270, 90);
            path.AddArc(this.Width - radio, this.Height - radio, radio, radio, 0, 90);
            path.AddArc(0, this.Height - radio, radio, radio, 90, 90);
            path.CloseFigure();

            this.Region = new Region(path);
        }
        #endregion

        private void txtBuscar_Leave(object sender, EventArgs e)
        {
            btnBuscar.PerformClick();
        }

        private void dgv_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            btnSelecciona.PerformClick(); // ejecuta el evento del boton
        }
    }
}
