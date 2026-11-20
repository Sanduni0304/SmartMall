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
using SmartMall.Navigation;

namespace SmartMall.Kiosk
{
    public partial class MapNavigationWindow : Window
    {
        // One shared HttpClient for the whole app (not one per window)
        private static readonly HttpClient _httpClient = new HttpClient
        {
            BaseAddress = new Uri("http://localhost:5120/")
        };

        private readonly int _kioskNodeId;
        private readonly int _destinationNodeId;

        // ---------------- floors / maps ----------------
        // Put the two *_wpf.svg files in the project's Images folder (Build Action = Resource).
        private record FloorMap(string Name, string SvgUri, double Width, double Height);

        private static readonly Dictionary<int, FloorMap> Floors = new()
        {
            [1] = new("Ground floor",
                "pack://application:,,,/Assests/Maps/FLOOR_DEMARCATE_-_GROUND_FLOOR.svg", 1058, 1346),
            [2] = new("Level 1",
                "pack://application:,,,/Assests/Maps/FLOOR_DEMARCATE_-_FIRST_FLOOR.svg", 1047, 1390
                ),
        };
        private List<List<SmartMall.Navigation.MapNode>> _segments = new(); // the route, split per floor
        private int _segmentIndex;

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

                _segments = SplitByFloor(path);
                _segmentIndex = 0;
                DrawSegment();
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

        // ---------------- show a floor map ----------------
        private void ShowFloor(int floorId)
        {
            if (!Floors.TryGetValue(floorId, out var f)) f = Floors[0];

            MapCanvas.Width = f.Width;
            MapCanvas.Height = f.Height;
            MapSvg.Width = f.Width;
            MapSvg.Height = f.Height;
            MapSvg.Source = new Uri(f.SvgUri);
            FloorTitle.Text = f.Name;
        }

        // Split the Dijkstra path into pieces, one per floor
        // (needs MapNode.FloorId - it defaults to 0, so everything is "ground floor" until the API sends it)
        private static List<List<SmartMall.Navigation.MapNode>> SplitByFloor(List<SmartMall.Navigation.MapNode> path)
        {
            var result = new List<List<MapNode>>();
            foreach (var n in path)
            {
                if (result.Count == 0 || result[^1][0].FloorId != n.FloorId)
                    result.Add(new List<MapNode>());
                result[^1].Add(n);
            }
            return result;
        }

        // ---------------- draw one floor of the route ----------------
        private void DrawSegment()
        {
            var seg = _segments[_segmentIndex];
            bool last = _segmentIndex == _segments.Count - 1;

            ShowFloor(seg[0].FloorId);

            // blue dot: the kiosk on the first floor, the arrival point (escalator/stairs/lift) on later floors
            Canvas.SetLeft(KioskPin, seg[0].X - 10);
            Canvas.SetTop(KioskPin, seg[0].Y - 10);

            // red dot: only on the last floor of the trip
            DestinationPin.Visibility = last ? Visibility.Visible : Visibility.Collapsed;
            if (last)
            {
                var end = seg[^1];
                Canvas.SetLeft(DestinationPin, end.X - 12);
                Canvas.SetTop(DestinationPin, end.Y - 12);
            }

            RouteLine.Points.Clear();
            foreach (var node in seg)
            {
                RouteLine.Points.Add(new Point(node.X, node.Y));
            }

            // "Next floor" button
            if (last)
            {
                NextFloorButton.Visibility = Visibility.Collapsed;
            }
            else
            {
                var nextFloorId = _segments[_segmentIndex + 1][0].FloorId;
                NextFloorButton.Content = $"Then go to {Floors[nextFloorId].Name} ▶";
                NextFloorButton.Visibility = Visibility.Visible;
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

        private void NextFloorButton_Click(object sender, RoutedEventArgs e)
        {
            if (_segmentIndex < _segments.Count - 1)
            {
                _segmentIndex++;
                DrawSegment();
            }
        }

        // ---------------- QR code (unchanged) ----------------
        private void GenerateQRCode(string targetName, int targetNodeId)
        {
            string mobileAppUrl = "http://172.28.183.123:5173/";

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


        private void ZoomIn_Click(object sender, RoutedEventArgs e)
        {
            // Maximum zoom is 3x (300%)
            if (MapScaleTransform.ScaleX < 3.0)
            {
                MapScaleTransform.ScaleX += 0.2;
                MapScaleTransform.ScaleY += 0.2;
            }
        }

        private void ZoomOut_Click(object sender, RoutedEventArgs e)
        {
            // Minimum zoom is 0.5x (50%)
            if (MapScaleTransform.ScaleX > 0.5)
            {
                MapScaleTransform.ScaleX -= 0.2;
                MapScaleTransform.ScaleY -= 0.2;
            }
        }


        // Click on the map -> prints the node position in MAP units (998 x 749 on the ground floor).
        // Because the canvas is inside a Viewbox, these numbers do not change when the window is resized.
        private void MapCanvas_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            var position = e.GetPosition(MapCanvas);

            // Prints the exact X and Y to the Output window in Visual Studio
            System.Diagnostics.Debug.WriteLine($"Node -> X: {Math.Round(position.X)}, Y: {Math.Round(position.Y)}");

            // Also show a popup so you can see it immediately
            MessageBox.Show($"X: {Math.Round(position.X)}\nY: {Math.Round(position.Y)}");
        }
    }
}
