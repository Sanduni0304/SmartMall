
using System.Windows;

namespace SmartMall.Kiosk
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        // Opens the Shop Search window
        private void FindShopButton_Click(object sender, RoutedEventArgs e)
        {
            FindShopWindow shopWindow = new FindShopWindow();
            shopWindow.Show();
        }

        private void EntertainmentButton_Click(object sender, RoutedEventArgs e)
        {
            Entertainment entertainmentWindow = new Entertainment();
            entertainmentWindow.Show();
        }

        private void FoodDiningButton_Click(object sender, RoutedEventArgs e)
        {
            FoodDiningWindow foodWindow = new FoodDiningWindow();
            foodWindow.Show();
        }

        private void ParkingButton_Click(object sender, RoutedEventArgs e)
        {
            ParkingInformationWindow parkingWindow =
                new ParkingInformationWindow();

            parkingWindow.Show();
        }
    }
}
