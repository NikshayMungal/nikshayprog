using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using Prog6221_POE_P2.Models;
using Prog6221_POE_P2.Services;
using Prog6221_POE_P2.Services.Prog6221_POE_P2.Services;

namespace Prog6221_POE_P2
{
    public partial class MainWindow : Window
    {
        // Delegate for demonstrating delegate usage
        public delegate void TipDisplayHandler(string tip);

        private readonly ChatSession _session;
        private readonly SentimentDetector _sentimentDetector;
        private readonly ResponseManager _responseManager;
        private readonly ObservableCollection<ChatMessage> _messages;
        private readonly Random _random = new();

        private string _currentTopic = string.Empty;
        private bool _isProcessing;

        public MainWindow()
        {
            InitializeComponent();

            // Initialise services
            _session = new ChatSession();
            _sentimentDetector = new SentimentDetector();
            _responseManager = new ResponseManager();
            _messages = new ObservableCollection<ChatMessage>();

            // Play voice greeting
            AudioService.PlayWelcomeGreeting();

            // Start name collection process
            Loaded += MainWindow_Loaded;
        }

        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            await ShowNameInputDialog();
        }

        private async Task ShowNameInputDialog()
        {
            // Create custom dialog for name input
            var dialog = new Window
            {
                Title = "Welcome to SafeNet Assistant",
                Width = 450,
                Height = 280,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Owner = this,
                Background = new SolidColorBrush(Color.FromRgb(26, 26, 46)),
                ResizeMode = ResizeMode.NoResize,
                WindowStyle = WindowStyle.None,
                BorderBrush = new SolidColorBrush(Color.FromRgb(0, 206, 209)),
                BorderThickness = new Thickness(2)
            };

            var grid = new Grid { Margin = new Thickness(20) };
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            // Title
            var titleText = new TextBlock
            {
                Text = "🔐 Cybersecurity Awareness Chatbot",
                FontSize = 18,
                FontWeight = FontWeights.Bold,
                Foreground = new SolidColorBrush(Colors.White),
                Margin = new Thickness(0, 0, 0, 20),
                TextAlignment = TextAlignment.Center
            };
            Grid.SetRow(titleText, 0);
            grid.Children.Add(titleText);

            // Instruction
            var instructionText = new TextBlock
            {
                Text = "Please enter your name to get started:",
                FontSize = 14,
                Foreground = new SolidColorBrush(Color.FromRgb(200, 200, 200)),
                Margin = new Thickness(0, 0, 0, 10)
            };
            Grid.SetRow(instructionText, 1);
            grid.Children.Add(instructionText);

            // Name input
            var nameBox = new TextBox
            {
                FontSize = 14,
                Padding = new Thickness(10),
                Margin = new Thickness(0, 0, 0, 20),
                Background = new SolidColorBrush(Color.FromRgb(26, 26, 46)),
                Foreground = new SolidColorBrush(Colors.White),
                BorderBrush = new SolidColorBrush(Color.FromRgb(26, 107, 138)),
                BorderThickness = new Thickness(1)
            };
            Grid.SetRow(nameBox, 2);
            grid.Children.Add(nameBox);

            // Button panel
            var buttonPanel = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center };
            var startButton = new Button
            {
                Content = "Start Chatting",
                Background = new SolidColorBrush(Color.FromRgb(0, 206, 209)),
                Foreground = new SolidColorBrush(Color.FromRgb(10, 46, 90)),
                FontSize = 14,
                FontWeight = FontWeights.Bold,
                Padding = new Thickness(20, 10, 20, 10),
                Margin = new Thickness(5),
                Cursor = Cursors.Hand,
                BorderThickness = new Thickness(0)
            };

            var errorText = new TextBlock
            {
                Foreground = new SolidColorBrush(Colors.Red),
                FontSize = 12,
                Margin = new Thickness(0, 5, 0, 0),
                TextAlignment = TextAlignment.Center
            };
            Grid.SetRow(errorText, 3);
            grid.Children.Add(errorText);

            startButton.Click += (s, args) =>
            {
                var name = nameBox.Text?.Trim();
                if (string.IsNullOrWhiteSpace(name))
                {
                    errorText.Text = "Please enter your name to continue.";
                    return;
                }

                if (!name.All(c => char.IsLetter(c) || char.IsWhiteSpace(c)))
                {
                    errorText.Text = "Name should contain only letters and spaces.";
                    return;
                }

                _session.UserName = name;
                _session.IsInitialised = true;
                WelcomeText.Text = $"👤 {name}";
                dialog.Close();
                InitializeChat();
            };

