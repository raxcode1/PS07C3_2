using System;
using System.Collections.Generic;
using System.Drawing.Imaging;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolTip;

namespace PS07C3
{

    public class ConvertImage

    {

        public static Image ByteArrayToImage(byte[] byteArrayIn)

        {

            MemoryStream ms = new MemoryStream(byteArrayIn);

            return Image.FromStream(ms);

        }

        public static byte[] ImageToByArray(Image imageIn)

        {

            MemoryStream ms = new MemoryStream();

            imageIn.Save(ms, ImageFormat.Jpeg);

            return ms.ToArray();

        }

    }
}
