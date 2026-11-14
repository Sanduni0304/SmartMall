using System.IO;
using System.Windows;
using System.Windows.Media.Imaging;
using QRCoder;

namespace SmartMall.Kiosk
{
    public partial class FindCarQrWindow : Window
    {
        public FindCarQrWindow(string parkingPageUrl)
        {
            InitializeComponent();

            // Encode the mobile website link as a QR image.
            using var generator = new QRCodeGenerator();
            using var qrData = generator.CreateQrCode(
                parkingPageUrl,
                QRCodeGenerator.ECCLevel.Q
            );
            using var qrCode = new PngByteQRCode(qrData);

            byte[] pngBytes = qrCode.GetGraphic(12);
            using var stream = new MemoryStream(pngBytes);

            // Load the image fully so it stays available after the stream closes.
            var bitmap = new BitmapImage();
            bitmap.BeginInit();
            bitmap.CacheOption = BitmapCacheOption.OnLoad;
            bitmap.StreamSource = stream;
            bitmap.EndInit();

            QrCodeImage.Source = bitmap;
        }
    }
}