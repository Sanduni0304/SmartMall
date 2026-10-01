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
            // Future navigation logic
            MessageBox.Show("Navigation routing will start here!", "Navigate");
            this.Close();
        }
    }
}