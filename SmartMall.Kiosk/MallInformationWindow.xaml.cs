using System.Windows;

namespace SmartMall.Kiosk
{
    public partial class MallInformationWindow : Window
    {
        public MallInformationWindow()
        {
            InitializeComponent();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }
    }
}