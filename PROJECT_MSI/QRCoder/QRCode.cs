using System.Drawing;

namespace QRCoder
{
    public class QRCode
    {
        private QRCodeData qrCodeData;

        public QRCode(QRCodeData qrCodeData)
        {
            this.qrCodeData = qrCodeData;
        }

        public Bitmap GetGraphic(int pixelsPerModule)
        {
            var size = qrCodeData.ModuleMatrix.Count * pixelsPerModule;
            var bitmap = new Bitmap(size, size);
            using (var graphics = Graphics.FromImage(bitmap))
            {
                graphics.Clear(Color.White);
                using (var blackBrush = new SolidBrush(Color.Black))
                {
                    for (var x = 0; x < qrCodeData.ModuleMatrix.Count; x++)
                    {
                        for (var y = 0; y < qrCodeData.ModuleMatrix.Count; y++)
                        {
                            if (qrCodeData.ModuleMatrix[x][y])
                            {
                                graphics.FillRectangle(blackBrush, x * pixelsPerModule, y * pixelsPerModule, pixelsPerModule, pixelsPerModule);
                            }
                        }
                    }
                }
            }
            return bitmap;
        }
    }
}