using System.Windows;
using static SmartMall.Kiosk.PromotionsWindow;

namespace SmartMall.Kiosk
{
    public partial class PromotionDetailWindow : Window
    {
        // 1. Accept the PromotionItem data in the constructor
        public PromotionDetailWindow(PromotionItem promotionData)
        {
            InitializeComponent();

            // 2. Connect the UI variables to the data
            this.DataContext = promotionData;
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void NavigateButton_Click(object sender, RoutedEventArgs e)
        {
            // 3. Cast the DataContext back to a PromotionItem
            if (this.DataContext is PromotionItem currentPromo)
            {
                if (currentPromo.MapNodeId.HasValue && currentPromo.MapNodeId.Value > 0)
                {
                    // Pass the Store Name, Kiosk Node (18), and Destination Node
                    MapNavigationWindow mapWindow = new MapNavigationWindow(currentPromo.StoreName, 18, currentPromo.MapNodeId.Value);
                    mapWindow.ShowDialog();
                }
                else
                {
                    MessageBox.Show("Navigation coordinates have not been set up for this promotion yet.", "Route Not Available", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
        }
    }
}