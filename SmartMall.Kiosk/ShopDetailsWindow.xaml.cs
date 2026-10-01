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
            // A placeholder for the future mall navigation feature
            if (DataContext is KioskShopDTO shop)
            {
                MessageBox.Show($"Calculating fastest walking route to {shop.LocationText}...", "Mall Navigation");
            }
        }
    }
}