
using Microsoft.VisualBasic;
using SmartMall.Kiosk.SupabaseModels;
using Supabase;

using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using static Supabase.Postgrest.Constants;

namespace SmartMall.Kiosk
{
    public partial class ParkingInformationWindow : Window
    {
        private readonly Supabase.Client _supabase;
        private bool _initialized;

        public ParkingInformationWindow()
        {
            InitializeComponent();

            var url = "https://drxctzirsoyhswkqmhhu.supabase.co";
            var key = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJzdXBhYmFzZSIsInJlZiI6ImRyeGN0emlyc295aHN3a3FtaGh1Iiwicm9sZSI6ImFub24iLCJpYXQiOjE3ODk4NzY4MzAsImV4cCI6MjEwNTQ1MjgzMH0.6XXjFzUeCW0ugtLCiDvmFozlif4PC3H4SGLUCtJnNQM";

            _supabase = new Supabase.Client(
                url,
                key,
                new SupabaseOptions
                {
                    AutoConnectRealtime = false
                });
        }

        private async Task EnsureConnectedAsync()
        {
            if (_initialized)
                return;

            await _supabase.InitializeAsync();
            _initialized = true;
        }

        
// 1. PARKING ZONES
private async void ParkingZones_Click(
    object sender, RoutedEventArgs e)
        {
            try
            {
                await EnsureConnectedAsync();

                var window = new ParkingZonesWindow(_supabase)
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
        private async void ParkingRates_Click(
            object sender, RoutedEventArgs e)
        {
            try
            {
                await EnsureConnectedAsync();

                var window = new ParkingRatesWindow(_supabase)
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

        // 3. FIND YOUR CAR
        private async void FindYourCar_Click(
            object sender, RoutedEventArgs e)
        {
            var inputWindow = new FindYourCarWindow
            {
                Owner = this
            };

            if (inputWindow.ShowDialog() != true)
                return;

            string licensePlate = inputWindow.LicensePlate;

            try
            {

                var vehiclesResponse = await _supabase
                    .From<VehicleRow>()
                    .Get();

                var vehicle = vehiclesResponse.Models
                    .FirstOrDefault(v =>
                        string.Equals(
                            v.LicensePlate?.Trim(),
                            licensePlate.Trim(),
                            StringComparison.OrdinalIgnoreCase));

                if (vehicle == null)
                {
                    MessageBox.Show(
                        "Vehicle number plate not found.",
                        "Vehicle Not Found");
                    return;
                }

                int vehicleId = vehicle.Id;

                var sessionsResponse = await _supabase
                    .From<ParkingSessionRow>()
                    .Filter("VehicleId", Operator.Equals, vehicleId)
                    .Get();


                var session = sessionsResponse.Models
                    .OrderByDescending(s => s.EntryTime)
                    .FirstOrDefault();

                if (session == null)
                {
                    MessageBox.Show(
                        "No parking session found for this Vehicle ID.",
                        "Vehicle Not Found");
                    return;
                }

                var slotsResponse =
                    await _supabase.From<ParkingSlotRow>().Get();

                var slot = slotsResponse.Models
                    .FirstOrDefault(s => s.Id == session.ParkingSlotId);

                if (slot == null)
                {
                    MessageBox.Show(
                        $"Session found, but slot ID {session.ParkingSlotId} " +
                        "does not exist in parkingSlot.",
                        "Slot Not Found");
                    return;
                }

                var zonesResponse =
                    await _supabase.From<ParkingZoneRow>().Get();

                var zone = zonesResponse.Models
                    .FirstOrDefault(z => z.Id == slot.ParkingZoneId);

                MessageBox.Show(
                    $"Vehicle ID: {session.VehicleId}\n" +
                    $"Zone: {zone?.Name ?? "Unknown"}\n" +
                    $"Slot: {slot.SlotNumber}\n" +
                    $"Entry Time: {session.EntryTime:g}",
                    "Your Car Location");
            }
            catch (Exception ex)
            {
                ShowError("Could not find your car", ex);
            }
        }

        // 4. PARKING MAP
        private async void ParkingMap_Click(
            object sender, RoutedEventArgs e)
        {
            try
            {
                await EnsureConnectedAsync();

                var window = new ParkingMapWindow(_supabase)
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
    }
}
