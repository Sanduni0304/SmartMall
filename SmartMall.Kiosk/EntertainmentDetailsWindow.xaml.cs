using SmartMall.API.DTOs;
using System.Windows;

namespace SmartMall.Kiosk
{
    public partial class EntertainmentDetailsWindow : Window
    {
        public EntertainmentDetailsWindow(KioskEntertainmentDTO entertainmentData)
        {
            InitializeComponent();

            // Connects the UI variables to your DTO data
            this.DataContext = entertainmentData;
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void NavigateButton_Click(object sender, RoutedEventArgs e)
        {
            // 1. Cast to KioskEntertainmentDTO instead of KioskShopDTO
            if (this.DataContext is KioskEntertainmentDTO currentEntertainment)
            {
                // 2. Check if the venue has a valid map node assigned
                if (currentEntertainment.MapNodeId.HasValue && currentEntertainment.MapNodeId.Value > 0)
                {
                    // 3. Pass the Name, Kiosk Start Node (18), and Destination Node
                    MapNavigationWindow mapWindow = new MapNavigationWindow(currentEntertainment.Name, 18, currentEntertainment.MapNodeId.Value);
                    mapWindow.ShowDialog();
                }
                else
                {
                    MessageBox.Show("Navigation coordinates have not been set up for this entertainment venue yet.", "Route Not Available", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
        }
    }
}