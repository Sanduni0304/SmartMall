using SmartMall.API.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace SmartMall.Kiosk
{
    public partial class Entertainment : Window
    {
        private List<EntertainmentDTO> entertainmentData = new List<EntertainmentDTO>();
        private static readonly HttpClient client = new HttpClient();
        private Button activeButton = null;

        public Entertainment()
        {
            InitializeComponent();
            activeButton = btnAll;
            LoadEntertainmentFromApi();
        }

        // ==========================================
        // 1. API LOAD
        // ==========================================
        private async void LoadEntertainmentFromApi()
        {
            try
            {
                string apiUrl = "http://localhost:5000/api/Entertainment";
                var response = await client.GetFromJsonAsync<List<EntertainmentDTO>>(apiUrl);

                if (response != null)
                {
                    entertainmentData = response;
                    DisplayEntertainment(entertainmentData);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Cannot Load Data: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ==========================================
        // 2. DISPLAY CARDS IN UI
        // ==========================================
        private void DisplayEntertainment(List<EntertainmentDTO> list)
        {
            EntertainmentList.Children.Clear();

            if (list == null || !list.Any())
            {
                TextBlock emptyMessage = new TextBlock
                {
                    Text = "No Categories.",
                    FontSize = 16,
                    Foreground = Brushes.Gray,
                    Margin = new Thickness(0, 30, 0, 0),
                    HorizontalAlignment = HorizontalAlignment.Center
                };
                EntertainmentList.Children.Add(emptyMessage);
                return;
            }

            foreach (var item in list)
            {
                Border card = CreateEntertainmentCard(item);
                EntertainmentList.Children.Add(card);
            }
        }

        // ==========================================
        // 3. CREATE CARD ITEM
        // ==========================================
        private Border CreateEntertainmentCard(EntertainmentDTO item)
        {
            Border card = new Border
            {
                Background = Brushes.White,
                BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#E2E8F0")),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(16),
                Margin = new Thickness(0, 0, 0, 16),
                Padding = new Thickness(20),
                Cursor = Cursors.Hand
            };

            Grid grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            // Icon Box
            Border imageBox = new Border
            {
                Width = 70,
                Height = 70,
                Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F1F5F9")),
                CornerRadius = new CornerRadius(12),
                Margin = new Thickness(0, 0, 20, 0)
            };

            TextBlock iconText = new TextBlock
            {
                Text = GetCategoryIcon(item.Category?.Name),
                FontSize = 30,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };
            imageBox.Child = iconText;
            Grid.SetColumn(imageBox, 0);

            // Details Panel
            StackPanel infoPanel = new StackPanel { VerticalAlignment = VerticalAlignment.Center };

            TextBlock titleText = new TextBlock
            {
                Text = item.Name,
                FontSize = 20,
                FontWeight = FontWeights.Bold,
                Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#0F172A")),
                Margin = new Thickness(0, 0, 0, 4)
            };

            
            TextBlock descText = new TextBlock
            {
                Text = !string.IsNullOrEmpty(item.Description) ? item.Description : (item.Category?.Name ?? "General"),
                FontSize = 14,
                Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#64748B")),
                Margin = new Thickness(0, 0, 0, 2)
            };


            string floorName = item.Floor != null ? item.Floor.Name : (item.FloorId > 0 ? $"Level {item.FloorId}" : "Level N/A");

            TextBlock floorText = new TextBlock
            {
                Text = floorName, 
                FontSize = 14,
                Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#64748B"))
            };

            infoPanel.Children.Add(titleText);
            infoPanel.Children.Add(descText);
            infoPanel.Children.Add(floorText);
            Grid.SetColumn(infoPanel, 1);

            // Arrow
            TextBlock arrowText = new TextBlock
            {
                Text = ">",
                FontSize = 22,
                FontWeight = FontWeights.Bold,
                Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#CBD5E1")),
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(10, 0, 10, 0)
            };
            Grid.SetColumn(arrowText, 2);

            grid.Children.Add(imageBox);
            grid.Children.Add(infoPanel);
            grid.Children.Add(arrowText);

            card.Child = grid;

            // Click -> Open Popup
            card.MouseLeftButtonUp += (s, e) => OpenPopup(item);

            return card;
        }

        private string GetCategoryIcon(string categoryName)
        {
            if (string.IsNullOrEmpty(categoryName)) return "🎟️";

            switch (categoryName.Trim().ToLower())
            {
                case "cinema": return "🎬";
                case "activities": return "🎮";
                case "kid zone": return "🧸";
                case "events": return "🎉";
                default: return "🎟️";
            }
        }

        // ==========================================
        // 4. POPUP DETAILS LOGIC
        // ==========================================
        private void OpenPopup(EntertainmentDTO item)
        {
            lblName.Text = item.Name;
            lblCategory.Text = item.Category?.Name ?? "General";
            lblIcon.Text = GetCategoryIcon(item.Category?.Name);

            string floorName = item.Floor != null ? item.Floor.Name : (item.FloorId > 0 ? $"Level {item.FloorId}" : "Level N/A");
            lblLocation.Text = $"{floorName} •";
            lblHours.Text = string.IsNullOrEmpty(item.Hours) ? "N/A" : item.Hours;
            lblHotline.Text = string.IsNullOrEmpty(item.Hotline) ? "N/A" : item.Hotline;

            DetailPopupOverlay.Visibility = Visibility.Visible;
            DetailPopup.Visibility = Visibility.Visible;
        }

        private void ClosePopup_Click(object sender, RoutedEventArgs e)
        {
            DetailPopupOverlay.Visibility = Visibility.Collapsed;
            DetailPopup.Visibility = Visibility.Collapsed;
        }

        private void Navigate_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Navigating to destination...", "SmartMall Navigation");
        }

        // ==========================================
        // 5. CATEGORY FILTER LOGIC
        // ==========================================
        private void SetActiveButton(Button clickedButton)
        {
            if (activeButton != null)
            {
                activeButton.Background = Brushes.White;
                activeButton.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#475569"));
                activeButton.BorderThickness = new Thickness(1);
            }

            clickedButton.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#0047AB"));
            clickedButton.Foreground = Brushes.White;
            clickedButton.BorderThickness = new Thickness(0);
            activeButton = clickedButton;
        }

        private void All_Click(object sender, RoutedEventArgs e)
        {
            SetActiveButton((Button)sender);
            DisplayEntertainment(entertainmentData);
        }

        private void Cinema_Click(object sender, RoutedEventArgs e)
        {
            SetActiveButton((Button)sender);
            FilterByCategory("Cinema");
        }

        private void Events_Click(object sender, RoutedEventArgs e)
        {
            SetActiveButton((Button)sender);
            FilterByCategory("Events");
        }

        private void Activities_Click(object sender, RoutedEventArgs e)
        {
            SetActiveButton((Button)sender);
            FilterByCategory("Activities");
        }

        private void Kids_Click(object sender, RoutedEventArgs e)
        {
            SetActiveButton((Button)sender);
            FilterByCategory("Kid Zone");
        }

        private void FilterByCategory(string categoryName)
        {
            if (entertainmentData == null) return;

            
            var filtered = entertainmentData
                .Where(x => x.Category != null &&
                       x.Category.Name != null &&
                       x.Category.Name.Trim().Equals(categoryName.Trim(), StringComparison.OrdinalIgnoreCase))
                .ToList();

            DisplayEntertainment(filtered);
        }

        // ==========================================
        // 6. SEARCH & BACK
        // ==========================================
        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (entertainmentData == null) return;

            string search = txtSearch.Text.Trim().ToLower();

            var result = entertainmentData
                .Where(x =>
                    (x.Name != null && x.Name.ToLower().Contains(search)) ||
                    (x.Description != null && x.Description.ToLower().Contains(search)) ||
                    (x.Category != null && x.Category.Name.ToLower().Contains(search)))
                .ToList();

            DisplayEntertainment(result);
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}