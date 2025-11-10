using System.Drawing;
using QRCoder;

namespace PROJECT_MSI.Controllers
{
    internal class MyQRCode
    {
        private QRCodeData qrCodeData;

        public MyQRCode(QRCodeData qrCodeData)
        {
            this.qrCodeData = qrCodeData;
        }

        internal Bitmap GetGraphic(int v)
        {
            throw new NotImplementedException();
        }
    }
}