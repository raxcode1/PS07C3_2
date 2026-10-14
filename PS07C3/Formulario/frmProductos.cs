using iTextSharp.text.pdf;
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
    public partial class frmProductos : Form
    {
        public frmProductos()
        {
            InitializeComponent();
        }

        private void frmProductos_Load(object sender, EventArgs e)
        {
            this.KeyPreview = true;
            txtArticulo.Text = Busco.BuscaUltimoNumero("4");
            ExisteData = false;
            txtArticulo.Text = Busco.BuscaUltimoNumero("4");
            //picProducto.Image = Image.FromFile(ruta.imagenPorDefinicion;
            txtAltura.Text = "40";
            txtCopia.Text = "2";
            //MostrarCodigoBarra(txtArticulo.Text, txtAltura.Text);

        }

        private void frmProductos_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void frmProductos_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void txtBuscar_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void txtBuscar_Leave(object sender, EventArgs e)
        {

        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {

        }

        private void btnLimpiarConsulta_Click(object sender, EventArgs e)
        {

        }

        private void btnEditarArticulo_Click(object sender, EventArgs e)
        {

        }

        private void dgvArt_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        // --------------------------------------------------
        // BARCODE
        // --------------------------------------------------
        private void MostrarCodigoBarra(string _codigo, string _altura)
        {
            long nHeight = long.Parse(_altura);
            string sTexto = Convert.ToString(_codigo);

            picBarcode.SizeMode = PictureBoxSizeMode.CenterImage;
            picBarcode.BackColor = Color.White;
            picBarcode.Image = Code128(sTexto, PrintTextInCode: true, Height: nHeight);
        }

        public enum Code128SubTypes
        {
            CODE128 = iTextSharp.text.pdf.Barcode.CODE128,
            CODE128_RAW = iTextSharp.text.pdf.Barcode.CODE128_RAW,
            CODE128_UCC = iTextSharp.text.pdf.Barcode.CODE128_UCC,
        }

        public static Bitmap Code128(string _code, Code128SubTypes codeType = Code128SubTypes.CODE128, bool PrintTextInCode = false,
                                      float Height = 0, bool GenerateChecksum = true, bool ChecksumText = true)
        {
            if (_code.Trim() == "")
            {
                return null;
            }
            else
            {
                Barcode128 barcode = new Barcode128();

                barcode.CodeType = (int)codeType;
                barcode.StartStopText = true;
                barcode.GenerateChecksum = GenerateChecksum;
                barcode.ChecksumText = ChecksumText;
                if (Height != 0) barcode.BarHeight = Height;
                barcode.Code = _code;
                try
                {
                    System.Drawing.Bitmap bm = new System.Drawing.Bitmap(barcode.CreateDrawingImage
                        (System.Drawing.Color.Black, System.Drawing.Color.White));
                    if (PrintTextInCode == false)
                    {
                        return bm;
                    }
                    else
                    {
                        Bitmap bmT;
                        bmT = new Bitmap(bm.Width, bm.Height + 14);
                        Graphics g = Graphics.FromImage(bmT);
                        g.FillRectangle(new SolidBrush(Color.White), 0, 0, bm.Width, bm.Height + 14);

                        Font drawFont = new Font("Arial", 8);
                        SolidBrush drawBrush = new SolidBrush(Color.Black);

                        SizeF stringSize = new SizeF();
                        stringSize = g.MeasureString(_code, drawFont);
                        float xCenter = (bm.Width - stringSize.Width) / 2;
                        float x = xCenter;
                        float y = bm.Height;

                        StringFormat drawFormat = new StringFormat();
                        drawFormat.FormatFlags = StringFormatFlags.NoWrap;

                        g.DrawImage(bm, 0, 0);
                        g.DrawString(_code, drawFont, drawBrush, x, y, drawFormat);

                        return bmT;
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Error Codigo De Barra Code128. Desc:" + ex.Message);
                }
            }
        }
    }
}
