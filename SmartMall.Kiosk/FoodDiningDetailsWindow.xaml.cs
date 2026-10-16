using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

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
            // Grab the food/dining data currently bound to this popup
            if (this.DataContext is FoodDiningDTO currentItem)
            {
                // Check if the restaurant actually has coordinates in the database
                if (currentItem.MapX > 0 && currentItem.MapY > 0)
                {
                    // Pass the unique X and Y to the map window
                    MapNavigationWindow mapWindow = new MapNavigationWindow(currentItem.Name, currentItem.MapX, currentItem.MapY);
                    mapWindow.ShowDialog();
                }
                else
                {
                    // Show a warning if the database hasn't been updated for this location yet
                    MessageBox.Show("Navigation coordinates have not been set up for this location yet in the database.", "Route Not Available", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
        }
    }

}