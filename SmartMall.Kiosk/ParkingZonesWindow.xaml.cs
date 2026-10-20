
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows;
using SmartMall.Kiosk.DTOs;

namespace SmartMall.Kiosk
{
    public partial class ParkingZonesWindow : Window
    {
        private static readonly HttpClient _httpClient = new HttpClient
        {
            BaseAddress = new Uri("http://localhost:5120/"),
            Timeout = TimeSpan.FromSeconds(60)
        };

        private bool _isLoading;

        public ParkingZonesWindow()
        {
            InitializeComponent();

            Loaded += async (sender, e) =>
            {
                await LoadParkingZonesAsync();
            };
        }

        private async Task LoadParkingZonesAsync()
        {
            if (_isLoading)
                return;

            _isLoading = true;

            try
            {
                StatusText.Text = "Loading parking information...";

                var zonesTask = _httpClient
                    .GetFromJsonAsync<List<ParkingZoneDto>>(
                        "api/Parking/zones");

                var slotsTask = _httpClient
                    .GetFromJsonAsync<List<ParkingSlotDto>>(
                        "api/Parking/slots");

                await Task.WhenAll(zonesTask, slotsTask);

                var zones = await zonesTask
                    ?? new List<ParkingZoneDto>();

                var slots = await slotsTask
                    ?? new List<ParkingSlotDto>();

                var zoneItems = zones
                    .OrderBy(zone => zone.Name, StringComparer.OrdinalIgnoreCase)
                    .Select(zone =>
                    {
                        var zoneSlots = slots
                            .Where(slot => slot.ParkingZoneId == zone.Id)
                            .ToList();

                        int total = zoneSlots.Count;
                        int available = zoneSlots.Count(
                            slot => !slot.IsOccupied);

                        int occupied = total - available;

                        return new ParkingZoneViewModel
                        {
                            Name = zone.Name,
                            Total = total,
                            Available = available,
                            Occupied = occupied
                        };
                    })
                    .ToList();

                ZonesItemsControl.ItemsSource = zoneItems;

                TotalZonesText.Text = zones.Count.ToString();
                TotalSlotsText.Text = slots.Count.ToString();

                AvailableSlotsText.Text = slots
                    .Count(slot => !slot.IsOccupied)
                    .ToString();

                StatusText.Text = zones.Count == 0
                    ? "No parking zones found."
                    : $"Showing {zones.Count} parking zone(s)";
            }
            catch (TaskCanceledException)
            {
                StatusText.Text = "Parking data request timed out.";

                MessageBox.Show(
                    "The request to SmartMall.API timed out.\n\n" +
                    "Check these URLs in your browser:\n" +
                    "http://localhost:5120/api/Parking/zones\n" +
                    "http://localhost:5120/api/Parking/slots\n\n" +
                    "If they work, check the API console for database timeouts.",
                    "Parking Zones Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
            catch (HttpRequestException ex)
            {
                StatusText.Text = "Unable to connect to API.";

                MessageBox.Show(
                    $"Could not connect to SmartMall.API.\n\n{ex.Message}",
                    "Parking Zones Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                StatusText.Text = "Unable to load parking information.";

                MessageBox.Show(
                    $"Could not load parking zones.\n\n{ex.Message}",
                    "Parking Zones Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            finally
            {
                _isLoading = false;
            }
        }

        private async void RefreshButton_Click(
            object sender, RoutedEventArgs e)
        {
            await LoadParkingZonesAsync();
        }

        private void CloseButton_Click(
            object sender, RoutedEventArgs e)
        {
            Close();
        }
    }

    public class ParkingZoneViewModel
    {
        public string Name { get; set; } = string.Empty;

        public int Total { get; set; }

        public int Available { get; set; }

        public int Occupied { get; set; }
    }
}
