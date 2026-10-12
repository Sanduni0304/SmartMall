using System;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using Supabase;

namespace SmartMall.Kiosk
{
    public partial class ParkingInfoWindow : Window
    {
        private Supabase.Client _supabase = null!;

        public ParkingInfoWindow()
        {
            InitializeComponent();
            InitSupabase();
        }

        private async void InitSupabase()
        {
            try
            {
                var url = "https://drxctzirsoyhswkqmhhu.supabase.co";
                var key = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJzdXBhYmFzZSIsInJlZiI6ImRyeGN0emlyc295aHN3a3FtaGh1Iiwicm9sZSI6ImFub24iLCJpYXQiOjE3ODk4NzY4MzAsImV4cCI6MjEwNTQ1MjgzMH0.6XXjFzUeCW0ugtLCiDvmFozlif4PC3H4SGLUCtJnNQM";

                var options = new SupabaseOptions { AutoConnectRealtime = true };
                _supabase = new Supabase.Client(url, key, options);
                await _supabase.InitializeAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Supabase Connection Error: {ex.Message}");
            }
        }

        // 1. Parking Zones Click Event
        private async void ParkingZonesCard_Click(object sender, MouseButtonEventArgs e)
        {
            try
            {
                var zonesResponse = await _supabase.From<ParkingZone>().Get();
                var slotsResponse = await _supabase.From<ParkingSlot>().Get();

                var zones = zonesResponse.Models;
                var slots = slotsResponse.Models;

                if (zones == null || zones.Count == 0)
                {
                    MessageBox.Show("No parking zones found.", "Information");
                    return;
                }

                string message = "=== PARKING ZONES AVAILABILITY ===\n\n";

                foreach (var zone in zones)
                {
                    int totalSlots = slots.Count(s => s.ParkingZoneId == zone.Id);
                    int availableSlots = slots.Count(s => s.ParkingZoneId == zone.Id && !s.IsOccupied);

                    message += $"Zone: {zone.Name}\n";
                    message += $"Available Spaces: {availableSlots} / {totalSlots}\n";
                    message += "-----------------------------------\n";
                }

                MessageBox.Show(message, "Parking Zones Status");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading data: {ex.Message}");
            }
        }

        // 2. Parking Rates Click Event
        private void ParkingRatesCard_Click(object sender, MouseButtonEventArgs e)
        {
            MessageBox.Show("Parking Rates:\n• First 2 Hours: Free\n• Additional Hours: Rs. 100 / hour", "Parking Rates");
        }

        // 3. Find Your Car Click Event
        private async void FindCarCard_Click(object sender, MouseButtonEventArgs e)
        {
            try
            {
                int vehicleId = 1; 

                var sessionsResponse = await _supabase.From<ParkingSession>().Get();
                var slotsResponse = await _supabase.From<ParkingSlot>().Get();
                var zonesResponse = await _supabase.From<ParkingZone>().Get();

                var sessions = sessionsResponse.Models;
                var slots = slotsResponse.Models;
                var zones = zonesResponse.Models;

                var session = sessions.FirstOrDefault(s => s.VehicleId == vehicleId);

                if (session != null)
                {
                    var slot = slots.FirstOrDefault(s => s.Id == session.ParkingSlotId);
                    var zone = zones.FirstOrDefault(z => z.Id == slot?.ParkingZoneId);

                    MessageBox.Show(
                        $"🚗 Vehicle Found!\n\n" +
                        $"Vehicle ID: {vehicleId}\n" +
                        $"Zone: {zone?.Name ?? "N/A"}\n" +
                        $"Slot Number: {slot?.SlotNumber ?? "N/A"}\n" +
                        $"Entry Time: {session.EntryTime}", 
                        "Car Location Status");
                }
                else
                {
                    MessageBox.Show($"No active parking session found for Vehicle ID: {vehicleId}", "Not Found");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error searching vehicle: {ex.Message}");
            }
        }

        // 4. Parking Map Click Event (Missing Event Fixed)
        private void ParkingMapCard_Click(object sender, MouseButtonEventArgs e)
        {
            MessageBox.Show("Parking Map view coming soon!", "Parking Map");
        }

        // Back Button
        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}