using SmartMall.API.DTOs;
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
            // Retrieve the shop data from the DataContext
            var currentShop = this.DataContext as KioskShopDTO;

            if (currentShop == null || currentShop.MapNodeId == null || currentShop.MapNodeId == 0)
            {
                MessageBox.Show("Navigation coordinates have not been set up for this shop yet.", "Route Not Available", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Pass the MapNodeId to the MapNavigationWindow
            Window mapWindow = WindowFactory.CreateMapWindow(currentShop.Name, currentShop.MapNodeId.Value);
            mapWindow.Show();

            // Optional: Close the details window after opening the map
            this.Close();
        }
    }
}