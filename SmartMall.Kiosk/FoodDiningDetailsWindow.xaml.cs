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
            // You can add your wayfinding/map routing logic here in the future
            MessageBox.Show("Navigation routing will start here!", "Navigate");
            this.Close();
        }
    }
}