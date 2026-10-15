using System.Text;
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

        // Opens the Shop Search window when the blue "Shops & Stores" button is clicked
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

            // If your app normally hides or closes the main menu when opening a module, uncomment this:
            // this.Close(); 
        }

        //Connect Promotions to the home screen
        private void PromotionsButton_Click(object sender, RoutedEventArgs e)
        {
            PromotionsWindow promotionsWindow = new PromotionsWindow();
            promotionsWindow.Show();
        }


    }
}