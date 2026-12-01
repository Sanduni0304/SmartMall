
using SmartMall.Kiosk.Services;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace SmartMall.Kiosk
{
    public partial class HelpWindow : Window
    {
        private readonly HelpApi _helpApi = new HelpApi();

        public HelpWindow()
        {
            InitializeComponent();
        }

        // Add customer or AI messages to the chat area
        private void AddChatMessage(string message, bool isUser)
        {
            Border messageBorder = new Border
            {
                Background = isUser
                    ? new SolidColorBrush(Color.FromRgb(219, 234, 254))
                    : new SolidColorBrush(Color.FromRgb(241, 245, 249)),

                CornerRadius = new CornerRadius(12),
                Padding = new Thickness(15),
                Margin = new Thickness(5, 8, 5, 8),
                MaxWidth = 650,

                HorizontalAlignment = isUser
                    ? HorizontalAlignment.Right
                    : HorizontalAlignment.Left
            };

            TextBlock messageText = new TextBlock
            {
                Text = message,
                FontSize = 17,
                TextWrapping = TextWrapping.Wrap,
                Foreground = new SolidColorBrush(
                    Color.FromRgb(30, 41, 59)
                )
            };

            messageBorder.Child = messageText;

            ChatPanel.Children.Add(messageBorder);

            // Automatically scroll to the latest message
            ChatScrollViewer.ScrollToEnd();
        }

        // Send customer question to the AI backend
        private async void SendButton_Click(object sender, RoutedEventArgs e)
        {
            string question = QuestionTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(question))
            {
                return;
            }

            if (sender is not Button sendButton)
            {
                return;
            }

            // Display customer question
            AddChatMessage(question, true);

            // Clear input box
            QuestionTextBox.Clear();

            try
            {
                // Disable button while waiting for AI
                sendButton.IsEnabled = false;
                sendButton.Content = "Thinking...";

                // Get answer from AI backend
                string answer = await _helpApi.AskQuestionAsync(question);

                // Display AI response
                AddChatMessage(answer, false);
            }
            catch (Exception)
            {
                AddChatMessage(
                    "Sorry, I'm unable to connect right now. Please try again.",
                    false
                );
            }
            finally
            {
                // Re-enable Send button
                sendButton.IsEnabled = true;
                sendButton.Content = "Send";
            }
        }
    }
}