            nameBox.KeyDown += (s, args) =>
            {
                if (args.Key == Key.Enter)
                {
                    startButton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                }
            };

            buttonPanel.Children.Add(startButton);
            Grid.SetRow(buttonPanel, 3);
            grid.Children.Add(buttonPanel);

            dialog.Content = grid;
            dialog.ShowDialog();
        }

        private void InitializeChat()
        {
            // Display welcome message
            AddBotMessage($"Hello, {_session.UserName}! Welcome to SafeNet Assistant, your personal cybersecurity awareness chatbot.");
            AddBotMessage("I'm here to help South Africans stay safe online by educating you about cyber threats.");
            AddBotMessage("Type 'help' to see what topics I can assist with, or just ask me anything!");

            AddDivider();
        }

        private void AddBotMessage(string text)
        {
            var border = new Border
            {
                Style = (Style)FindResource("ChatBubbleStyle"),
                Background = new SolidColorBrush(Color.FromRgb(46, 125, 100)),
                HorizontalAlignment = HorizontalAlignment.Left,
                MaxWidth = 500
            };

            var textBlock = new TextBlock
            {
                Text = text,
                Foreground = Brushes.White,
                TextWrapping = TextWrapping.Wrap,
                FontSize = 13
            };

            border.Child = textBlock;

            var container = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 5, 0, 5) };
            container.Children.Add(border);

            ChatPanel.Children.Add(container);

            _messages.Add(new ChatMessage(text, false));

            ScrollToBottom();
        }

        private void AddUserMessage(string text)
        {
            var border = new Border
            {
                Style = (Style)FindResource("ChatBubbleStyle"),
                Background = new SolidColorBrush(Color.FromRgb(44, 62, 80)),
                HorizontalAlignment = HorizontalAlignment.Right,
                MaxWidth = 500
            };

            var textBlock = new TextBlock
            {
                Text = text,
                Foreground = Brushes.White,
                TextWrapping = TextWrapping.Wrap,
                FontSize = 13
            };

            border.Child = textBlock;

            var container = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 5, 0, 5) };
            container.Children.Add(border);

            ChatPanel.Children.Add(container);

            _messages.Add(new ChatMessage(text, true));

            ScrollToBottom();
        }

        private void AddDivider()
        {
            var divider = new Border
            {
                Height = 1,
                Background = new SolidColorBrush(Color.FromRgb(26, 107, 138)),
                Margin = new Thickness(0, 10, 0, 10),
                Opacity = 0.5
            };
            ChatPanel.Children.Add(divider);
        }

        private void ScrollToBottom()
        {
            ChatScrollViewer.ScrollToEnd();
        }

        private async void SendButton_Click(object sender, RoutedEventArgs e)
        {
            await SendMessage();
        }

        private async void MessageTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter && !Keyboard.Modifiers.HasFlag(ModifierKeys.Shift))
            {
                e.Handled = true;
                await SendMessage();
            }
        }

        private void MessageTextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            if (MessageTextBox.Text == "Type your message here...")
            {
                MessageTextBox.Text = "";
            }
        }

        private async Task SendMessage()
        {
            if (_isProcessing) return;

            string userInput = MessageTextBox.Text?.Trim();
            if (string.IsNullOrEmpty(userInput)) return;

            // Clear input
            MessageTextBox.Text = "";

            // Add user message to chat
            AddUserMessage(userInput);

            // Exit command
            if (userInput.Equals("exit", StringComparison.OrdinalIgnoreCase))
            {
                AddBotMessage($"Thank you for using SafeNet Assistant, {_session.UserName}. Stay safe online!");
                AddBotMessage("Turning Awareness into Protection 🔒");
                MessageTextBox.IsEnabled = false;
                SendButton.IsEnabled = false;
                return;
            }

            // Show typing indicator
            await ShowTypingIndicatorAsync();

            _isProcessing = true;

            try
            {
                // Process input asynchronously
                var response = await Task.Run(() => ProcessUserInput(userInput));

                HideTypingIndicator();
                AddBotMessage(response);
                AddDivider();
            }
            catch (Exception ex)
            {
                HideTypingIndicator();
                AddBotMessage("I encountered an issue. Please try again.");
            }
            finally
            {
                _isProcessing = false;
                MessageTextBox.Focus();
            }
        }

        private string ProcessUserInput(string input)
        {
            // Detect interest pattern
            if (input.StartsWith("I'm interested in", StringComparison.OrdinalIgnoreCase))
            {
                var parts = input.Split(new[] { "in" }, 2, StringSplitOptions.None);
                if (parts.Length == 2)
                {
                    var topic = parts[1].Trim().ToLower();
                    _session.RememberTopic(topic);
                    return $"Great! I'll remember that you're interested in {topic}. It's a crucial part of staying safe online.";
                }
            }

            // Detect sentiment first
            var sentiment = _sentimentDetector.DetectSentiment(input);
            if (!string.IsNullOrEmpty(sentiment))
            {
                var empatheticResponse = _sentimentDetector.GetEmpatheticResponse(sentiment);
                if (!string.IsNullOrEmpty(empatheticResponse))
                {
                    // After empathetic response, provide relevant tip
                    var tip = GetRelevantTip(input);
                    if (!string.IsNullOrEmpty(tip))
                    {
                        return $"{empatheticResponse}\n\n{tip}";
                    }
                    return empatheticResponse;
                }
            }

            // Direct response (exact matches)
            if (_responseManager.TryGetDirectResponse(input, out var directResponse))
            {
                return directResponse;
            }

            // Phishing tip request with delegate - FIXED
            // Phishing tip request with delegate - FIXED VERSION
            if (input.Contains("phishing tip", StringComparison.OrdinalIgnoreCase))
            {
                // Define delegate that returns string
                Func<string, string> tipDelegate = (tip) => tip;
                return tipDelegate(_responseManager.GetRandomPhishingTip());
            }

            // Follow-up / tell me more
            if (input.Equals("tell me more", StringComparison.OrdinalIgnoreCase) ||
                input.Equals("explain more", StringComparison.OrdinalIgnoreCase) ||
                input.Equals("continue", StringComparison.OrdinalIgnoreCase))
            {
                if (!string.IsNullOrEmpty(_currentTopic))
                {
                    return _responseManager.GetFollowUpResponse(_currentTopic);
                }
                return "What would you like to know more about? You can ask me about passwords, phishing, privacy, or other cybersecurity topics.";
            }

            // Another tip request
            if (input.Equals("another tip", StringComparison.OrdinalIgnoreCase) ||
                input.Equals("give me another tip", StringComparison.OrdinalIgnoreCase))
            {
                if (!string.IsNullOrEmpty(_currentTopic))
                {
                    return _responseManager.GetFollowUpResponse(_currentTopic);
                }
                return _responseManager.GetRandomPhishingTip();
            }

            // Keyword-based response
            if (_responseManager.TryGetKeywordResponse(input, out var keywordResponse, out var detectedTopic))
            {
                _currentTopic = detectedTopic;
                _session.RememberTopic(detectedTopic);
                return keywordResponse;
            }

            // Default response
            return _responseManager.DefaultResponse;
        }



        private string DisplayTip(string tip)
        {
            return tip;
        }

        private string GetRelevantTip(string input)
        {
            var lowerInput = input.ToLower();

            if (lowerInput.Contains("scam") || lowerInput.Contains("phishing"))
                return _responseManager.GetRandomPhishingTip();

            if (lowerInput.Contains("password"))
                return _responseManager.TryGetKeywordResponse("password", out var resp, out _) ? resp : null;

            if (lowerInput.Contains("privacy"))
                return _responseManager.TryGetKeywordResponse("privacy", out var resp2, out _) ? resp2 : null;

            return null;
        }

        private async Task ShowTypingIndicatorAsync()
        {
            await Dispatcher.InvokeAsync(() =>
            {
                TypingIndicator.Visibility = Visibility.Visible;

                // Animate dots
                var dotCount = 0;
                var timer = new Timer(_ =>
                {
                    dotCount = (dotCount % 3) + 1;
                    Dispatcher.Invoke(() =>
                    {
                        TypingDots.Text = new string('.', dotCount);
                    });
                }, null, 0, 500);

                // Store timer to stop later
                TypingIndicator.Tag = timer;
            });

            await Task.Delay(300); // Minimum typing time
        }

        private void HideTypingIndicator()
        {
            Dispatcher.Invoke(() =>
            {
                if (TypingIndicator.Tag is Timer timer)
                {
                    timer.Dispose();
                }
                TypingIndicator.Visibility = Visibility.Collapsed;
            });
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            ChatPanel.Children.Clear();
            InitializeChat();
            _currentTopic = string.Empty;
        }
    }
}