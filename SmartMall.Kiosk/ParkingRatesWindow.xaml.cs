
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using SmartMall.Kiosk.SupabaseModels;

namespace SmartMall.Kiosk
{
    public partial class ParkingRatesWindow : Window
    {
        private readonly Supabase.Client _supabase;

        private readonly ObservableCollection<ParkingRateCard>
            _rates = new();

        public ParkingRatesWindow(Supabase.Client supabase)
        {
            InitializeComponent();

            _supabase = supabase;
            RatesItems.ItemsSource = _rates;

            Loaded += async (_, _) => await LoadRatesAsync();
        }

        private async Task LoadRatesAsync()
        {
            StatusText.Text = "Loading parking rates...";
            StatusText.Visibility = Visibility.Visible;
            RatesItems.Visibility = Visibility.Collapsed;

            try
            {
                var response =
                    await _supabase.From<ParkingRateRow>().Get();

                _rates.Clear();

                foreach (var rate in response.Models)
                {
                    string type = rate.VehicleType?.Trim() ?? "";

                    string icon = type.ToLowerInvariant() switch
                    {
                        "car" => "🚗",
                        "bike" => "🏍️",
                        "van" => "🚐",
                        _ => "🚘"
                    };

                    _rates.Add(new ParkingRateCard
                    {
                        VehicleType = type,
                        RatePerHour = rate.RatePerHour,
                        VehicleIcon = icon
                    });
                }

                if (_rates.Count == 0)
                {
                    StatusText.Text =
                        "No parking rates found. Please try again.";
                    return;
                }

                StatusText.Visibility = Visibility.Collapsed;
                RatesItems.Visibility = Visibility.Visible;
            }
            catch (Exception ex)
            {
                StatusText.Text =
                    "Could not load parking rates.\n\n" + ex.Message;

                StatusText.Visibility = Visibility.Visible;
            }
        }

        private async void Refresh_Click(
            object sender, RoutedEventArgs e)
        {
            await LoadRatesAsync();
        }

        private void Close_Click(
            object sender, RoutedEventArgs e)
        {
            Close();
        }

        public class ParkingRateCard
        {
            public string VehicleType { get; set; } = "";
            public decimal RatePerHour { get; set; }
            public string VehicleIcon { get; set; } = "🚘";
        }
    }
}
