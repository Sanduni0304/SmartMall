using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Net.Http;
using System.Net.Http.Json;
using System.Windows;

namespace SmartMall.Kiosk
{
    public partial class MainWindow : Window
    {
        private List<KioskShopDTO> _allShops = new();
        private readonly HttpClient _httpClient = new HttpClient { BaseAddress = new Uri("https://localhost:7006/") };

        public MainWindow()
        {
            InitializeComponent();
        }

        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                // Fetch Shops
                _allShops = await _httpClient.GetFromJsonAsync<List<KioskShopDTO>>("api/Shops") ?? new List<KioskShopDTO>();
                ShopsList.ItemsSource = _allShops;

                // Fetch Categories
                var categories = await _httpClient.GetFromJsonAsync<List<KioskCategoryDTO>>("api/Categories") ?? new List<KioskCategoryDTO>();

                // Add a default "All" option at the top of the dropdown
                categories.Insert(0, new KioskCategoryDTO { Id = 0, Name = "All Categories" });
                CategoryFilter.ItemsSource = categories;
                CategoryFilter.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not connect to API: {ex.Message}");
            }
        }

        // The unified filter method for BOTH search and categories
        private void ApplyFilters()
        {
            // Prevent crashes if the UI hasn't fully loaded yet
            if (_allShops == null || CategoryFilter == null || !CategoryFilter.IsLoaded) return;

            var searchText = SearchBox.Text?.ToLower() ?? "";
            var selectedCategory = CategoryFilter.SelectedItem as KioskCategoryDTO;

            var filteredList = _allShops.Where(s =>
                // 1. Check if the name or description matches the text box
                ((s.Name != null && s.Name.ToLower().Contains(searchText)) ||
                 (s.Description != null && s.Description.ToLower().Contains(searchText)))
                &&
                // 2. Check if the category matches (Id 0 means skip this check to show "All")
                (selectedCategory == null || selectedCategory.Id == 0 || s.CategoryId == selectedCategory.Id)
            ).ToList();

            ShopsList.ItemsSource = filteredList;
        }

        // Trigger filters when typing
        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        // Trigger filters when changing the dropdown
        private void CategoryFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void ShopsList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ShopsList.SelectedItem is KioskShopDTO selectedShop)
            {
                MessageBox.Show($"Navigating to {selectedShop.Name}...\n\nAbout: {selectedShop.Description}", "Shop Selected");
                ShopsList.SelectedItem = null;
            }
        }
    }

    public class KioskShopDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int CategoryId { get; set; } // Added this so filtering works!
    }

    public class KioskCategoryDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}