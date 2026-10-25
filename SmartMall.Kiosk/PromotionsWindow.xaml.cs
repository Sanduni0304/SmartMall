
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Input;

namespace SmartMall.Kiosk
{
    public partial class PromotionsWindow : Window
    {
        private const string ApiBaseUrl = "https://localhost:7006/";

        private static readonly HttpClient _httpClient = new HttpClient
        {
            BaseAddress = new Uri(ApiBaseUrl)
        };

        private bool _isLoadingCategories;

        public PromotionsWindow()
        {
            InitializeComponent();
            Loaded += PromotionsWindow_Loaded;
        }

        private async void PromotionsWindow_Loaded(
            object sender, RoutedEventArgs e)
        {
            await LoadCategoriesAsync();
            await LoadPromotionsAsync("All");
        }

        // Load distinct category types from the existing Categories API.
        private async Task LoadCategoriesAsync()
        {
            try
            {
                _isLoadingCategories = true;
                CategoryButtonsPanel.Children.Clear();

                var categories = await _httpClient
                    .GetFromJsonAsync<List<CategoryItem>>("api/Categories");

                var categoryTypes = categories?
                    .Select(c => c.CategoryType)
                    .Where(type => !string.IsNullOrWhiteSpace(type))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .OrderBy(type => type)
                    .ToList() ?? new List<string>();

                // "All" is a UI option, not a database category.
                AddCategoryButton("All");

                foreach (var type in categoryTypes)
                {
                    AddCategoryButton(type);
                }
            }
            catch (Exception ex)
            {
                StatusText.Text =
                    $"Could not load categories: {ex.Message}";
            }
            finally
            {
                _isLoadingCategories = false;
            }
        }

        // Create a button for each category returned by the backend.
        private void AddCategoryButton(string categoryType)
        {
            var button = new Button
            {
                Content = categoryType,
                Tag = categoryType,
                MinWidth = 150,
                Height = 52,
                Margin = new Thickness(8, 0, 8, 0),
                Padding = new Thickness(22, 5, 22, 5),
                FontSize = 21,
                Background = Brushes.White,
                Foreground = new SolidColorBrush(
                    Color.FromRgb(16, 45, 112)),
                BorderBrush = new SolidColorBrush(
                    Color.FromRgb(220, 238, 255)),
                BorderThickness = new Thickness(1),
                Cursor = System.Windows.Input.Cursors.Hand
            };

            button.Click += CategoryButton_Click;
            CategoryButtonsPanel.Children.Add(button);
        }

        private async void CategoryButton_Click(
            object sender, RoutedEventArgs e)
        {
            if (sender is Button button &&
                button.Tag is string categoryType)
            {
                await LoadPromotionsAsync(categoryType);
            }
        }

        // Request the selected category from the backend.
        private async Task LoadPromotionsAsync(string categoryType)
        {
            try
            {
                StatusText.Text = "Loading promotions...";
                PromotionsList.ItemsSource = null;

                string url = "api/Promotions";

                if (!categoryType.Equals(
                    "All", StringComparison.OrdinalIgnoreCase))
                {
                    url += "?categoryType=" +
                        Uri.EscapeDataString(categoryType);
                }

                var promotions = await _httpClient
                    .GetFromJsonAsync<List<PromotionItem>>(url);

                var results = promotions ?? new List<PromotionItem>();

                PromotionsList.ItemsSource = results;

                StatusText.Text = results.Count == 0
                    ? "No promotions available in this category."
                    : $"{results.Count} promotion(s) available.";
            }
            catch (Exception ex)
            {
                StatusText.Text =
                    $"Could not load promotions: {ex.Message}";
            }
        }


        // Opens the promotion detail window when a card is clicked.

        private void PromotionCard_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (sender is not Border card || card.DataContext is not PromotionItem promotion)
            {
                return;
            }

            // Pass the 'promotion' variable into the window
            var detailWindow = new PromotionDetailWindow(promotion)
            {
                Owner = this
            };

            detailWindow.ShowDialog();
            e.Handled = true;
        }

        private void BackButton_Click(
            object sender, RoutedEventArgs e)
        {
            Close();
        }

        // Matches the fields returned by GET /api/Categories.
        public class CategoryItem
        {
            public int Id { get; set; }
            public string Name { get; set; } = string.Empty;
            public string CategoryType { get; set; } = string.Empty;
        }

        // Matches the promotion fields used by the kiosk.
        public class PromotionItem
        {
            public int Id { get; set; }
            public string Title { get; set; } = string.Empty;
            public string Description { get; set; } = string.Empty;
            public string? ImageUrl { get; set; }
            public DateTime? ValidFrom { get; set; }
            public DateTime? ValidUntil { get; set; }
            public bool IsActive { get; set; }
            public CategoryItem? Category { get; set; }

            // Add these for Navigation
            public string StoreName { get; set; } = string.Empty; 
            public int? MapNodeId { get; set; } 
        }
    }
}
