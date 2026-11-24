using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using SmartMall.Kiosk.Models;

namespace SmartMall.Kiosk
{
    public partial class SearchResultsWindow : Window
    {
        private readonly List<SearchResultDto> _allResults;
        private SearchResultDto? _selected;

        public SearchResultsWindow(string query, List<SearchResultDto> results)
        {
            InitializeComponent();

            _allResults = results;
            TitleText.Text = $"Results for \"{query}\"  ({results.Count})";

            ApplyFilter(null);
        }

        // ---------- filtering (done locally, no extra API call) ----------
        private void ApplyFilter(string? category)
        {
            var filtered = string.IsNullOrEmpty(category)
                ? _allResults
                : _allResults.Where(r => r.Category == category).ToList();

            ResultsList.ItemsSource = filtered;
            NoResultsText.Visibility = filtered.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
            DetailsPanel.Visibility = Visibility.Collapsed;
            _selected = null;
        }

        private void Filter_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button clicked) return;

            // Highlight the chosen chip, reset the others
            if (clicked.Parent is Panel panel)
            {
                foreach (var child in panel.Children.OfType<Button>())
                {
                    child.Background = new SolidColorBrush(Color.FromRgb(0xE2, 0xE8, 0xF0));
                    child.Foreground = Brushes.Black;
                }
            }
            clicked.Background = new SolidColorBrush(Color.FromRgb(0x00, 0x56, 0xB3));
            clicked.Foreground = Brushes.White;

            ApplyFilter(clicked.Tag?.ToString());
        }

        // ---------- selecting a result ----------
        private void ResultsList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ResultsList.SelectedItem is not SearchResultDto item) return;

            _selected = item;

            DetailName.Text = item.Name;
            DetailCategory.Text = item.Category;

            var location = new List<string>();
            if (!string.IsNullOrWhiteSpace(item.FloorName)) location.Add(item.FloorName!);
            if (!string.IsNullOrWhiteSpace(item.UnitNumber)) location.Add("Unit " + item.UnitNumber);
            DetailLocation.Text = location.Count > 0 ? "📍 " + string.Join(" • ", location) : "";

            DetailInfo.Text = item.Detail ?? "";

            // Parking info cards can't be navigated to
            NavigateButton.Visibility = item.IsNavigable ? Visibility.Visible : Visibility.Collapsed;

            DetailsPanel.Visibility = Visibility.Visible;
        }

        // ---------- Navigate: opens the same map window the category screens use ----------
        private void NavigateButton_Click(object sender, RoutedEventArgs e)
        {
            if (_selected == null) return;

            StartNavigation(_selected);
        }

        private void StartNavigation(SearchResultDto item)
        {
            if (item.MapNodeId.HasValue && item.MapNodeId.Value > 0)
            {
                // Name, Kiosk start node (1), Destination node
                MapNavigationWindow mapWindow =
                    new MapNavigationWindow(item.Name, 1, item.MapNodeId.Value);

                mapWindow.ShowDialog();
            }
            else
            {
                MessageBox.Show("Navigation coordinates have not been set up for this location yet.",
                                "Route Not Available",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
            }
        }

        // ---------- Open the matching category window ----------
        private void OpenCategoryButton_Click(object sender, RoutedEventArgs e)
        {
            if (_selected == null) return;

            switch (_selected.Category)
            {
                case "Shop": new FindShopWindow().Show(); break;
                case "Food": new FoodDiningWindow().Show(); break;
                case "Entertainment": new Entertainment().Show(); break;
                case "Facility": new Facilities().Show(); break;
                case "Parking": new ParkingInformationWindow().Show(); break;
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e) => Close();
    }
}