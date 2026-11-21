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
        private void FindYourCar_Click(object sender, RoutedEventArgs e)
        {
            // Use the same mobile website address as the working shop QR.
            const string parkingPageUrl = "http://172.28.183.123:5173/?mode=find-car";

            try
            {
                var window = new FindCarQrWindow(parkingPageUrl)
                {
                    Owner = this
                };

                window.ShowDialog();
            }
            catch (Exception ex)
            {
                ShowError("Could not open the Find Your Car QR code", ex);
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
