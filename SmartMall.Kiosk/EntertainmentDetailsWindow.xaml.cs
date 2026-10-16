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
            // Grab the entertainment data currently bound to this popup
            if (this.DataContext is KioskEntertainmentDTO currentItem)
            {
                // Check if the entertainment venue actually has coordinates in the database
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