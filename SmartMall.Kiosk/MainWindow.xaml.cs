
using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using SmartMall.Kiosk.Services;
using SmartMall.Kiosk.Models;

namespace SmartMall.Kiosk
{
    public partial class MainWindow : Window
    {
        private readonly SearchApi _searchApi = new SearchApi();

        private readonly DispatcherTimer _searchTimer;
        private bool _isSelectingSuggestion = false;

        public MainWindow()
        {
            InitializeComponent();

            _searchTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(350)
            };

            _searchTimer.Tick += SearchTimer_Tick;
        }

        // ============================================================
        // GLOBAL SEARCH + AUTOCOMPLETE
        // ============================================================

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            SearchPlaceholder.Visibility = string.IsNullOrEmpty(SearchBox.Text)
                ? Visibility.Visible
                : Visibility.Collapsed;

            if (_isSelectingSuggestion)
                return;

            string query = SearchBox.Text.Trim();

            _searchTimer.Stop();

            if (query.Length < 2)
            {
                SuggestionsPanel.Visibility = Visibility.Collapsed;
                SearchSuggestionsList.ItemsSource = null;
                return;
            }

            // Hide old suggestions while waiting for new results
            SuggestionsPanel.Visibility = Visibility.Collapsed;

            _searchTimer.Start();
        }

        // Get suggestions after the user stops typing
        private async void SearchTimer_Tick(object? sender, EventArgs e)
        {
            _searchTimer.Stop();

            string query = SearchBox.Text.Trim();

            if (query.Length < 2)
                return;

            try
            {
                var suggestions = await _searchApi.GetSuggestionsAsync(query);

                // Ignore outdated API responses
                if (SearchBox.Text.Trim() != query)
                    return;

                SearchSuggestionsList.ItemsSource = suggestions;

                SuggestionsPanel.Visibility = suggestions.Count > 0
                    ? Visibility.Visible
                    : Visibility.Collapsed;
            }
            catch (HttpRequestException)
            {
                SuggestionsPanel.Visibility = Visibility.Collapsed;
            }
            catch (TaskCanceledException)
            {
                SuggestionsPanel.Visibility = Visibility.Collapsed;
            }
        }

        // Customer selects a suggestion
        private async void SearchSuggestionsList_SelectionChanged(
            object sender, SelectionChangedEventArgs e)
        {
            if (SearchSuggestionsList.SelectedItem is not SearchSuggestionDto selectedSuggestion)
                return;

            _isSelectingSuggestion = true;

            _searchTimer.Stop();

            SuggestionsPanel.Visibility = Visibility.Collapsed;

            SearchBox.Text = selectedSuggestion.Text;
            SearchBox.CaretIndex = SearchBox.Text.Length;

            SearchSuggestionsList.SelectedItem = null;

            _isSelectingSuggestion = false;

            await RunSearchAsync();
        }

        // Enter key runs search
        private async void SearchBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                e.Handled = true;

                _searchTimer.Stop();
                SuggestionsPanel.Visibility = Visibility.Collapsed;

                await RunSearchAsync();
            }
        }

        // Search button runs search
        private async void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            _searchTimer.Stop();
            SuggestionsPanel.Visibility = Visibility.Collapsed;

            await RunSearchAsync();
        }

        // ============================================================
        // FULL SEARCH
        // ============================================================

        private async Task RunSearchAsync()
        {
            string query = SearchBox.Text.Trim();

            if (query.Length < 2)
            {
                MessageBox.Show(
                    "Please type at least 2 letters to search.",
                    "Search",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                return;
            }

            SearchButton.IsEnabled = false;

            try
            {
                var results = await _searchApi.SearchAsync(query);

                var resultsWindow = new SearchResultsWindow(query, results);
                resultsWindow.Show();
            }
            catch (HttpRequestException)
            {
                MessageBox.Show(
                    "Cannot reach the SmartMall server. Please try again.",
                    "Connection problem",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
            catch (TaskCanceledException)
            {
                MessageBox.Show(
                    "The search took too long. Please try again.",
                    "Timeout",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
            finally
            {
                SearchButton.IsEnabled = true;
            }
        }

        // ============================================================
        // EXISTING NAVIGATION BUTTONS
        // ============================================================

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

        private void MallInformationButton_Click(object sender, RoutedEventArgs e)
        {
            MallInformationWindow mallWindow = new MallInformationWindow();
            mallWindow.Show();
        }

        private void MallMapButton_Click(object sender, RoutedEventArgs e)
        {
            MallMapWindow mallMapWindow = new MallMapWindow();
            mallMapWindow.Show();
        }


        private void HelpButton_Click(object sender, RoutedEventArgs e)
        {
            HelpWindow helpWindow = new HelpWindow();
            helpWindow.Show();
        }

    }
}
