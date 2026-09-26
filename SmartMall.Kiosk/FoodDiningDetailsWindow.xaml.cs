using System.Windows;

namespace SmartMall.Kiosk
{
    /// <summary>
    /// Interaction logic for FoodDiningDetailsWindow.xaml
    /// </summary>
    public partial class FoodDiningDetailsWindow : Window
    {
        // =========================================================
        // Selected restaurant
        // =========================================================
        // This object contains the restaurant information
        // selected from the Food & Dining list.
        private readonly FoodDiningWindow.FoodDiningDTO _restaurant;


        // =========================================================
        // Constructor
        // =========================================================
        // The selected restaurant is passed into this window
        // when the user clicks a restaurant.
        public FoodDiningDetailsWindow(
    FoodDiningWindow.FoodDiningDTO restaurant)
        {
            InitializeComponent();

            _restaurant = restaurant;

            // Display the selected restaurant information.
            DisplayRestaurantDetails();
        }


        // =========================================================
        // Display restaurant information
        // =========================================================
        private void DisplayRestaurantDetails()
        {
            // Change the page title to the restaurant name.
            Title = _restaurant.Name;

            // Update the information shown on the screen.
            RestaurantNameText.Text = _restaurant.Name;
            CuisineText.Text = _restaurant.Cuisine;

            FloorText.Text =
                $"Floor: {_restaurant.FloorName}";

            UnitText.Text =
                $"Unit: {_restaurant.UnitNumber}";

            OpeningText.Text =
                $"Opening: {_restaurant.OpeningTime}";

            ClosingText.Text =
                $"Closing: {_restaurant.ClosingTime}";

            HotlineText.Text =
                $"Hotline: {_restaurant.Hotline}";
        }
    }
}