using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Net.Http.Json;
using System.Linq;

namespace SmartMall.Kiosk
{
    public partial class FindShopWindow : Window
    {
        private List<KioskShopDTO> _allShops = new();
        private readonly HttpClient _httpClient = new HttpClient { BaseAddress = new Uri("http://localhost:5120/") };

        public FindShopWindow()
        {
            InitializeComponent();
            this.Loaded += FindShopWindow_Loaded;
            SearchBox.GotFocus += SearchBox_GotFocus;
        }

        private async void FindShopWindow_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                // 1. Fetch all categories
                var allCategories = await _httpClient.GetFromJsonAsync<List<KioskCategoryDTO>>("api/Categories") ?? new List<KioskCategoryDTO>();

                // 2. Filter out anything that isn't a shop
                var shopCategories = allCategories.Where(c => c.CategoryType == "Shop").ToList();

                // 3. Add the "All" button
                shopCategories.Insert(0, new KioskCategoryDTO { Id = 0, Name = "All" });

                // 4. Bind the clean list to UI
                CategoryList.ItemsSource = shopCategories;
                CategoryList.SelectedIndex = 0;

                _allShops = await _httpClient.GetFromJsonAsync<List<KioskShopDTO>>("api/Shops") ?? new List<KioskShopDTO>();
                ShopsList.ItemsSource = _allShops;

                // Note: Removed manual event subscriptions here if they are already set in XAML.
                // If they are NOT set in XAML, you can uncomment the two lines below:
                // SearchBox.TextChanged += SearchBox_TextChanged;
                // CategoryList.SelectionChanged += CategoryList_SelectionChanged;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not connect to API: {ex.Message}", "Connection Error");
            }
        }

        // TRIGGER THE FACTORY PATTERN: Opens details when a shop is clicked
        private void ShopsList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ShopsList.SelectedItem is KioskShopDTO selectedShop)
            {
                // Instantiate the details window dynamically
                Window detailsWindow = WindowFactory.CreateShopDetailsWindow(selectedShop);
                detailsWindow.Show();

                // Clear the selection so the user can click it again later
                ShopsList.SelectedItem = null;
            }
        }

        private void ApplyFilters()
        {
            if (_allShops == null || !IsLoaded) return;

            var searchText = SearchBox.Text?.ToLower() ?? "";
            if (searchText == "search for a shop or brand...") searchText = "";

            var selectedCategory = CategoryList.SelectedItem as KioskCategoryDTO;

            var filteredList = _allShops.Where(s =>
                (s.Name != null && s.Name.ToLower().Contains(searchText))
                &&
                (selectedCategory == null || selectedCategory.Id == 0 || s.CategoryName == selectedCategory.Name)
            ).ToList();

            ShopsList.ItemsSource = filteredList;
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void CategoryList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void SearchBox_GotFocus(object sender, RoutedEventArgs e)
        {
            if (SearchBox.Text == "Search for a shop or brand...")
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

    // THE FACTORY METHOD PATTERN
    public static class WindowFactory
    {
        public static Window CreateShopDetailsWindow(KioskShopDTO shopData)
        {
            return new ShopDetailsWindow(shopData);
        }

        public static Window CreateFoodDiningDetailsWindow(FoodDiningDTO foodData)
        {
            return new FoodDiningDetailsWindow(foodData);
        }

        public static Window CreateEntertainmentDetailsWindow(KioskEntertainmentDTO data)
        {
            return new EntertainmentDetailsWindow(data);
        }

        public static Window CreateMapWindow(string placeName, int destinationNodeId)
        {
            // Ensure destinationNodeId is valid before opening the map
            if (destinationNodeId <= 0)
            {
                MessageBox.Show("Location data for this shop is not available.", "Navigation Error");
                return null;
            }

          
            int kioskNodeId = 1;

            return new MapNavigationWindow(placeName, kioskNodeId, destinationNodeId);
        }
    }

    // DTO Classes with the correct MapNodeId field
    public class KioskShopDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public string LocationText { get; set; } = string.Empty;

        // UPDATED: Replaced EntranceNodeId with MapNodeId
        public int? MapNodeId { get; set; }

        // Detailed Info
        public string OpenTime { get; set; } = string.Empty;
        public string CloseTime { get; set; } = string.Empty;
        public string HotlineNumber { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public double MapX { get; set; }
        public double MapY { get; set; }
    }

    public class KioskCategoryDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string CategoryType { get; set; } = string.Empty;
    }
}