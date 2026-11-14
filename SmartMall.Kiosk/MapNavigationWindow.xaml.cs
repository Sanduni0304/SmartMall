using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using QRCoder;
using SmartMall.Kiosk.Navigation;

namespace SmartMall.Kiosk
{
    public partial class MapNavigationWindow : Window
    {
        private readonly HttpClient _httpClient = new HttpClient
        {
            BaseAddress = new Uri("http://localhost:5120/")
        };

        private readonly int _kioskNodeId;
        private readonly int _destinationNodeId;

        public MapNavigationWindow(string targetName, int kioskNodeId, int destinationNodeId)
        {
            InitializeComponent();
            DestinationTitle.Text = $"Route to {targetName}";

            _kioskNodeId = kioskNodeId;
            _destinationNodeId = destinationNodeId;

            GenerateQRCode(targetName, destinationNodeId);
            Loaded += MapNavigationWindow_Loaded;
        }

        private async void MapNavigationWindow_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                var path = await _httpClient.GetFromJsonAsync<List<MapNode>>(
                    $"api/Map/route?startId={_kioskNodeId}&destNode={_destinationNodeId}");

                if (path == null || path.Count == 0)
                {
                    MessageBox.Show("No route found to this destination.");
                    return;
                }

                DrawNavigationRoute(path);
            }
            catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
            {
                MessageBox.Show("No route found to this destination.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Could not load the route: {ex.Message}",
                    "Route Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void DrawNavigationRoute(List<MapNode> path)
        {
            var startNode = path[0];
            var endNode = path[path.Count - 1];

            Canvas.SetLeft(KioskPin, startNode.X - 10);
            Canvas.SetTop(KioskPin, startNode.Y - 10);
            Canvas.SetLeft(DestinationPin, endNode.X - 12);
            Canvas.SetTop(DestinationPin, endNode.Y - 12);

            RouteLine.Points.Clear();
            foreach (var node in path)
            {
                RouteLine.Points.Add(new Point(node.X, node.Y));
            }

            var marchAnimation = new DoubleAnimation
            {
                From = 100,
                To = 0,
                Duration = new Duration(TimeSpan.FromSeconds(4)),
                RepeatBehavior = RepeatBehavior.Forever
            };

            RouteLine.BeginAnimation(
                System.Windows.Shapes.Polyline.StrokeDashOffsetProperty,
                marchAnimation);
        }


        private void GenerateQRCode(string targetName, int targetNodeId)
        {
            string mobileAppUrl = "http://10.101.88.123:5173/";

            string payloadUrl =
                $"{mobileAppUrl}?startNode={_kioskNodeId}" +
                $"&destNode={targetNodeId}" +
                $"&shop={Uri.EscapeDataString(targetName)}";

            QRCodeGenerator qrGenerator = new QRCodeGenerator();

            QRCodeData qrCodeData = qrGenerator.CreateQrCode(
                payloadUrl,
                QRCodeGenerator.ECCLevel.Q
            );

            PngByteQRCode qrCode = new PngByteQRCode(qrCodeData);

            byte[] qrCodeAsPngByteArr = qrCode.GetGraphic(20);

            using (MemoryStream ms = new MemoryStream(qrCodeAsPngByteArr))
            {
                BitmapImage image = new BitmapImage();

                image.BeginInit();
                image.CacheOption = BitmapCacheOption.OnLoad;
                image.StreamSource = ms;
                image.EndInit();

                QrCodeImage.Source = image;
            }
        }


        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void MapCanvas_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            var position = e.GetPosition(MapCanvas);
            System.Diagnostics.Debug.WriteLine(
                $"New Node -> X: {Math.Round(position.X)}, Y: {Math.Round(position.Y)}");
        }
    }
}