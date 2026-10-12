public partial class ParkingInformationWindow : Window
{
    public ParkingInformationWindow()
    {
        InitializeComponent();
       
    }

    
    private async void FetchParkingData_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error: {ex.Message}");
        }
    }
}