using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Net.Http.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using QRCoder;
using SmartMall.Kiosk.Navigation; // Brings in your PathfindingEngine


namespace SmartMall.Kiosk
{
    /// <summary>
    /// Interaction logic for MapNavigationWindow.xaml
    /// </summary>
    public partial class MapNavigationWindow : Window
    {
        private readonly HttpClient _httpClient = new HttpClient { BaseAddress = new Uri("https://localhost:7006/") };
        private readonly PathfindingEngine _pathEngine = new PathfindingEngine();

        private List<MapNode> _nodes = new List<MapNode>();
        private List<MapEdge> _edges = new List<MapEdge>();

        private int _kioskNodeId;
        private int _destinationNodeId;

        // Constructor now accepts Node IDs instead of raw X/Y coordinates
        public MapNavigationWindow(string targetName, int kioskNodeId, int destinationNodeId)
        {
            InitializeComponent();
            DestinationTitle.Text = $"Route to {targetName}";
            DrawNavigationRoute(targetX, targetY);

            _kioskNodeId = kioskNodeId;
            _destinationNodeId = destinationNodeId;

            GenerateQRCode(targetName, destinationNodeId);

            // Fetch data from API as soon as window loads
            this.Loaded += MapNavigationWindow_Loaded;
        }

        private async void MapNavigationWindow_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {

           
                // Fetch the nodes and edges from your Supabase database via the API
                _nodes = await _httpClient.GetFromJsonAsync<List<MapNode>>("api/Map/nodes") ?? new List<MapNode>();
                _edges = await _httpClient.GetFromJsonAsync<List<MapEdge>>("api/Map/edges") ?? new List<MapEdge>();

                // Draw the dynamic route once the data is downloaded
                DrawNavigationRoute(_kioskNodeId, _destinationNodeId);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not load map data: {ex.Message}");
            }
        }

        private void DrawNavigationRoute(int kioskNodeId, int destinationNodeId)
        {
            // 1. Position the pins FIRST by looking them up in the raw nodes list
            var startNode = _nodes.FirstOrDefault(n => n.Id == kioskNodeId);
            var endNode = _nodes.FirstOrDefault(n => n.Id == destinationNodeId);

            if (startNode != null)
            {
                Canvas.SetLeft(KioskPin, startNode.X - 10);
                Canvas.SetTop(KioskPin, startNode.Y - 10);
            }

            if (endNode != null)
            {
                Canvas.SetLeft(DestinationPin, endNode.X - 12);
                Canvas.SetTop(DestinationPin, endNode.Y - 12);
            }

            // 2. Attempt to calculate the shortest path
            var path = _pathEngine.FindShortestPath(_nodes, _edges, kioskNodeId, destinationNodeId);

            // If no path is found (missing edges in DB), exit without drawing the line
            if (path == null || path.Count == 0) return;

            // 3. Clear the old line and draw the new one
            RouteLine.Points.Clear();
            foreach (var node in path)
            {
                RouteLine.Points.Add(new Point(node.X, node.Y));
            }
        }

        private void GenerateQRCode(string targetName, int targetNodeId)
        {
            // Updated payload to use the Node ID
            string payloadUrl = $"https://smartmall.lk/navigate?destNode={targetNodeId}&shop={Uri.EscapeDataString(targetName)}";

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

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        // --- THE COORDINATE MAPPING TRICK ---
        // Click anywhere on your map to print the exact X and Y coordinates to Visual Studio's Output window
        private void MapCanvas_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            var position = e.GetPosition(MapCanvas);
            System.Diagnostics.Debug.WriteLine($"New Node -> X: {Math.Round(position.X)}, Y: {Math.Round(position.Y)}");
        }
    

    }
}