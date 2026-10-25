
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using SmartMall.Kiosk.DTOs;

namespace SmartMall.Kiosk
{
    public partial class ParkingMapWindow : Window
    {
        private static readonly HttpClient _httpClient = new HttpClient
        {
            BaseAddress = new Uri("http://localhost:5120/"),
            Timeout = TimeSpan.FromSeconds(60)
        };

        private bool _isLoading;

        public ParkingMapWindow()
        {
            InitializeComponent();

            Loaded += async (sender, e) =>
            {
                await LoadParkingMapAsync();
            };
        }

        private async Task LoadParkingMapAsync()
        {
            if (_isLoading)
                return;

            _isLoading = true;

            try
            {
                StatusText.Text = "Loading parking map...";
                
                if (!IsLoaded)
                    return;

                // Request both endpoints at the same time.
                var zonesTask = _httpClient
                    .GetFromJsonAsync<List<ParkingZoneDto>>(
                        "api/Parking/zones");

                var slotsTask = _httpClient
                    .GetFromJsonAsync<List<ParkingSlotDto>>(
                        "api/Parking/slots");

                await Task.WhenAll(zonesTask, slotsTask);

                var zones = await zonesTask ?? new List<ParkingZoneDto>();
                var slots = await slotsTask ?? new List<ParkingSlotDto>();

                var zoneItems = zones
                    .OrderBy(zone => zone.Name, StringComparer.OrdinalIgnoreCase)
                    .Select(zone =>
                    {
                        var zoneSlots = slots
                            .Where(slot => slot.ParkingZoneId == zone.Id)
                            .OrderBy(slot => slot.SlotNumber, StringComparer.OrdinalIgnoreCase)
                            .Select(slot => new ParkingMapSlotViewModel
                            {
                                SlotNumber = slot.SlotNumber,
                                IsOccupied = slot.IsOccupied
                            })
                            .ToList();

                        return new ParkingMapZoneViewModel
                        {
                            Name = zone.Name,
                            Slots = zoneSlots,
                            EmptyMessage = zoneSlots.Count == 0
                                ? "No parking slots in this zone."
                                : string.Empty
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
                    : "Parking map updated successfully.";
            }
            catch (TaskCanceledException)
            {
                StatusText.Text = "Parking map request timed out.";

                MessageBox.Show(
                    "The Parking Map API request took too long.\n\n" +
                    "Check that SmartMall.API is running at:\n" +
                    "http://localhost:5120/api/Parking/zones\n" +
                    "http://localhost:5120/api/Parking/slots\n\n" +
                    "If these URLs work in the browser, check the API console " +
                    "for database connection timeouts.",
                    "Parking Map Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            catch (HttpRequestException ex)
            {
                StatusText.Text = "Could not connect to the API.";

                MessageBox.Show(
                    $"Could not connect to SmartMall.API.\n\n{ex.Message}",
                    "Parking Map Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                StatusText.Text = "Failed to load parking map.";

                MessageBox.Show(
                    $"Could not load parking map.\n\n{ex.Message}",
                    "Parking Map Error",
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
            await LoadParkingMapAsync();
        }

        private void CloseButton_Click(
            object sender, RoutedEventArgs e)
        {
            Close();
        }
    }

    public class ParkingMapZoneViewModel
    {
        public string Name { get; set; } = string.Empty;

        public List<ParkingMapSlotViewModel> Slots { get; set; }
            = new List<ParkingMapSlotViewModel>();

        public string EmptyMessage { get; set; } = string.Empty;
    }

    public class ParkingMapSlotViewModel
    {
        public string SlotNumber { get; set; } = string.Empty;

        public bool IsOccupied { get; set; }

        public string StatusText =>
            IsOccupied ? "Occupied" : "Available";

        public Brush StatusBrush =>
            IsOccupied
                ? new SolidColorBrush(Color.FromRgb(254, 226, 226))
                : new SolidColorBrush(Color.FromRgb(220, 252, 231));

        public Brush BorderBrush =>
            IsOccupied
                ? new SolidColorBrush(Color.FromRgb(252, 165, 165))
                : new SolidColorBrush(Color.FromRgb(134, 239, 172));

        public Brush TextBrush =>
            IsOccupied
                ? new SolidColorBrush(Color.FromRgb(153, 27, 27))
                : new SolidColorBrush(Color.FromRgb(22, 101, 52));
    }
}
