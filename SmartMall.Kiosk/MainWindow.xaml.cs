using System.Net.Http;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using SmartMall.Kiosk.Services;

namespace SmartMall.Kiosk
{
    public partial class MainWindow : Window
    {
        private readonly SearchApi _searchApi = new SearchApi();

        public MainWindow()
        {
            InitializeComponent();
        }

        // ============================================================
        // GLOBAL SEARCH
        // ============================================================

        // Hide the placeholder as soon as the user types something
        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            SearchPlaceholder.Visibility = string.IsNullOrEmpty(SearchBox.Text)
                ? Visibility.Visible
                : Visibility.Collapsed;
        }

        // Enter key runs the search
        private async void SearchBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                e.Handled = true;
                await RunSearchAsync();
            }
        }

        // Blue search button runs the search
        private async void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            await RunSearchAsync();
        }

        private async Task RunSearchAsync()
        {
            string query = SearchBox.Text.Trim();

            if (query.Length < 2)
            {
                MessageBox.Show("Please type at least 2 letters to search.",
                                "Search", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            SearchButton.IsEnabled = false;   // stop double taps while loading

            try
            {
                var results = await _searchApi.SearchAsync(query);

                var resultsWindow = new SearchResultsWindow(query, results);
                resultsWindow.Show();
            }
            catch (HttpRequestException)
            {
                MessageBox.Show("Cannot reach the SmartMall server. Please try again.",
                                "Connection problem", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch (TaskCanceledException)
            {
                MessageBox.Show("The search took too long. Please try again.",
                                "Timeout", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            finally
            {
                SearchButton.IsEnabled = true;
            }
        }

        // ============================================================
        // EXISTING NAVIGATION BUTTONS (unchanged)
        // ============================================================

        // Opens the Shop Search window
        private void FindShopButton_Click(object sender, RoutedEventArgs e)
        {
            FindShopWindow shopWindow = new FindShopWindow();
            shopWindow.Show();
        }

        private void EntertainmentButton_Click(object sender, RoutedEventArgs e)
        {
            Entertainment entertainmentWindow = new Entertainment();
            entertainmentWindow.Show();
        }

        private void FoodDiningButton_Click(object sender, RoutedEventArgs e)
        {
            FoodDiningWindow foodWindow = new FoodDiningWindow();
            foodWindow.Show();
        }

        private void ParkingButton_Click(object sender, RoutedEventArgs e)
        {
            ParkingInformationWindow parkingWindow = new ParkingInformationWindow();
            parkingWindow.Show();
        }

        // Connect Promotions to the home screen
        private void PromotionsButton_Click(object sender, RoutedEventArgs e)
        {
            PromotionsWindow promotionsWindow = new PromotionsWindow();
            promotionsWindow.Show();
        }

        private void FindFacilitiesButton_Click(object sender, RoutedEventArgs e)
        {
            Facilities facilitiesWindow = new Facilities();
            facilitiesWindow.Show();
        }

        // Opens the Mall Information page
        private void MallInformationButton_Click(object sender, RoutedEventArgs e)
        {
            MallInformationWindow mallWindow = new MallInformationWindow();
            mallWindow.Show();
        }

        // Opens the Mall Map page
        private void MallMapButton_Click(object sender, RoutedEventArgs e)
        {
            MallMapWindow mallMapWindow = new MallMapWindow();
            mallMapWindow.Show();
        }
    }
}