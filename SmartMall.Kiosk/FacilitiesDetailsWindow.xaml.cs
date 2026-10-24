using System;
using System.Windows;

namespace SmartMall.Kiosk
{
    public partial class FacilitiesDetailsWindow : Window
    {
        private readonly KioskFacilityDTO _facility;
        private readonly string _selectedFloor;

        public FacilitiesDetailsWindow(
            KioskFacilityDTO facility,
            string? selectedFloor = null)
        {
            InitializeComponent();

            _facility = facility;
            _selectedFloor = selectedFloor ?? facility.LocationText;

            // Only this window shows the selected floor.
            // The original facility data stays unchanged.
            DataContext = new
            {
                Name = facility.Name,
                CategoryName = "Facilities & Services",
                LocationText = _selectedFloor,
                Description = facility.Description,
                OpenTime = DisplayValue(facility.OpenTime),
                CloseTime = DisplayValue(facility.CloseTime),
                HotlineNumber = DisplayValue(facility.HotlineNumber),
                ImageUrl = GetImagePath(facility.IconUrl)
            };
        }

        private static string DisplayValue(string? value)
        {
            return string.IsNullOrWhiteSpace(value)
                ? "Not provided"
                : value;
        }

        private static string? GetImagePath(string? iconUrl)
        {
            if (string.IsNullOrWhiteSpace(iconUrl))
                return null;

            if (Uri.TryCreate(iconUrl, UriKind.Absolute, out _))
                return iconUrl;

            return $"pack://application:,,,/Images/{iconUrl}";
        }

        private void CloseButton_Click(
            object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void NavigateButton_Click(
            object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                this,
                $"Facility: {_facility.Name}\n" +
                $"Location: {_selectedFloor}\n\n" +
                "Map navigation is not connected yet.",
                "Facility Location",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
    }
}