
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Net.Http.Json;


namespace SmartMall.Kiosk
{
    public partial class FoodDiningWindow : Window
    {
        private List<FoodDiningDTO> _allFoodOptions = new();
        private readonly HttpClient _httpClient = new HttpClient { BaseAddress = new Uri("https://localhost:7006/") };

        public FoodDiningWindow()
        {
            InitializeComponent();
            this.Loaded += FoodDiningWindow_Loaded;
            SearchBox.GotFocus += SearchBox_GotFocus;
        }

        private async void FoodDiningWindow_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                // 1. Fetch all categories
                var allCategories = await _httpClient.GetFromJsonAsync<List<KioskCategoryDTO>>("api/Categories") ?? new List<KioskCategoryDTO>();

                // 2. Filter out anything that isn't food
                var foodCategories = allCategories.Where(c => c.CategoryType == "Food").ToList();

                // 3. Add the "All" button
                foodCategories.Insert(0, new KioskCategoryDTO { Id = 0, Name = "All" });

                // 4. Bind the clean list to  UI
                CategoryList.ItemsSource = foodCategories;
                CategoryList.SelectedIndex = 0;

                // 2. Fetch Food & Dining data
                _allFoodOptions = await _httpClient.GetFromJsonAsync<List<FoodDiningDTO>>("api/FoodDining") ?? new List<FoodDiningDTO>();
                FoodList.ItemsSource = _allFoodOptions;

                // 3. Attach filter events after data is loaded
                SearchBox.TextChanged += SearchBox_TextChanged;
                CategoryList.SelectionChanged += CategoryList_SelectionChanged;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not connect to API: {ex.Message}", "Connection Error");
            }
        }

        private void ApplyFilters()
        {
            if (_allFoodOptions == null || !IsLoaded) return;

            var searchText = SearchBox.Text?.ToLower() ?? "";
            if (searchText == "search for a restaurant...") searchText = "";

            var selectedCategory = CategoryList.SelectedItem as KioskCategoryDTO;

            var filteredList = _allFoodOptions.Where(f =>
                (f.Name != null && f.Name.ToLower().Contains(searchText))
                &&
                (selectedCategory == null || selectedCategory.Id == 0 || f.CategoryName == selectedCategory.Name)
            ).ToList();

            FoodList.ItemsSource = filteredList;
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void CategoryList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void FoodList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (FoodList.SelectedItem is FoodDiningDTO selectedFood)
            {
                // This calls the WindowFactory from your Shop file!
                Window detailsWindow = WindowFactory.CreateFoodDiningDetailsWindow(selectedFood);
                detailsWindow.Show();
                FoodList.SelectedItem = null;
            }
        }

        private void SearchBox_GotFocus(object sender, RoutedEventArgs e)
        {
            if (SearchBox.Text == "Search for a restaurant...")
            {
                SearchBox.Text = "";
                SearchBox.Foreground = new SolidColorBrush(Colors.Black);
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }

    // -------------------------------------------------------------
    // Placed right here at the bottom, just like your Shops module!
    // -------------------------------------------------------------
    public class FoodDiningDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public string UnitNumber { get; set; } = string.Empty;
        public string OpenTime { get; set; } = string.Empty;
        public string CloseTime { get; set; } = string.Empty;
        public string HotlineNumber { get; set; } = string.Empty;

        public string CategoryName { get; set; } = string.Empty;
        public string LocationText { get; set; } = string.Empty;
    }
}