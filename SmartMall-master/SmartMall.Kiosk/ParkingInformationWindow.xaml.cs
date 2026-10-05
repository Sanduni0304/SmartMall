using System.Windows;

namespace SmartMall.Kiosk
{
    public partial class ParkingInformationWindow : Window
    {
        public ParkingInformationWindow()
        {
            InitializeComponent();
        }

        
        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}