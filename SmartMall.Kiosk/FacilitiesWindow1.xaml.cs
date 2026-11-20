
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace SmartMall.Kiosk
{
    public partial class Facilities : Window
    {
        private readonly List<KioskFacilityDTO> _allFacilities = new();
        private readonly List<KioskFloorDTO> _allFloors = new();

        private readonly HttpClient _httpClient = new()
        {
            BaseAddress = new Uri("http://localhost:5120/")
        };

        public Facilities()
        {
            InitializeComponent();
            Loaded += Facilities_Loaded;
        }

        // Load facility and floor data from the API.
        private async void Facilities_Loaded(
            object sender, RoutedEventArgs e)
        {
            try
            {
                var facilities =
                    await _httpClient.GetFromJsonAsync<List<KioskFacilityDTO>>(
                        "api/Facilities");

                var floors =
                    await _httpClient.GetFromJsonAsync<List<KioskFloorDTO>>(
                        "api/Floors");

                _allFacilities.Clear();
                _allFloors.Clear();

                if (facilities != null)
                    _allFacilities.AddRange(facilities);

                if (floors != null)
                    _allFloors.AddRange(floors);



                ApplyFilters();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not load facilities.\n\n" + ex.Message,
                    "Connection Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        // Get the display name of a floor.
        private string GetFloorName(int floorId)
        {
            var floor = _allFloors.FirstOrDefault(
                f => f.Id == floorId);

            if (floor == null)
                return $"Floor {floorId}";

            if (!string.IsNullOrWhiteSpace(floor.Name))
                return floor.Name;

            return floorId switch
            {
                1 => "Ground Floor",
                2 => "Floor 1",
                _ => $"Floor {floor.Level}"
            };
        }

        // Group records with the same facility name.
        // Example: three Restrooms records become ONE Restrooms item.
        private List<FacilityGroupDTO> GetFacilityGroups()
        {
            return _allFacilities
                .GroupBy(
                    f => (f.Name ?? "").Trim(),
                    StringComparer.OrdinalIgnoreCase)
                .Select(group =>
                {
                    var records = group.ToList();
                    var first = records.First();

                    var floorNames = records
                        .Where(f => f.FloorId.HasValue)
                        .Select(f => GetFloorName(f.FloorId.Value))
                        .Distinct()
                        .ToList();

                    return new FacilityGroupDTO
                    {
                        Name = first.Name,
                        Description = first.Description,
                        IconUrl = first.IconUrl,

                        LocationText = string.Join(", ", floorNames),
                        Locations = records
                    };
                })
                .ToList();
        }

        // Search facilities.
        private void ApplyFilters()
        {
            if (!IsLoaded)
                return;

            string searchText = SearchBox.Text?.Trim() ?? "";

            if (searchText.Equals(
                "Search facilities and services...",
                StringComparison.OrdinalIgnoreCase))
            {
                searchText = "";
            }

            var filtered = GetFacilityGroups()
                .Where(group =>
                    (group.Name ?? "").Contains(
                        searchText,
                        StringComparison.OrdinalIgnoreCase)
                    ||
                    (group.Description ?? "").Contains(
                        searchText,
                        StringComparison.OrdinalIgnoreCase)
                    ||
                    (group.LocationText ?? "").Contains(
                        searchText,
                        StringComparison.OrdinalIgnoreCase))
                .ToList();

            FacilitiesList.ItemsSource = filtered;
        }

        private void SearchBox_TextChanged(
            object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }



        // Open the second window when a facility is selected.
        private void FacilitiesList_SelectionChanged(
            object sender, SelectionChangedEventArgs e)
        {
            if (FacilitiesList.SelectedItem is not FacilityGroupDTO selectedGroup)
                return;

            // Clear selection so the same item can be clicked again.
            FacilitiesList.SelectedItem = null;

            // Only records belonging to this selected facility are passed.
            var availableLocations = selectedGroup.Locations
                .Where(f => f.FloorId.HasValue)
                .ToList();

            if (availableLocations.Count == 0)
            {
                MessageBox.Show(
                    "No floor information is available for this facility.",
                    "Facility Information",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                return;
            }

            // Open the separate XAML-based locations window.
            var locationWindow = new FacilityLocationsWindow(
                selectedGroup,
                _allFloors)
            {
                Owner = this,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            locationWindow.ShowDialog();
        }

        // Clear the search placeholder.
        private void SearchBox_GotFocus(
            object sender, RoutedEventArgs e)
        {
            if (SearchBox.Text ==
                "Search facilities and services...")
            {
                SearchBox.Clear();
                SearchBox.Foreground =
                    new SolidColorBrush(Colors.Black);
            }
        }

        // Back button.
        private void Back_Click(
            object sender, RoutedEventArgs e)
        {
            Close();
        }
    }

    // One facility record returned by the API.
    public class KioskFacilityDTO
    {
        public int Id { get; set; }

        public string Name { get; set; } = "";

        public string Description { get; set; } = "";

        public string IconUrl { get; set; } = "";

        public int? CategoryId { get; set; }

        public string CategoryName { get; set; } = "";

        public int? FloorId { get; set; }

        public int? MapNodeId { get; set; }

        public double MapX { get; set; }

        public double MapY { get; set; }

        public string LocationText { get; set; } = "";

        public string OpenTime { get; set; } = "";

        public string CloseTime { get; set; } = "";

        public string HotlineNumber { get; set; } = "";
    }

    // A group of records with the same facility name.
    public class FacilityGroupDTO
    {
        public string Name { get; set; } = "";

        public string Description { get; set; } = "";

        public string IconUrl { get; set; } = "";



        public string LocationText { get; set; } = "";

        public List<KioskFacilityDTO> Locations { get; set; } = new();
    }

    // Floor information returned by api/Floors.
    public class KioskFloorDTO
    {
        public int Id { get; set; }

        public string Name { get; set; } = "";

        public int Level { get; set; }
    }
}
