/*using System;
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
*/
/*
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using QRCoder;

namespace SmartMall.Kiosk
{
    public partial class MapNavigationWindow : Window
    {
        // Fixed kiosk coordinates on the map canvas.
        private const double KioskX = 141;
        private const double KioskY = 32;

        // API URL: change the port if your API uses a different one.
        private static readonly HttpClient ApiClient = new HttpClient
        {
            BaseAddress = new Uri("https://localhost:7006/")
        };

        // The predefined route's start and destination node IDs.
        private const int FirstRouteNodeId = 5;
        private const int DestinationNodeId = 1;

        public MapNavigationWindow(
            string targetName,
            double targetX,
            double targetY)
        {
            InitializeComponent();

            DestinationTitle.Text = $"Route to {targetName}";

            // Keep the existing QR code feature.
            GenerateQRCode(targetName, targetX, targetY);

            // Load the route from the API after the window is initialized.
            Loaded += async (sender, e) =>
            {
                await LoadAndDrawRouteAsync(targetName);
            };
        }

        // Data returned by GET /api/MapNodes.
        private class MapNodeDto
        {
            public int Id { get; set; }
            public string Name { get; set; } = string.Empty;
            public double X { get; set; }
            public double Y { get; set; }
            public int FloorId { get; set; }
        }

        // Data returned by GET /api/MapEdges.
        private class MapEdgeDto
        {
            public int Id { get; set; }
            public int StartNodeId { get; set; }
            public int EndNodeId { get; set; }
            public double Distance { get; set; }
        }

        private async Task LoadAndDrawRouteAsync(string targetName)
        {
            try
            {
                // Retrieve saved map nodes and edges from the API.
                var nodes = await ApiClient.GetFromJsonAsync<List<MapNodeDto>>(
                    "api/MapNodes");

                var edges = await ApiClient.GetFromJsonAsync<List<MapEdgeDto>>(
                    "api/MapEdges");

                if (nodes == null || edges == null)
                {
                    MessageBox.Show("Could not load map data.");
                    return;
                }

                // This initial route is specifically for Samsung.
                if (!targetName.Contains(
                    "Samsung", StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show(
                        "The predefined corridor route is currently configured for Samsung.");
                    return;
                }

                var nodeLookup = nodes.ToDictionary(node => node.Id);

                if (!nodeLookup.ContainsKey(FirstRouteNodeId) ||
                    !nodeLookup.ContainsKey(DestinationNodeId))
                {
                    MessageBox.Show(
                        "Route nodes 5 or 9 were not found in the database.");
                    return;
                }

                // Follow the saved edges from node 5 to node 9.
                var routeIds = FindRoute(
                    FirstRouteNodeId,
                    DestinationNodeId,
                    edges);

                if (routeIds == null)
                {
                    MessageBox.Show(
                        "No connected route was found between nodes 5 and 9.");
                    return;
                }

                var routeNodes = routeIds
                    .Select(id => nodeLookup[id])
                    .ToList();

                // Use the database entrance coordinates for the destination pin.
                var destination = routeNodes.Last();

                Canvas.SetLeft(DestinationPin, destination.X - 12);
                Canvas.SetTop(DestinationPin, destination.Y - 12);

                // Position the kiosk pin at the correct starting point.
                Canvas.SetLeft(KioskPin, KioskX - 10);
                Canvas.SetTop(KioskPin, KioskY - 10);

                // Draw the route from the kiosk.
                RouteLine.Points.Clear();
                RouteLine.Points.Add(new Point(KioskX, KioskY));

                foreach (var node in routeNodes)
                {
                    RouteLine.Points.Add(new Point(node.X, node.Y));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load the navigation route.\n\n" +
                    "Check that SmartMall.API is running and the API URL is correct.\n\n" +
                    ex.Message,
                    "Navigation Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        // Find a connected route using the edges stored in the database.
        // This follows the graph connections; it does not calculate the
        // shortest route.
        private static List<int>? FindRoute(
            int startNodeId,
            int destinationNodeId,
            List<MapEdgeDto> edges)
        {
            var queue = new Queue<int>();
            var previous = new Dictionary<int, int>();
            var visited = new HashSet<int>();

            queue.Enqueue(startNodeId);
            visited.Add(startNodeId);

            while (queue.Count > 0)
            {
                int current = queue.Dequeue();

                if (current == destinationNodeId)
                    break;

                foreach (var edge in edges)
                {
                    int nextNodeId;

                    if (edge.StartNodeId == current)
                    {
                        nextNodeId = edge.EndNodeId;
                    }
                    else if (edge.EndNodeId == current)
                    {
                        // Allow travel in either direction along an edge.
                        nextNodeId = edge.StartNodeId;
                    }
                    else
                    {
                        continue;
                    }

                    if (visited.Add(nextNodeId))
                    {
                        previous[nextNodeId] = current;
                        queue.Enqueue(nextNodeId);
                    }
                }
            }

            if (!visited.Contains(destinationNodeId))
                return null;

            var route = new List<int>();
            int nodeId = destinationNodeId;

            route.Add(nodeId);

            while (nodeId != startNodeId)
            {
                nodeId = previous[nodeId];
                route.Add(nodeId);
            }

            route.Reverse();
            return route;
        }

        // Existing QR code generation.
        private void GenerateQRCode(
            string targetName,
            double targetX,
            double targetY)
        {
            string payloadUrl =
                $"https://smartmall.lk/navigate?destX={targetX}" +
                $"&destY={targetY}&shop={Uri.EscapeDataString(targetName)}";

            using QRCodeGenerator qrGenerator = new QRCodeGenerator();

            using QRCodeData qrCodeData = qrGenerator.CreateQrCode(
                payloadUrl,
                QRCodeGenerator.ECCLevel.Q);

            PngByteQRCode qrCode = new PngByteQRCode(qrCodeData);
            byte[] qrBytes = qrCode.GetGraphic(20);

            using (MemoryStream ms = new MemoryStream(qrBytes))
            {
                BitmapImage image = new BitmapImage();
                image.BeginInit();
                image.CacheOption = BitmapCacheOption.OnLoad;
                image.StreamSource = ms;
                image.EndInit();

                QrCodeImage.Source = image;
            }
        }

        private void CloseButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            Close();
        }
    }
}
*/

