
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace SmartMall.Kiosk
{
    public partial class FacilityLocationsWindow : Window
    {
        // Kiosk starting MapNode ID.
        // Verify that ID 1 is your actual kiosk node in the database.
        private const int KioskNodeId = 1;

        public FacilityLocationsWindow(
            FacilityGroupDTO selectedGroup,
            List<KioskFloorDTO> allFloors)
        {
            InitializeComponent();

            // Display the selected facility name.
            FacilityTitle.Text = selectedGroup.Name;

            // Group physical facility records by their floor.
            var floorGroups = selectedGroup.Locations
                .Where(f => f.FloorId.HasValue)
                .GroupBy(f => f.FloorId.Value)
                .OrderBy(g => g.Key)
                .Select(g => new FacilityFloorGroup
                {
                    FloorName = GetFloorName(g.Key, allFloors),
                    Locations = g.ToList()
                })
                .ToList();

            // Display the grouped locations in XAML.
            FloorsItemsControl.ItemsSource = floorGroups;
        }

        // Get the floor name using the floor ID.
        private string GetFloorName(
            int floorId,
            List<KioskFloorDTO> allFloors)
        {
            var floor = allFloors.FirstOrDefault(f => f.Id == floorId);

            if (floor != null)
            {
                return floor.Name;
            }

            return "Floor " + floorId;
        }

        // Handle Navigate Here button clicks.
        private void NavigateButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (sender is Button button &&
                button.Tag is KioskFacilityDTO facility)
            {
                // Check whether the facility has a navigation node.
                if (!facility.MapNodeId.HasValue)
                {
                    MessageBox.Show(
                        "Navigation information is not available for this location.",
                        "Navigation",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);

                    return;
                }

                // Open the existing map navigation window.
                MapNavigationWindow navigationWindow =
                    new MapNavigationWindow(
                        facility.Name + " - " + facility.LocationText,
                        KioskNodeId,
                        facility.MapNodeId.Value);

                navigationWindow.Show();
            }
        }
    }

    // Represents one floor and its facility locations.
    public class FacilityFloorGroup
    {
        public string FloorName { get; set; }

        public List<KioskFacilityDTO> Locations { get; set; }
    }
}
