
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace SmartMall.Kiosk
{
    public partial class Facilities : Window
    {
        private readonly List<KioskFacilityDTO> _allFacilities = new();

        private readonly HttpClient _httpClient = new()
        {
            BaseAddress = new Uri("https://localhost:7006/")
        };

        public Facilities()
        {
            InitializeComponent();
            Loaded += Facilities_Loaded;
        }

        private async void Facilities_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                // Load facilities from API
                var facilities =
                    await _httpClient.GetFromJsonAsync<List<KioskFacilityDTO>>(
                        "api/Facilities");

                _allFacilities.Clear();

                if (facilities != null)
                {
                    _allFacilities.AddRange(facilities);
                }

                // Facilities API currently provides no CategoryName.
                // Show All so every facility remains visible.
                var categories = new List<KioskCategoryDTO>
                {
                    new KioskCategoryDTO
                    {
                        Id = 0,
                        Name = "All",
                        CategoryType = "Facilities"
                    }
                };

                CategoryList.ItemsSource = categories;
                CategoryList.SelectedIndex = 0;

                ApplyFilters();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not load facilities from the API.\n\n" + ex.Message,
                    "Facilities Connection Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void ApplyFilters()
        {
            if (!IsLoaded)
                return;

            string searchText = SearchBox.Text?.Trim() ?? "";

            if (searchText.Equals(
                "Search facilities and services...",
                StringComparison.OrdinalIgnoreCase))
            {
                searchText = "";
            }

            var filtered = _allFacilities
                .Where(f =>
                    (f.Name ?? "").Contains(
                        searchText, StringComparison.OrdinalIgnoreCase)
                    ||
                    (f.Description ?? "").Contains(
                        searchText, StringComparison.OrdinalIgnoreCase)
                    ||
                    (f.LocationText ?? "").Contains(
                        searchText, StringComparison.OrdinalIgnoreCase))
                .ToList();

            FacilitiesList.ItemsSource = filtered;
        }

        private void SearchBox_TextChanged(
            object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void CategoryList_SelectionChanged(
            object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void FacilitiesList_SelectionChanged(
            object sender, SelectionChangedEventArgs e)
        {
            if (FacilitiesList.SelectedItem is not KioskFacilityDTO facility)
                return;

            // Allow the same facility to be clicked again.
            FacilitiesList.SelectedItem = null;

            var floors = (facility.LocationText ?? "")
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(f => f.Trim())
                .Where(f => !string.IsNullOrWhiteSpace(f))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (floors.Count == 0)
            {
                MessageBox.Show("No floors available for this facility.");
                return;
            }

            var floorWindow = new Window
            {
                Title = facility.Name + " - Select Floor",
                Width = 520,
                Height = 580,
                Owner = this,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                ResizeMode = ResizeMode.NoResize,
                Background = new SolidColorBrush(
                    Color.FromRgb(244, 247, 251))
            };

            var panel = new StackPanel
            {
                Margin = new Thickness(30)
            };

            panel.Children.Add(new TextBlock
            {
                Text = facility.Name,
                FontSize = 30,
                FontWeight = FontWeights.Bold,
                Foreground = new SolidColorBrush(
                    Color.FromRgb(10, 25, 47)),
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 0, 0, 10)
            });

            panel.Children.Add(new TextBlock
            {
                Text = "Select a floor",
                FontSize = 20,
                Margin = new Thickness(0, 0, 0, 20)
            });

            foreach (string floor in floors)
            {
                var floorButton = new Button
                {
                    Content = floor,
                    FontSize = 22,
                    FontWeight = FontWeights.SemiBold,
                    Height = 65,
                    Margin = new Thickness(0, 0, 0, 12),
                    Background = new SolidColorBrush(
                        Color.FromRgb(245, 158, 11)),
                    Foreground = Brushes.White,
                    BorderThickness = new Thickness(0),
                    Cursor = System.Windows.Input.Cursors.Hand
                };

                floorButton.Click += (s, args) =>
                {
                    var detailsWindow = new FacilitiesDetailsWindow(
                        facility,
                        floor)
                    {
                        Owner = floorWindow,
                        WindowStartupLocation =
                            WindowStartupLocation.CenterOwner
                    };

                    detailsWindow.ShowDialog();
                };

                panel.Children.Add(floorButton);
            }

            var closeButton = new Button
            {
                Content = "Back",
                Height = 45,
                FontSize = 18,
                Margin = new Thickness(0, 10, 0, 0)
            };

            closeButton.Click += (s, args) => floorWindow.Close();
            panel.Children.Add(closeButton);

            floorWindow.Content = new ScrollViewer
            {
                Content = panel,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto
            };

            floorWindow.ShowDialog();
        }

        private void SearchBox_GotFocus(
            object sender, RoutedEventArgs e)
        {
            if (SearchBox.Text ==
                "Search facilities and services...")
            {
                SearchBox.Clear();
                SearchBox.Foreground =
                    new SolidColorBrush(Colors.Black);
            }
        }

        private void Back_Click(
            object sender, RoutedEventArgs e)
        {
            Close();
        }
    }

    public class KioskFacilityDTO
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string IconUrl { get; set; } = string.Empty;

        public int? CategoryId { get; set; }

        public string CategoryName { get; set; } = string.Empty;

        public int? FloorId { get; set; }

        public string LocationText { get; set; } = string.Empty;

        public string OpenTime { get; set; } = string.Empty;

        public string CloseTime { get; set; } = string.Empty;

        public string HotlineNumber { get; set; } = string.Empty;
    }
}
