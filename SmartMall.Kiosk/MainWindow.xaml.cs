
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Net.Http;
using System.Net.Http.Json;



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

        //Connect Promotions to the home screen
        private void PromotionsButton_Click(object sender, RoutedEventArgs e)
        {
            PromotionsWindow promotionsWindow = new PromotionsWindow();
            promotionsWindow.Show();
        }


        private void FindFacilitiesButton_Click(object sender, RoutedEventArgs e)
        {
            Facilities facilitiesWindow = new Facilities();
            facilitiesWindow.Show();
        }

        // Opens the Mall Information page
        private void MallInformationButton_Click(object sender, RoutedEventArgs e)
        {
            MallInformationWindow mallWindow = new MallInformationWindow();
            mallWindow.Show();
        }

        // Opens the Mall Map page
        private void MallMapButton_Click(object sender, RoutedEventArgs e)
        {
            MallMapWindow mallMapWindow = new MallMapWindow();
            mallMapWindow.Show();
        }
    }
}
