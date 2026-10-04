using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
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
        private List<KioskEntertainmentDTO> _allEntertainment = new List<KioskEntertainmentDTO>();

        private readonly HttpClient _httpClient = new HttpClient
        {
            BaseAddress = new Uri("http://localhost:5000/")
        };

        public Entertainment()
        {
            InitializeComponent();
            Loaded += Entertainment_Loaded;
        }

        private async void Entertainment_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                if (CategoryList != null)
                    CategoryList.SelectionChanged -= CategoryList_SelectionChanged;

                if (SearchBox != null)
                    SearchBox.TextChanged -= SearchBox_TextChanged;

                await Task.WhenAll(
                    LoadCategoriesAsync(),
                    LoadEntertainmentAsync()
                );

                if (CategoryList != null)
                    CategoryList.SelectionChanged += CategoryList_SelectionChanged;

                if (SearchBox != null)
                    SearchBox.TextChanged += SearchBox_TextChanged;

                ApplyFilters();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error loading Entertainment page:\n\n{ex.Message}",
                    "Entertainment Error");
            }
        }

        private async Task LoadCategoriesAsync()
        {
            try
            {
                var allCategories =
                    await _httpClient.GetFromJsonAsync<List<EntertainmentCategoryDTO>>("api/Categories")
                    ?? new List<EntertainmentCategoryDTO>();

                var entertainmentCategories = allCategories
                    .Where(c => c.CategoryType != null &&
                                c.CategoryType.Equals("Entertainment", StringComparison.OrdinalIgnoreCase))
                    .ToList();

                entertainmentCategories.Insert(0, new EntertainmentCategoryDTO
                {
                    Id = 0,
                    Name = "All",
                    CategoryType = "Entertainment"
                });

                if (CategoryList != null)
                {
                    CategoryList.ItemsSource = entertainmentCategories;
                    CategoryList.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Could not load categories:\n\n{ex.Message}",
                    "Category Error");
            }
        }

        private async Task LoadEntertainmentAsync()
        {
            try
            {
                _allEntertainment =
                    await _httpClient.GetFromJsonAsync<List<KioskEntertainmentDTO>>("api/Entertainment")
                    ?? new List<KioskEntertainmentDTO>();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Could not load entertainment:\n\n{ex.Message}",
                    "Entertainment Error");
            }
        }

        private void ApplyFilters()
        {
            if (_allEntertainment == null)
                return;

            string searchText = SearchBox?.Text?.Trim() ?? "";

            if (searchText.Equals("Search for entertainment...", StringComparison.OrdinalIgnoreCase) ||
                searchText.Equals("Search...", StringComparison.OrdinalIgnoreCase))
            {
                searchText = "";
            }

            EntertainmentCategoryDTO? selectedCategory = CategoryList?.SelectedItem as EntertainmentCategoryDTO;

            var filteredList = _allEntertainment
                .Where(item =>
                {
                    // Waa la beddelay: Waxay isticmaalaysaa StartsWith halkii ay ka isticmaali lahayd Contains
                    bool searchMatch = string.IsNullOrEmpty(searchText) ||
                        (!string.IsNullOrEmpty(item.Name) &&
                         item.Name.StartsWith(searchText, StringComparison.OrdinalIgnoreCase));

                    string selCatName = selectedCategory?.Name?.Trim() ?? "";
                    string itemCatName = item.CategoryName?.Trim() ?? "";

                    bool categoryMatch = selectedCategory == null ||
                        selCatName.Equals("All", StringComparison.OrdinalIgnoreCase) ||
                        (!string.IsNullOrEmpty(itemCatName) &&
                         itemCatName.Equals(selCatName, StringComparison.OrdinalIgnoreCase));

                    return searchMatch && categoryMatch;
                })
                .ToList();

            if (EntertainmentList != null)
            {
                EntertainmentList.ItemsSource = filteredList;
            }
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void CategoryList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void EntertainmentList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (EntertainmentList.SelectedItem is KioskEntertainmentDTO selectedItem)
            {
                Window detailsWindow = WindowFactory.CreateEntertainmentDetailsWindow(selectedItem);
                detailsWindow.Show();
                EntertainmentList.SelectedItem = null;
            }
        }

        private void SearchBox_GotFocus(object sender, RoutedEventArgs e)
        {
            if (SearchBox.Text == "Search for entertainment..." || SearchBox.Text == "Search...")
            {
                SearchBox.Text = "";
                SearchBox.Foreground = new SolidColorBrush(Colors.Black);
            }
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            Owner?.Show();
            Close();
        }
    }

    // =============================================================
    // DTO CLASSES
    // =============================================================

    public class KioskEntertainmentDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string CloseTime { get; set; } = string.Empty;
        public string OpenTime { get; set; } = string.Empty;

        public string OpenHours
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(OpenTime) && !string.IsNullOrWhiteSpace(CloseTime))
                    return $"{OpenTime} - {CloseTime}";

                if (!string.IsNullOrWhiteSpace(OpenTime))
                    return OpenTime;

                return "N/A";
            }
        }

        public string Hotline { get; set; } = string.Empty;
        public int? FloorId { get; set; }
        public FloorDTO? Floor { get; set; }
        public string FloorName { get; set; } = string.Empty;

        public int? CategoryId { get; set; }
        public EntertainmentCategoryDTO? Category { get; set; }

        public string CategoryName => Category?.Name ?? string.Empty;

        public string LocationText
        {
            get
            {
                if (Floor != null && !string.IsNullOrWhiteSpace(Floor.Name))
                    return Floor.Name;

                if (!string.IsNullOrWhiteSpace(FloorName))
                    return FloorName;

                return string.Empty;
            }
        }

        private string _imageUrl = string.Empty;
        public string ImageUrl
        {
            get
            {
                if (string.IsNullOrWhiteSpace(_imageUrl))
                    return string.Empty;

                if (!_imageUrl.StartsWith("http://", StringComparison.OrdinalIgnoreCase) &&
                    !_imageUrl.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
                {
                    string baseUrl = "http://localhost:5000";
                    return $"{baseUrl.TrimEnd('/')}/{_imageUrl.TrimStart('/')}";
                }

                return _imageUrl;
            }
            set => _imageUrl = value;
        }
    }

    public class FloorDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }

    public class EntertainmentCategoryDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string CategoryType { get; set; } = string.Empty;
    }
}