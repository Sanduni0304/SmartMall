using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace SmartMall.Kiosk
{
    // =========================================================
    // VALUE CONVERTER (Must be top-level namespace member for XAML)
    // =========================================================
    public class UrlToImageConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string url = value as string;

            if (string.IsNullOrWhiteSpace(url))
                return null;

            try
            {
                var bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.UriSource = new Uri(url, UriKind.Absolute);

                // Background Thread
                bitmap.CreateOptions = BitmapCreateOptions.IgnoreColorProfile;
                bitmap.CacheOption = BitmapCacheOption.OnDemand;

                bitmap.EndInit();
                return bitmap;
            }
            catch
            {
                return null;
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    // =========================================================
    // WINDOW CODE-BEHIND
    // =========================================================
    public partial class Entertainment : Window
    {
        
        private List<EntertainmentModel> entertainmentData;

        public Entertainment()
        {
            InitializeComponent();
            LoadEntertainment();
        }

        // ==========================================
        // DISPLAY ENTERTAINMENT (FIXED)
        // ==========================================
        private void DisplayEntertainment(List<EntertainmentModel> list)
        {
            // clear stackpanel
            EntertainmentList.Children.Clear();

            foreach (var item in list)
            {
                
                Border card = CreateEntertainmentCard(item);
                EntertainmentList.Children.Add(card);
            }
        }

        // ==========================================
        // CREATE CARD UI & POPUP LOGIC
        // ==========================================
        private Border CreateEntertainmentCard(EntertainmentModel item)
        {
            try
            {
                Background = Brushes.White,
                BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#E2E8F0")),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(16),
                Margin = new Thickness(0, 0, 0, 16),
                Padding = new Thickness(20),
                Cursor = Cursors.Hand
            };

            Grid grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto }); // Image Box
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) }); // Details
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto }); // Right Arrow

            // 1. Placeholder Image/Icon Box
            Border imageBox = new Border
            {
                Width = 70,
                Height = 70,
                Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F1F5F9")),
                CornerRadius = new CornerRadius(12),
                Margin = new Thickness(0, 0, 20, 0)
            };

            TextBlock iconText = new TextBlock
            {
                Text = item.Category?.Name == "Cinema" ? "🎬" : item.Category?.Name == "Activities" ? "🎮" : "🎟️",
                FontSize = 30,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };
            imageBox.Child = iconText;
            Grid.SetColumn(imageBox, 0);

            // 2. Info Details
            StackPanel infoPanel = new StackPanel { VerticalAlignment = VerticalAlignment.Center };

            TextBlock titleText = new TextBlock
            {
                Text = item.Name,
                FontSize = 20,
                FontWeight = FontWeights.Bold,
                Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#0F172A")),
                Margin = new Thickness(0, 0, 0, 4)
            };

            TextBlock categoryText = new TextBlock
            {
                Text = item.Category?.Name ?? "General",
                FontSize = 14,
                Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#64748B")),
                Margin = new Thickness(0, 0, 0, 2)
            };

            TextBlock floorText = new TextBlock
            {
                Text = $"Level {item.Floor?.Level} •",
                FontSize = 14,
                Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#64748B"))
            };

            infoPanel.Children.Add(titleText);
            infoPanel.Children.Add(categoryText);
            infoPanel.Children.Add(floorText);
            Grid.SetColumn(infoPanel, 1);

            // 3. Right Arrow (>)
            TextBlock arrowText = new TextBlock
            {
                Text = ">",
                FontSize = 22,
                FontWeight = FontWeights.Bold,
                Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#CBD5E1")),
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(10, 0, 10, 0)
            };
            Grid.SetColumn(arrowText, 2);

            grid.Children.Add(imageBox);
            grid.Children.Add(infoPanel);
            grid.Children.Add(arrowText);

            card.Child = grid;

            // Click Event for Opening Custom Popup
            card.MouseLeftButtonUp += (s, e) => OpenPopup(item);

            return card;
        }

        private void OpenPopup(EntertainmentModel item)
        {
            lblName.Text = item.Name;
            lblCategory.Text = item.Category?.Name ?? "General";
            lblLocation.Text = $"Level {item.Floor?.Level} •";
            lblHours.Text = string.IsNullOrEmpty(item.Hours) ? "8:00 AM - 10:00 PM" : item.Hours;
            lblHotline.Text = string.IsNullOrEmpty(item.Hotline) ? "0776649644" : item.Hotline;

            DetailPopupOverlay.Visibility = Visibility.Visible;
            DetailPopup.Visibility = Visibility.Visible;
        }

        private void ClosePopup_Click(object sender, RoutedEventArgs e)
        {
            DetailPopupOverlay.Visibility = Visibility.Collapsed;
            DetailPopup.Visibility = Visibility.Collapsed;
        }

        private void Navigate_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Navigating to destination...", "SmartMall Navigation");
        }

        // ==========================================
        // LOAD ENTERTAINMENT DATA
        // ==========================================
        private void LoadEntertainment()
        {
            entertainmentData = new List<EntertainmentModel>();

            entertainmentData.Add(
                EntertainmentFactory.Create("Movie Theaters", categoryId: 1, floorId: 3)
            );

            entertainmentData.Add(
                EntertainmentFactory.Create("Gaming Zone", categoryId: 2, floorId: 3)
            );

            entertainmentData.Add(
                EntertainmentFactory.Create("Kids Play Area", categoryId: 3, floorId: 2)
            );

            entertainmentData.Add(
                EntertainmentFactory.Create("Upcoming Events", categoryId: 4, floorId: 1)
            );

            // Populate mock navigation properties for UI display testing
            foreach (var item in entertainmentData)
            {
                if (item.CategoryId == 1) item.Category = new Category { Id = 1, Name = "Cinema" };
                else if (item.CategoryId == 2) item.Category = new Category { Id = 2, Name = "Activities" };
                else if (item.CategoryId == 3) item.Category = new Category { Id = 3, Name = "Kid Zone" };
                else if (item.CategoryId == 4) item.Category = new Category { Id = 4, Name = "Events" };

                item.Floor = new Floor { Id = item.FloorId ?? 1, Level = item.FloorId ?? 1 };
            }

            // All data display karanawa
            DisplayEntertainment(entertainmentData);
        }

        // ==========================================
        // CATEGORY FILTERS
        // ==========================================
        private void Cinema_Click(object sender, RoutedEventArgs e)
        {
            DisplayEntertainment(
                entertainmentData
                    .Where(x => x.Category?.Name == "Cinema")
                    .ToList()
            );
        }

        private void Events_Click(object sender, RoutedEventArgs e)
        {
            DisplayEntertainment(
                entertainmentData
                    .Where(x => x.Category?.Name == "Events")
                    .ToList()
            );
        }

        private void Activities_Click(object sender, RoutedEventArgs e)
        {
            DisplayEntertainment(
                entertainmentData
                    .Where(x => x.Category?.Name == "Activities")
                    .ToList()
            );
        }

        private void Kids_Click(object sender, RoutedEventArgs e)
        {
            DisplayEntertainment(
                entertainmentData
                    .Where(x => x.Category?.Name == "Kid Zone")
                    .ToList()
            );
        }
    }

        // ==========================================
        // SEARCH & BACK
        // ==========================================
        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            string search = txtSearch.Text.ToLower();

            var result = entertainmentData
                .Where(x =>
                    x.Name.ToLower().Contains(search) ||
                    (x.Category != null && x.Category.Name.ToLower().Contains(search)))
                .ToList();

            DisplayEntertainment(result);
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}