
using System;
using System.Windows;
using System.Windows.Controls;
using SmartMall.Kiosk.Services;

namespace SmartMall.Kiosk
{
    public partial class HelpWindow : Window
    {
        private readonly HelpApi _helpApi = new HelpApi();

        public HelpWindow()
        {
            InitializeComponent();
        }

        private async void SendButton_Click(object sender, RoutedEventArgs e)
        {
            string question = QuestionTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(question))
            {
                MessageBox.Show("Please enter a question.");
                return;
            }

            try
            {
                // Disable button while waiting for AI response
                if (sender is Button sendButton)
                {
                    sendButton.IsEnabled = false;
                    sendButton.Content = "Thinking...";
                }

                // Send question to ASP.NET Core API
                string answer = await _helpApi.AskQuestionAsync(question);

                // Display AI response
                MessageBox.Show(answer, "SmartMall AI Assistant");

                // Clear input
                QuestionTextBox.Clear();
            }
            catch (Exception)
            {
                MessageBox.Show(
                    "Unable to connect to SmartMall AI Assistant. Please try again.",
                    "Connection Error"
                );
            }
            finally
            {
                if (sender is Button sendButton)
                {
                    sendButton.IsEnabled = true;
                    sendButton.Content = "Send";
                }
            }
        }
    }
}
