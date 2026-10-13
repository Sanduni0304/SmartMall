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
    public partial class ShopDetailsWindow : Window
    {
        // The constructor accepts the specific shop data passed by the Factory
        public ShopDetailsWindow(KioskShopDTO shop)
        {
            InitializeComponent();

            // This connects all the {Binding ...} lines in your XAML to this specific shop
            this.DataContext = shop;
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close(); // Closes the popup and returns to the search list
        }

        private void NavigateButton_Click(object sender, RoutedEventArgs e)
        {
            if (this.DataContext is KioskShopDTO currentShop)
            {
                // Check if the shop actually has coordinates in the database
                if (currentShop.MapX > 0 && currentShop.MapY > 0)
                {
                    // Pass the unique X and Y to the map window
                    MapNavigationWindow mapWindow = new MapNavigationWindow(currentShop.Name, currentShop.MapX, currentShop.MapY);
                    mapWindow.ShowDialog();
                }
                else
                {
                    // Show a warning if the database hasn't been updated for this shop yet
                    MessageBox.Show("Navigation coordinates have not been set up for this shop yet in the database.", "Route Not Available", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
        }
    }
}