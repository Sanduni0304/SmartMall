
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace SmartMall.Kiosk
{
    public partial class MallMapWindow : Window
    {
        private double _zoomLevel = 1.0;

        public MallMapWindow()
        {
            InitializeComponent();
        }

        // Display the selected floor's map.
        private void FloorButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button button)
                return;

            string selectedFloor = button.Tag?.ToString() ?? "";

            string imagePath = selectedFloor switch
            {
                "Ground Floor" =>
                    "pack://application:,,,/SmartMall.Kiosk;component/Images/mall_map_ground.png",

                "First Floor" =>
                    "pack://application:,,,/SmartMall.Kiosk;component/Images/mall_map.jpeg",

                "Second Floor" =>
                    "pack://application:,,,/SmartMall.Kiosk;component/Images/mall_map_2.png",

                _ => ""
            };

            if (string.IsNullOrEmpty(imagePath))
                return;

            // Load the selected map image.
            FloorMapImage.Source = new BitmapImage(
                new Uri(imagePath, UriKind.Absolute));

            // Update the floor title.
            FloorTitle.Text = selectedFloor.ToUpper();

            // Reset zoom when changing floors.
            _zoomLevel = 1.0;
            UpdateZoom();

            MapScrollViewer.ScrollToHorizontalOffset(0);
            MapScrollViewer.ScrollToVerticalOffset(0);

            // Update the selected floor button's appearance.
            foreach (Button floorButton in FindVisualChildren<Button>(this))
            {
                if (floorButton.Tag is string floorName &&
                    (floorName == "Ground Floor" ||
                     floorName == "First Floor" ||
                     floorName == "Second Floor"))
                {
                    floorButton.Background =
                        new SolidColorBrush(Color.FromRgb(237, 243, 250));

                    floorButton.Foreground =
                        new SolidColorBrush(Color.FromRgb(16, 38, 74));
                }
            }

            button.Background =
                new SolidColorBrush(Color.FromRgb(8, 102, 217));

            button.Foreground = Brushes.White;
        }

        // Zoom in.
        private void ZoomIn_Click(object sender, RoutedEventArgs e)
        {
            _zoomLevel = Math.Min(_zoomLevel + 0.25, 3.0);
            UpdateZoom();
        }

        // Zoom out.
        private void ZoomOut_Click(object sender, RoutedEventArgs e)
        {
            _zoomLevel = Math.Max(_zoomLevel - 0.25, 0.5);
            UpdateZoom();
        }

        // Reset zoom.
        private void ResetZoom_Click(object sender, RoutedEventArgs e)
        {
            _zoomLevel = 1.0;
            UpdateZoom();

            MapScrollViewer.ScrollToHorizontalOffset(0);
            MapScrollViewer.ScrollToVerticalOffset(0);
        }

        // Apply the zoom level to the map.
        private void UpdateZoom()
        {
            MapScaleTransform.ScaleX = _zoomLevel;
            MapScaleTransform.ScaleY = _zoomLevel;

            MapViewbox.UpdateLayout();
        }

        // Find floor buttons in the window.
        private static IEnumerable<T> FindVisualChildren<T>(
            DependencyObject parent) where T : DependencyObject
        {
            int childCount = VisualTreeHelper.GetChildrenCount(parent);

            for (int i = 0; i < childCount; i++)
            {
                DependencyObject child =
                    VisualTreeHelper.GetChild(parent, i);

                if (child is T item)
                    yield return item;

                foreach (T descendant in FindVisualChildren<T>(child))
                    yield return descendant;
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }
    }
}
