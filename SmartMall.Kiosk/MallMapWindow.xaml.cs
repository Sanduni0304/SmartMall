using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.Web.WebView2.Core;

namespace SmartMall.Kiosk
{
    public partial class MallMapWindow : Window
    {
        public MallMapWindow()
        {
            InitializeComponent();

            // Show the page background while the 3D page loads.
            Map3D.DefaultBackgroundColor = System.Drawing.Color.FromArgb(242, 247, 252);

            Loaded += async (_, _) => await InitMapAsync();
        }

        // Start WebView2 and open the local 3D map page.
        private async Task InitMapAsync()
        {
            try
            {
                // Keep WebView2 data in LocalAppData (safe when installed in Program Files).
                string userData = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "SmartMallKiosk", "WebView2");

                var env = await CoreWebView2Environment.CreateAsync(null, userData);
                await Map3D.EnsureCoreWebView2Async(env);

                // Kiosk settings.
                var settings = Map3D.CoreWebView2.Settings;
                settings.AreDefaultContextMenusEnabled = false;
                settings.IsZoomControlEnabled = false;
                settings.IsStatusBarEnabled = false;
                settings.AreDevToolsEnabled = true;   // set to false for the final kiosk build

                // Map Assests/Map3D (next to the .exe) to a virtual address.
                string mapFolder = Path.Combine(AppContext.BaseDirectory, "Assests", "Map3D");
                Map3D.CoreWebView2.SetVirtualHostNameToFolderMapping(
                    "smartmall.local", mapFolder,
                    CoreWebView2HostResourceAccessKind.Allow);

                Map3D.CoreWebView2.Navigate("https://smartmall.local/index.html");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not start the 3D map.\n\n" + ex.Message,
                    "Mall Map", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        // Switch the 3D map to the selected floor.
        private async void FloorButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button button)
                return;

            string floor = button.Tag?.ToString() ?? "first";

            SetActiveFloorButton(button);

            if (Map3D.CoreWebView2 != null)
                await Map3D.CoreWebView2.ExecuteScriptAsync($"showFloor('{floor}')");
        }

        // Highlight the selected floor button.
        private void SetActiveFloorButton(Button active)
        {
            foreach (Button b in new[] { GroundFloorButton, FirstFloorButton })
            {
                bool isActive = b == active;

                b.Background = isActive
                    ? new SolidColorBrush(Color.FromRgb(8, 102, 217))
                    : new SolidColorBrush(Color.FromRgb(237, 243, 250));

                b.Foreground = isActive
                    ? Brushes.White
                    : new SolidColorBrush(Color.FromRgb(16, 38, 74));

                b.FontWeight = isActive ? FontWeights.Bold : FontWeights.Normal;
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }

        protected override void OnClosed(EventArgs e)
        {
            Map3D.Dispose();   // release the browser process
            base.OnClosed(e);
        }
    }
}