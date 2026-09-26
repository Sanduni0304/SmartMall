using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace SmartMall.Kiosk
{
    /// <summary>
    /// Interaction logic for FoodDiningWindow.xaml
    /// </summary>
    public partial class FoodDiningWindow : Window
    {
        // =========================================================
        // API connection
        // =========================================================
        // HttpClient is used by the WPF kiosk to communicate
        // with the ASP.NET Core Web API.
        private readonly HttpClient _httpClient =
            new HttpClient
            {
                BaseAddress = new Uri("https://localhost:7006/")
            };


        // =========================================================
        // Constructor
        // =========================================================
        public FoodDiningWindow()
        {
            InitializeComponent();

            // Load Food & Dining data when the window opens.
            Loaded += FoodDiningWindow_Loaded;
        }


        // =========================================================
        // Load Food & Dining data
        // =========================================================
        private async void FoodDiningWindow_Loaded(
            object sender,
            RoutedEventArgs e)
        {
            await LoadFoodDining();
        }


        // =========================================================
        // Get Food & Dining data from the API
        // =========================================================
        private async Task LoadFoodDining()
        {
            try
            {
                // Request Food & Dining records from:
                // GET https://localhost:7006/api/FoodDining
                var foodDining = await _httpClient
                    .GetFromJsonAsync<List<FoodDiningDTO>>(
                        "api/FoodDining");

                // Clear any existing restaurant rows.
                RestaurantsPanel.Children.Clear();

                // Create one UI row for each restaurant
                // returned by the Food & Dining API.
                if (foodDining != null)
                {
                    foreach (var restaurant in foodDining)
                    {
                        AddRestaurantRow(restaurant);
                    }
                }

                // Temporary test:
                // Show how many records were received.
               // MessageBox.Show(
                  //  $"Food & Dining records received: {foodDining?.Count ?? 0}");
            }
            catch (Exception ex)
            {
                // Display connection/API errors while testing.
                MessageBox.Show(
                    $"Could not load Food & Dining data.\n\n{ex.Message}",
                    "Food & Dining Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        // =========================================================
        // Create one restaurant row
        // =========================================================
        private void AddRestaurantRow(FoodDiningDTO restaurant)
        {
            // Main card for the restaurant.
            Border restaurantCard = new Border
            {
                Height = 145,
                Background = System.Windows.Media.Brushes.White,
                BorderBrush = new System.Windows.Media.SolidColorBrush(
                    System.Windows.Media.Color.FromRgb(220, 228, 239)),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(18),
                Margin = new Thickness(0, 0, 0, 18),
                Padding = new Thickness(20)
            };

            // =====================================================
            // Make the restaurant card clickable
            // =====================================================

            restaurantCard.MouseLeftButtonUp += (sender, e) =>
            {
                // Open the details window for the selected restaurant.
                FoodDiningDetailsWindow detailsWindow =
                    new FoodDiningDetailsWindow(restaurant);

                detailsWindow.Show();

                // Close the Food & Dining list window.
                this.Close();
            };

            // Layout inside the restaurant card.
            Grid cardGrid = new Grid();

            cardGrid.ColumnDefinitions.Add(
                new ColumnDefinition { Width = new GridLength(145) });

            cardGrid.ColumnDefinitions.Add(
                new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            cardGrid.ColumnDefinitions.Add(
                new ColumnDefinition { Width = new GridLength(60) });


            // =====================================================
            // Logo placeholder
            // =====================================================

            Border logoBox = new Border
            {
                Width = 110,
                Height = 105,
                Background = new System.Windows.Media.SolidColorBrush(
                    System.Windows.Media.Color.FromRgb(241, 244, 249)),
                CornerRadius = new CornerRadius(12),
                HorizontalAlignment = HorizontalAlignment.Left
            };

            TextBlock logoText = new TextBlock
            {
                Text = "LOGO",
                Foreground = new System.Windows.Media.SolidColorBrush(
                    System.Windows.Media.Color.FromRgb(154, 169, 189)),
                FontWeight = FontWeights.SemiBold,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };

            logoBox.Child = logoText;

            Grid.SetColumn(logoBox, 0);
            cardGrid.Children.Add(logoBox);


            // =====================================================
            // Restaurant information
            // =====================================================

            StackPanel informationPanel = new StackPanel
            {
                VerticalAlignment = VerticalAlignment.Center
            };

            TextBlock nameText = new TextBlock
            {
                Text = restaurant.Name,
                FontSize = 24,
                FontWeight = FontWeights.Bold,
                Foreground = new System.Windows.Media.SolidColorBrush(
                    System.Windows.Media.Color.FromRgb(16, 29, 56))
            };

            TextBlock cuisineText = new TextBlock
            {
                Text = restaurant.Cuisine,
                FontSize = 18,
                Foreground = new System.Windows.Media.SolidColorBrush(
                    System.Windows.Media.Color.FromRgb(96, 113, 138)),
                Margin = new Thickness(0, 5, 0, 0)
            };

            TextBlock locationText = new TextBlock
            {
                Text = $"Level {restaurant.FloorLevel}  •  {restaurant.UnitNumber}",
                FontSize = 16,
                Foreground = new System.Windows.Media.SolidColorBrush(
                    System.Windows.Media.Color.FromRgb(154, 169, 189)),
                Margin = new Thickness(0, 5, 0, 0)
            };

            informationPanel.Children.Add(nameText);
            informationPanel.Children.Add(cuisineText);
            informationPanel.Children.Add(locationText);

            Grid.SetColumn(informationPanel, 1);
            cardGrid.Children.Add(informationPanel);


            // =====================================================
            // Details arrow
            // =====================================================

            TextBlock arrowText = new TextBlock
            {
                Text = "›",
                FontSize = 42,
                Foreground = new System.Windows.Media.SolidColorBrush(
                    System.Windows.Media.Color.FromRgb(183, 196, 214)),
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };

            Grid.SetColumn(arrowText, 2);
            cardGrid.Children.Add(arrowText);


            // Put the Grid inside the restaurant card.
            restaurantCard.Child = cardGrid;

            // Add the completed card to the restaurant list.
            RestaurantsPanel.Children.Add(restaurantCard);
        }


        // =========================================================
        // DTO used by the WPF window
        // =========================================================
        // This matches the JSON returned by the API's
        // FoodDiningDTO.
        public class FoodDiningDTO
        {
            public int Id { get; set; }

            public string Name { get; set; } = string.Empty;

            public string Description { get; set; } = string.Empty;

            public string Category { get; set; } = string.Empty;

            public int FloorId { get; set; }

            public string FloorName { get; set; } = string.Empty;

            public int FloorLevel { get; set; }

            public string Cuisine { get; set; } = string.Empty;

            public string OpeningTime { get; set; } = string.Empty;

            public string ClosingTime { get; set; } = string.Empty;

            public string Hotline { get; set; } = string.Empty;

            public string UnitNumber { get; set; } = string.Empty;

            public string LogoPath { get; set; } = string.Empty;

            public int? MapNodeId { get; set; }
        }
    }
}