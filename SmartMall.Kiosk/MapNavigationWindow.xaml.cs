using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using QRCoder;
using System.IO;
using System.Windows.Media.Imaging;

namespace SmartMall.Kiosk
{
    /// <summary>
    /// Interaction logic for MapNavigationWindow.xaml
    /// </summary>
    public partial class MapNavigationWindow : Window
    {
        // Permanent Kiosk Coordinates
        private const double KioskX = 133;
        private const double KioskY = 33;

        public MapNavigationWindow(string targetName, double targetX, double targetY)
        {
            InitializeComponent();
            DestinationTitle.Text = $"Route to {targetName}";
            DrawNavigationRoute(targetX, targetY);

            GenerateQRCode(targetName, targetX, targetY);
        }

            private void GenerateQRCode(string targetName, double targetX, double targetY)
        {
            // The URL your mobile app will intercept (e.g., smartmall.lk/navigate?destX=613&destY=326)
            string payloadUrl = $"https://smartmall.lk/navigate?destX={targetX}&destY={targetY}&shop={Uri.EscapeDataString(targetName)}";

            QRCodeGenerator qrGenerator = new QRCodeGenerator();
            QRCodeData qrCodeData = qrGenerator.CreateQrCode(payloadUrl, QRCodeGenerator.ECCLevel.Q);

            // PngByteQRCode is best for WPF so you don't need System.Drawing.Common
            PngByteQRCode qrCode = new PngByteQRCode(qrCodeData);
            byte[] qrCodeAsPngByteArr = qrCode.GetGraphic(20);

            // Convert the byte array into a WPF BitmapImage
            using (MemoryStream ms = new MemoryStream(qrCodeAsPngByteArr))
            {
                BitmapImage image = new BitmapImage();
                image.BeginInit();
                image.CacheOption = BitmapCacheOption.OnLoad;
                image.StreamSource = ms;
                image.EndInit();

                // Assign it to the UI
                QrCodeImage.Source = image;
            }


        }

        private void DrawNavigationRoute(double targetX, double targetY)
        {
            // 1. Position the Fixed Kiosk Pin (Offset by 10px so the center of the 20px circle hits the exact coordinate)
            Canvas.SetLeft(KioskPin, KioskX - 10);
            Canvas.SetTop(KioskPin, KioskY - 10);

            // 2. Position the Destination Shop Pin (Offset by 12px for the 24px circle)
            Canvas.SetLeft(DestinationPin, targetX - 12);
            Canvas.SetTop(DestinationPin, targetY - 12);

            // 3. Draw the Route Line
            RouteLine.Points.Clear();

            // Start Point: Fixed Kiosk (133, 33)
            RouteLine.Points.Add(new Point(KioskX, KioskY));

            // Corner Point: Walk straight down the vertical hallway to match the shop's Y level (133, targetY)
            RouteLine.Points.Add(new Point(KioskX, targetY));

            // End Point: Turn into the corridor to reach the Shop (targetX, targetY)
            RouteLine.Points.Add(new Point(targetX, targetY));
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}