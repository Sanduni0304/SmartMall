using SmartMall.API.DTOs;
using System.Windows;

namespace SmartMall.Kiosk
{
    public partial class FoodDiningDetailsWindow : Window
    {
        // The constructor expects the DTO passed from your Factory
        public FoodDiningDetailsWindow(FoodDiningDTO foodData)
        {
            InitializeComponent();

            // This single line magically connects all the {Binding} tags in your XAML to the data!
            this.DataContext = foodData;
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            // Closes the popup modal and returns to the main Food list
            this.Close();
        }

        private void NavigateButton_Click(object sender, RoutedEventArgs e)
        {
            // 1. Cast to FoodDiningDTO instead of KioskShopDTO
            if (this.DataContext is FoodDiningDTO currentFood)
            {
                // 2. Check if the restaurant has a valid map node assigned
                if (currentFood.MapNodeId.HasValue && currentFood.MapNodeId.Value > 0)
                {
                    // 3. Pass the Name, Kiosk Start Node (18), and Destination Node
                    MapNavigationWindow mapWindow = new MapNavigationWindow(currentFood.Name, 18, currentFood.MapNodeId.Value);
                    mapWindow.ShowDialog();
                }
                else
                {
                    MessageBox.Show("Navigation coordinates have not been set up for this restaurant yet.", "Route Not Available", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
        }
    }
}