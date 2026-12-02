
using SmartMall.Kiosk.Services;
using QRCoder;
using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace SmartMall.Kiosk
{
    public partial class HelpWindow : Window
    {
        private readonly HelpApi _helpApi = new HelpApi();

        // Mobile React chatbot URL.
        // Update this IP if your computer's network IP changes.
        private const string ChatbotMobileUrl =
            "http://172.30.212.123:5173/?mode=chatbot";


        public HelpWindow()
        {
            InitializeComponent();

            // Generate the chatbot QR code when the window opens.
            GenerateChatbotQRCode();
        }


        // GENERATE CHATBOT QR CODE
     
        private void GenerateChatbotQRCode()
        {
            try
            {
                
                using var generator = new QRCodeGenerator();

               
                using var qrData = generator.CreateQrCode(
                    ChatbotMobileUrl,
                    QRCodeGenerator.ECCLevel.Q
                );

                // Generate the QR code as PNG bytes.
                using var qrCode = new PngByteQRCode(qrData);

                byte[] pngBytes = qrCode.GetGraphic(10);

                // Convert the PNG bytes into a WPF image.
                using var stream = new MemoryStream(pngBytes);

                var bitmap = new BitmapImage();

                bitmap.BeginInit();

                
                bitmap.CacheOption = BitmapCacheOption.OnLoad;

                bitmap.StreamSource = stream;

                bitmap.EndInit();

                ChatbotQrImage.Source = bitmap;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to generate the chatbot QR code.\n" + ex.Message,
                    "QR Code Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );
            }
        }


        // ADD CUSTOMER OR AI MESSAGE TO CHAT
       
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

            ChatScrollViewer.ScrollToEnd();
        }


        // SEND CUSTOMER QUESTION TO AI BACKEND
    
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

            // Display the customer's question.
            AddChatMessage(question, true);

        
            QuestionTextBox.Clear();

            try
            {
             
                sendButton.IsEnabled = false;
                sendButton.Content = "Thinking...";

                // Request an answer from the existing AI backend.
                string answer =
                    await _helpApi.AskQuestionAsync(question);

                // Display the AI response.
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
                // Enable the Send button again.
                sendButton.IsEnabled = true;
                sendButton.Content = "Send";
            }
        }
    }
}
