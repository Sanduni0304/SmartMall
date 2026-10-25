

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq; // Required for .FirstOrDefault()
using System.Net.Http;
using System.Net.Http.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using QRCoder;
using SmartMall.Kiosk.Navigation;
using System.Windows.Media.Animation;

namespace SmartMall.Kiosk
{
    public partial class MapNavigationWindow : Window
    {
        private readonly HttpClient _httpClient = new HttpClient { BaseAddress = new Uri("https://localhost:7006/") };

        // 1. Isolated pathfinding engine
        private readonly PathfindingEngine _pathEngine = new PathfindingEngine();

        private List<MapNode> _nodes = new List<MapNode>();
        private List<MapEdge> _edges = new List<MapEdge>();

        private int _kioskNodeId;
        private int _destinationNodeId;

        public MapNavigationWindow(string targetName, int kioskNodeId, int destinationNodeId)
        {
            InitializeComponent();
            DestinationTitle.Text = $"Route to {targetName}";

            _kioskNodeId = kioskNodeId;
            _destinationNodeId = destinationNodeId;

            GenerateQRCode(targetName, destinationNodeId);

            this.Loaded += MapNavigationWindow_Loaded;
        }

        private async void MapNavigationWindow_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                // Fetch nodes and edges from Supabase API
                _nodes = await _httpClient.GetFromJsonAsync<List<MapNode>>("api/Map/nodes") ?? new List<MapNode>();
                _edges = await _httpClient.GetFromJsonAsync<List<MapEdge>>("api/Map/edges") ?? new List<MapEdge>();

                DrawNavigationRoute(_kioskNodeId, _destinationNodeId);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not load map data: {ex.Message}", "Network Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DrawNavigationRoute(int kioskNodeId, int destinationNodeId)
        {
            // Position Start Pin (Kiosk)
            var startNode = _nodes.FirstOrDefault(n => n.Id == kioskNodeId);
            if (startNode != null)
            {
                Canvas.SetLeft(KioskPin, startNode.X - 10);
                Canvas.SetTop(KioskPin, startNode.Y - 10);
            }

            // Position End Pin (Destination)
            var endNode = _nodes.FirstOrDefault(n => n.Id == destinationNodeId);
            if (endNode != null)
            {
                Canvas.SetLeft(DestinationPin, endNode.X - 12);
                Canvas.SetTop(DestinationPin, endNode.Y - 12);
            }

            // 2. Ask the engine to calculate the path using Dijkstra
            var path = _pathEngine.FindShortestPath(_nodes, _edges, kioskNodeId, destinationNodeId);

            // Exit safely if there is a gap in the database edges
            if (path == null || path.Count == 0) return;

            // 3. Draw the route on the UI Polyline
            RouteLine.Points.Clear();
            foreach (var node in path)
            {
                RouteLine.Points.Add(new Point(node.X, node.Y));
            }

            // 4. ANIMATION: Make the dotted line flow forward continuously
            DoubleAnimation marchAnimation = new DoubleAnimation
            {
                From = 100,
                To = 0,
                Duration = new Duration(TimeSpan.FromSeconds(4)),
                RepeatBehavior = RepeatBehavior.Forever
            };


            RouteLine.BeginAnimation(System.Windows.Shapes.Polyline.StrokeDashOffsetProperty, marchAnimation);



        }

        private void GenerateQRCode(string targetName, int targetNodeId)
        {
            string payloadUrl = $"https://smartmall.lk/navigate?destNode={targetNodeId}&shop={Uri.EscapeDataString(targetName)}";

            QRCodeGenerator qrGenerator = new QRCodeGenerator();
            QRCodeData qrCodeData = qrGenerator.CreateQrCode(payloadUrl, QRCodeGenerator.ECCLevel.Q);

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
            this.Close();
        }

        // Developer Tool: Click to get Map coordinates
        private void MapCanvas_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            var position = e.GetPosition(MapCanvas);
            System.Diagnostics.Debug.WriteLine($"New Node -> X: {Math.Round(position.X)}, Y: {Math.Round(position.Y)}");
        }
    }
}