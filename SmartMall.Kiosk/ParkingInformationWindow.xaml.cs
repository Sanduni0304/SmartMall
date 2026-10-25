using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace SmartMall.Kiosk
{
    public partial class ParkingInformationWindow : Window
    {
        private static readonly HttpClient _httpClient = new HttpClient
        {
            BaseAddress = new Uri("http://localhost:5120/"),
            Timeout = TimeSpan.FromMinutes(2)
        };

        public ParkingInformationWindow()
        {
            InitializeComponent();
        }

        // 1. PARKING ZONES
        private void ParkingZones_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var window = new ParkingZonesWindow
                {
                    Owner = this
                };

                window.ShowDialog();
            }
            catch (Exception ex)
            {
                ShowError("Could not open parking zones", ex);
            }
        }

        // 2. PARKING RATES
        private void ParkingRates_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var window = new ParkingRatesWindow
                {
                    Owner = this
                };

                window.ShowDialog();
            }
            catch (Exception ex)
            {
                ShowError("Could not open parking rates", ex);
            }
        }

        
// 3. FIND YOUR CAR - API
private async void FindYourCar_Click(object sender, RoutedEventArgs e)
{
    try
    {
        var inputWindow = new FindYourCarWindow
        {
            Owner = this
        };

        bool? dialogResult = inputWindow.ShowDialog();

        if (dialogResult != true)
            return;

        string licensePlate =
            inputWindow.LicensePlate.Trim().ToUpperInvariant();

        if (string.IsNullOrWhiteSpace(licensePlate))
        {
            MessageBox.Show(
                "Please enter your vehicle number plate.",
                "Find Your Car",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
            return;
        }

        Mouse.OverrideCursor = System.Windows.Input.Cursors.Wait;

        string endpoint =
            $"api/Parking/find-car/{Uri.EscapeDataString(licensePlate)}";

        using HttpResponseMessage response =
            await _httpClient.GetAsync(endpoint);

        string responseBody =
            await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            MessageBox.Show(
                $"Could not find the vehicle.\n\n" +
                $"HTTP Status: {(int)response.StatusCode}\n" +
                $"Details: {responseBody}",
                "Find Your Car",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            return;
        }

        FindCarApiResponse? result =
            System.Text.Json.JsonSerializer.Deserialize<FindCarApiResponse>(
                responseBody,
                new System.Text.Json.JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

        if (result == null)
        {
            MessageBox.Show(
                "The API returned an empty response.",
                "Find Your Car",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
            return;
        }

        MessageBox.Show(
            $"Vehicle: {result.LicensePlate}\n" +
            $"Zone: {result.ZoneName}\n" +
            $"Parking Slot: {result.SlotNumber}\n" +
            $"Entry Time: {result.EntryTime:g}",
            "Your Car Location",
            MessageBoxButton.OK,
            MessageBoxImage.Information);
    }
    catch (TaskCanceledException)
    {
        MessageBox.Show(
            "The request timed out. Check whether SmartMall.API is running.",
            "Find Your Car",
            MessageBoxButton.OK,
            MessageBoxImage.Warning);
    }
    catch (HttpRequestException ex)
    {
        MessageBox.Show(
            $"Could not connect to the API.\n\n{ex.Message}",
            "Connection Error",
            MessageBoxButton.OK,
            MessageBoxImage.Error);
    }
    catch (Exception ex)
    {
        MessageBox.Show(
            $"An error occurred while finding your car.\n\n{ex}",
            "Find Your Car",
            MessageBoxButton.OK,
            MessageBoxImage.Error);
    }
    finally
    {
        Mouse.OverrideCursor = null;
    }
}

        // 4. PARKING MAP
        private void ParkingMap_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var window = new ParkingMapWindow
                {
                    Owner = this
                };

                window.ShowDialog();
            }
            catch (Exception ex)
            {
                ShowError("Could not open parking map", ex);
            }
        }

        private void ShowError(string action, Exception ex)
        {
            MessageBox.Show(
                $"{action}.\n\n{ex.Message}",
                "Parking Error",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }

        // API response model
        private sealed class FindCarApiResponse
        {
            public int VehicleId { get; set; }

            public string LicensePlate { get; set; } = string.Empty;

            public int ParkingSessionId { get; set; }

            public string ZoneName { get; set; } = string.Empty;

            public string SlotNumber { get; set; } = string.Empty;

            public DateTime EntryTime { get; set; }

            public bool IsOccupied { get; set; }
        }
    }
}
