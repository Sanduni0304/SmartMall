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

        // Opens the Food & Dining window when the red
        // "Food & Dining" button is clicked.
        private void FoodDiningButton_Click(object sender, RoutedEventArgs e)
        {
            FoodDiningWindow foodDiningWindow = new FoodDiningWindow();
            foodDiningWindow.Show();
        }
    }
}