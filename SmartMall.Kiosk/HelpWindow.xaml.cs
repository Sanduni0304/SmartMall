
using SmartMall.Kiosk.Services;
using System;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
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
            EmptyState.Visibility = Visibility.Collapsed;

            StackPanel messageContainer = new StackPanel
            {
                HorizontalAlignment = isUser
                    ? HorizontalAlignment.Right
                    : HorizontalAlignment.Left,

                MaxWidth = 760,
                Margin = new Thickness(5, 10, 5, 10)
            };

            // Message sender label
            TextBlock senderLabel = new TextBlock
            {
                Text = isUser ? "YOU" : "SMARTMALL AI",
                FontSize = 11,
                FontWeight = FontWeights.SemiBold,
                Foreground = new SolidColorBrush(
                    Color.FromRgb(100, 116, 139)
                ),
                Margin = new Thickness(5, 0, 5, 6)
            };

            if (isUser)
            {
                senderLabel.HorizontalAlignment =
                    HorizontalAlignment.Right;
            }

            // Message bubble
            Border messageBorder = new Border
            {
                Background = isUser
                    ? new SolidColorBrush(Color.FromRgb(239, 246, 255))
                    : new SolidColorBrush(Color.FromRgb(248, 250, 252)),

                BorderBrush = isUser
                    ? new SolidColorBrush(Color.FromRgb(219, 234, 254))
                    : new SolidColorBrush(Color.FromRgb(226, 232, 240)),

                BorderThickness = new Thickness(1),

                CornerRadius = new CornerRadius(12),

                Padding = new Thickness(16, 12, 16, 12)
            };

            TextBlock messageText = new TextBlock
            {
                FontSize = 15,
                TextWrapping = TextWrapping.Wrap,
                LineHeight = 23,
                Foreground = new SolidColorBrush(
                    Color.FromRgb(30, 41, 59)
                )
            };

            FormatMessage(messageText, message);

            messageBorder.Child = messageText;

            messageContainer.Children.Add(senderLabel);
            messageContainer.Children.Add(messageBorder);

            ChatPanel.Children.Add(messageContainer);

            ChatScrollViewer.ScrollToEnd();
        }

        // Format basic Markdown in AI responses
        private void FormatMessage(TextBlock textBlock, string message)
        {
            string[] lines = message
                .Replace("\r", "")
                .Split('\n');

            for (int i = 0; i < lines.Length; i++)
            {
                if (i > 0)
                {
                    textBlock.Inlines.Add(new LineBreak());
                }

                string line = lines[i];

                if (line.StartsWith("- "))
                {
                    textBlock.Inlines.Add(
                        new Run("• ")
                    );

                    line = line.Substring(2);
                }

                MatchCollection matches = Regex.Matches(
                    line,
                    @"\*\*(.*?)\*\*"
                );

                int position = 0;

                foreach (Match match in matches)
                {
                    if (match.Index > position)
                    {
                        textBlock.Inlines.Add(
                            new Run(
                                line.Substring(
                                    position,
                                    match.Index - position
                                )
                            )
                        );
                    }

                    textBlock.Inlines.Add(
                        new Run(match.Groups[1].Value)
                        {
                            FontWeight = FontWeights.Bold
                        }
                    );

                    position = match.Index + match.Length;
                }

                if (position < line.Length)
                {
                    textBlock.Inlines.Add(
                        new Run(line.Substring(position))
                    );
                }
            }
        }

        // Send customer question to AI backend
        private async void SendButton_Click(
            object sender,
            RoutedEventArgs e)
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

            QuestionTextBox.Clear();

            try
            {
                sendButton.IsEnabled = false;
                sendButton.Content = "Thinking...";

                // Existing FastAPI connection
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
                sendButton.IsEnabled = true;
                sendButton.Content = "Send";

                QuestionTextBox.Focus();
            }
        }
    }
}
