
using System.Windows;

namespace SmartMall.Kiosk
{
    public partial class PromotionDetailWindow : Window
    {
        public PromotionDetailWindow()
        {
            InitializeComponent();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void NavigateButton_Click(object sender, RoutedEventArgs e)
        {
            // Connect this to the existing SmartMall indoor navigation logic.
            MessageBox.Show(
                "Navigation will be connected to the selected promotion location.",
                "Mall Navigation",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
    }
}
