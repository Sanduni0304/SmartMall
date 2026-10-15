
using SmartMall.Kiosk.SupabaseModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace SmartMall.Kiosk
{
    public partial class ParkingZonesWindow : Window
    {
        private readonly Supabase.Client _supabase;

        public ParkingZonesWindow(Supabase.Client supabase)
        {
            InitializeComponent();

            _supabase = supabase;

            Loaded += async (sender, e) =>
            {
                await LoadParkingZonesAsync();
            };
        }

        private async Task LoadParkingZonesAsync()
        {
            try
            {
                StatusText.Text = "Loading parking information...";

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
            catch (Exception ex)
            {
                StatusText.Text = "Unable to load parking information.";

                MessageBox.Show(
                    $"Could not load parking zones.\n\n{ex.Message}",
                    "Parking Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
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
