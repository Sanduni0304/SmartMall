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
    public partial class Entertainment : Window
    {
        private List<KioskEntertainmentDTO> _allEntertainment = new();
        private readonly HttpClient _httpClient = new HttpClient { BaseAddress = new Uri("https://localhost:7006/") };

        public Entertainment()
        {
            InitializeComponent();
            this.Loaded += Entertainment_Loaded;
            SearchBox.GotFocus += SearchBox_GotFocus;
        }

        private async void Entertainment_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                // 1. Fetch Categories (Filtering just for Entertainment)
                var allCategories = await _httpClient.GetFromJsonAsync<List<KioskCategoryDTO>>("api/Categories") ?? new List<KioskCategoryDTO>();
                var entertainmentCategories = allCategories.Where(c => c.CategoryType == "Entertainment").ToList();
                entertainmentCategories.Insert(0, new KioskCategoryDTO { Id = 0, Name = "All" });

                CategoryList.ItemsSource = entertainmentCategories;
                CategoryList.SelectedIndex = 0;

                // 2. Fetch Entertainment data from your API
                _allEntertainment = await _httpClient.GetFromJsonAsync<List<KioskEntertainmentDTO>>("api/Entertainment") ?? new List<KioskEntertainmentDTO>();
                EntertainmentList.ItemsSource = _allEntertainment;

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
            if (_allEntertainment == null || !IsLoaded) return;

            var searchText = SearchBox.Text?.ToLower() ?? "";
            if (searchText == "search for entertainment...") searchText = "";

            var selectedCategory = CategoryList.SelectedItem as KioskCategoryDTO;

            var filteredList = _allEntertainment.Where(x =>
                (x.Name != null && x.Name.ToLower().Contains(searchText))
                &&
                (selectedCategory == null || selectedCategory.Id == 0 || x.CategoryName == selectedCategory.Name)
            ).ToList();

            EntertainmentList.ItemsSource = filteredList;
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e) => ApplyFilters();
        private void CategoryList_SelectionChanged(object sender, SelectionChangedEventArgs e) => ApplyFilters();

        // FACTORY PATTERN ROUTING (Now uncommented and active!)
        private void EntertainmentList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (EntertainmentList.SelectedItem is KioskEntertainmentDTO selectedItem)
            {
                // Instantiates the details window dynamically via your Factory
                Window detailsWindow = WindowFactory.CreateEntertainmentDetailsWindow(selectedItem);
                detailsWindow.Show();

                // Clears the selection so you can click the same item again later
                EntertainmentList.SelectedItem = null;
            }
        }

        private void SearchBox_GotFocus(object sender, RoutedEventArgs e)
        {
            if (SearchBox.Text == "Search for entertainment...")
            {
                SearchBox.Text = "";
                SearchBox.Foreground = new SolidColorBrush(Colors.Black);
            }
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }

    // -------------------------------------------------------------
    // DTO placed OUTSIDE the window class, but INSIDE the namespace
    // Matches your Supabase columns exactly (Hours, Hotline)
    // -------------------------------------------------------------
    public class KioskEntertainmentDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public string UnitNumber { get; set; } = string.Empty;

        public string OpenTime { get; set; } = string.Empty;
        public string CloseTime { get; set; } = string.Empty;
        public string Hotline { get; set; } = string.Empty;

        public string CategoryName { get; set; } = string.Empty;
        public string LocationText { get; set; } = string.Empty;
    }
}