using QRCoder;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace SmartMall.Kiosk
{
    public partial class MapNavigationWindow : Window
    {
        // Fixed kiosk coordinates. The kiosk is not a database node.
        private const double KioskX = 141;
        private const double KioskY = 32;

        // Existing corridor node connected to the kiosk.
        private const int KioskCorridorNodeId = 5;

        //Connecting to the API
        private static readonly HttpClient ApiClient = new HttpClient
        {
            BaseAddress = new Uri("https://localhost:7006/")
        };

        private readonly string _targetName;
        private readonly double _targetX;
        private readonly double _targetY;
        private readonly int? _destinationNodeId;

        // Backward-compatible constructor.
        // Existing code passing three arguments will still compile.
        public MapNavigationWindow(
            string targetName,
            double targetX,
            double targetY)
            : this(targetName, targetX, targetY, null)
        {
        }

        // Constructor for callers that already know the MapNodeId.
        public MapNavigationWindow(
            string targetName,
            double targetX,
            double targetY,
            int destinationNodeId)
            : this(targetName, targetX, targetY,
                   (int?)destinationNodeId)
        {
        }

        // Shared constructor used by both overloads.
        private MapNavigationWindow(
            string targetName,
            double targetX,
            double targetY,
            int? destinationNodeId)
        {
            InitializeComponent();

            _targetName = targetName;
            _targetX = targetX;
            _targetY = targetY;
            _destinationNodeId = destinationNodeId;

            DestinationTitle.Text = $"Route to {targetName}";

            GenerateQRCode(targetName, targetX, targetY);

            Loaded += async (sender, e) =>
            {
                await LoadAndDrawRouteAsync();
            };
        }

        private class MapNodeDto
        {
            public int Id { get; set; }
            public string Name { get; set; } = string.Empty;
            public double X { get; set; }
            public double Y { get; set; }
            public int FloorId { get; set; }
        }

        private class MapEdgeDto
        {
            public int Id { get; set; }
            public int StartNodeId { get; set; }
            public int EndNodeId { get; set; }
            public double Distance { get; set; }
        }

        private async Task LoadAndDrawRouteAsync()
        {
            try
            {
                var nodes =
                    await ApiClient.GetFromJsonAsync<List<MapNodeDto>>(
                        "api/MapNodes");

                var edges =
                    await ApiClient.GetFromJsonAsync<List<MapEdgeDto>>(
                        "api/MapEdges");

                if (nodes == null || edges == null)
                {
                    MessageBox.Show("Could not load map nodes or edges.");
                    return;
                }

                var nodeLookup = nodes.ToDictionary(n => n.Id);

                if (!nodeLookup.TryGetValue(
                    KioskCorridorNodeId, out var startNode))
                {
                    MessageBox.Show(
                        $"Corridor node {KioskCorridorNodeId} was not found.");
                    return;
                }

                MapNodeDto? destination = null;

                // Prefer the explicitly supplied MapNodeId.
                if (_destinationNodeId.HasValue)
                {
                    nodeLookup.TryGetValue(
                        _destinationNodeId.Value, out destination);
                }
                else
                {
                    // Compatibility fallback for existing three-argument
                    // constructor calls: try the destination name first.
                    destination = nodes.FirstOrDefault(n =>
                        string.Equals(
                            n.Name.Trim(),
                            _targetName.Trim(),
                            StringComparison.OrdinalIgnoreCase));

                    // If names don't match, use the closest node to the
                    // supplied shop coordinates, within a small tolerance.
                    if (destination == null)
                    {
                        destination = nodes
                            .Where(n =>
                                Math.Abs(n.X - _targetX) <= 2 &&
                                Math.Abs(n.Y - _targetY) <= 2)
                            .OrderBy(n =>
                                Math.Pow(n.X - _targetX, 2) +
                                Math.Pow(n.Y - _targetY, 2))
                            .FirstOrDefault();
                    }
                }

                if (destination == null)
                {
                    MessageBox.Show(
                        $"Could not identify a map destination for " +
                        $"{_targetName}.\n\n" +
                        "Check the shop's MapNodeId, node name, or coordinates.");
                    return;
                }

                if (startNode.FloorId != destination.FloorId)
                {
                    MessageBox.Show(
                        "The kiosk corridor and destination are on different " +
                        "floors. This navigation method currently supports " +
                        "same-floor routes only.");
                    return;
                }

                var routeIds = FindRoute(
                    KioskCorridorNodeId,
                    destination.Id,
                    edges);

                if (routeIds == null)
                {
                    MessageBox.Show(
                        $"No connected corridor route was found to " +
                        $"{_targetName}.\n\n" +
                        "Check the MapEdges table and ensure the shop entrance " +
                        "connects to the corridor network.");
                    return;
                }

                var routeNodes = routeIds
                    .Select(id => nodeLookup[id])
                    .ToList();

                // Position the kiosk and destination markers.
                Canvas.SetLeft(KioskPin, KioskX - 10);
                Canvas.SetTop(KioskPin, KioskY - 10);

                Canvas.SetLeft(
                    DestinationPin, destination.X - 12);
                Canvas.SetTop(
                    DestinationPin, destination.Y - 12);

                // Draw the kiosk-to-corridor connection and the saved route.
                RouteLine.Points.Clear();
                RouteLine.Points.Add(new Point(KioskX, KioskY));

                foreach (var node in routeNodes)
                {
                    RouteLine.Points.Add(new Point(node.X, node.Y));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load the navigation route.\n\n" +
                    "Check that SmartMall.API is running and the API URL " +
                    "is correct.\n\n" + ex.Message,
                    "Navigation Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        // Breadth-First Search (BFS) through the predefined MapEdges.
        // This finds a connected route, not necessarily the shortest one.
        private static List<int>? FindRoute(
            int startNodeId,
            int destinationNodeId,
            List<MapEdgeDto> edges)
        {
            var queue = new Queue<int>();
            var previous = new Dictionary<int, int>();
            var visited = new HashSet<int>();

            queue.Enqueue(startNodeId);
            visited.Add(startNodeId);

            while (queue.Count > 0)
            {
                int current = queue.Dequeue();

                if (current == destinationNodeId)
                    break;

                foreach (var edge in edges)
                {
                    int nextNodeId;

                    if (edge.StartNodeId == current)
                        nextNodeId = edge.EndNodeId;
                    else if (edge.EndNodeId == current)
                        nextNodeId = edge.StartNodeId;
                    else
                        continue;

                    if (visited.Add(nextNodeId))
                    {
                        previous[nextNodeId] = current;
                        queue.Enqueue(nextNodeId);
                    }
                }
            }

            if (!visited.Contains(destinationNodeId))
                return null;

            var route = new List<int>();
            int nodeId = destinationNodeId;

            route.Add(nodeId);

            while (nodeId != startNodeId)
            {
                if (!previous.TryGetValue(nodeId, out int previousNodeId))
                    return null;

                nodeId = previousNodeId;
                route.Add(nodeId);
            }

            route.Reverse();
            return route;
        }

        private void GenerateQRCode(
            string targetName,
            double targetX,
            double targetY)
        {
            string payloadUrl =
                $"https://smartmall.lk/navigate?destX={targetX}" +
                $"&destY={targetY}" +
                $"&shop={Uri.EscapeDataString(targetName)}";

            using QRCodeGenerator qrGenerator = new QRCodeGenerator();

            using QRCodeData qrCodeData = qrGenerator.CreateQrCode(
                payloadUrl,
                QRCodeGenerator.ECCLevel.Q);

            PngByteQRCode qrCode = new PngByteQRCode(qrCodeData);
            byte[] qrBytes = qrCode.GetGraphic(20);

            using (MemoryStream ms = new MemoryStream(qrBytes))
            {
                BitmapImage image = new BitmapImage();

                image.BeginInit();
                image.CacheOption = BitmapCacheOption.OnLoad;
                image.StreamSource = ms;
                image.EndInit();

                QrCodeImage.Source = image;
            }
        }

        private void CloseButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            Close();
        }
    }
}

