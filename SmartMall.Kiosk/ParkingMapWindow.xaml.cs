
using SmartMall.Kiosk.SupabaseModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;

namespace SmartMall.Kiosk
{
    public partial class ParkingMapWindow : Window
    {
        private readonly Supabase.Client _supabase;

        public ParkingMapWindow(Supabase.Client supabase)
        {
            InitializeComponent();

            _supabase = supabase;

            Loaded += async (sender, e) =>
            {
                await LoadParkingMapAsync();
            };
        }

        private async Task LoadParkingMapAsync()
        {
            try
            {
                StatusText.Text = "Loading parking map...";

                var zonesResponse = await _supabase
                    .From<ParkingZoneRow>()
                    .Get();

                var slotsResponse = await _supabase
                    .From<ParkingSlotRow>()
                    .Get();

                var zones = zonesResponse.Models;
                var slots = slotsResponse.Models;


                var zoneItems = zones
                    .OrderBy(zone => zone.Name)
                    .Select(zone =>
                    {
                        var zoneSlots = slots
                            .Where(slot => slot.ParkingZoneId == zone.Id)
                            .OrderBy(slot => slot.SlotNumber)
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
            catch (Exception ex)
            {
                StatusText.Text = "Failed to load parking map.";

                MessageBox.Show(
                    $"Could not load parking map.\n\n{ex.Message}",
                    "Parking Map Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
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
