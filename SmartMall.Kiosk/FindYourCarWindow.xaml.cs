
using System.Windows;
using System.Windows.Input;

namespace SmartMall.Kiosk
{
    public partial class FindYourCarWindow : Window
    {
        public string LicensePlate { get; private set; } = string.Empty;

        public FindYourCarWindow()
        {
            InitializeComponent();

            Loaded += FindYourCarWindow_Loaded;
        }

        private void FindYourCarWindow_Loaded(object sender, RoutedEventArgs e)
        {
            LicensePlateTextBox.Focus();
        }

        private void Search_Click(object sender, RoutedEventArgs e)
        {
            string plate = LicensePlateTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(plate))
            {
                ValidationText.Text =
                    "Please enter your vehicle number plate.";

                LicensePlateTextBox.Focus();
                return;
            }

            ValidationText.Text = string.Empty;

            LicensePlate = plate.ToUpperInvariant();

            DialogResult = true;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}

