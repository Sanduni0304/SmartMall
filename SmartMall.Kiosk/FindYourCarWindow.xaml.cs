
using System.Windows;

namespace SmartMall.Kiosk
{
    public partial class FindYourCarWindow : Window
    {
        public string LicensePlate { get; private set; } = "";

        public FindYourCarWindow()
        {
            InitializeComponent();
            Loaded += (_, _) => PlateTextBox.Focus();
        }

        private void Find_Click(object sender, RoutedEventArgs e)
        {
            string plate = PlateTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(plate))
            {
                ErrorText.Text = "Please enter your vehicle number plate.";
                PlateTextBox.Focus();
                return;
            }

            LicensePlate = plate;
            DialogResult = true;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
