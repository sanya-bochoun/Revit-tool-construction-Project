using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Effects;
using RevitStructureTools.Models;

namespace RevitStructureTools.Commands
{
    /// <summary>
    /// Custom Dialog for Grid Input Parameters
    /// </summary>
    public partial class GridInputDialog : Window
    {
        public GridData GridData { get; private set; }
        public bool IsVerticalTagTop { get; private set; } = true;
        public bool IsHorizontalTagLeft { get; private set; } = true;

        public GridInputDialog()
        {
            GridData = new GridData();
            InitializeComponent();
            DataContext = this;
        }

        private void InitializeComponent()
        {
            Title = "Grid Generator - Input Parameters";
            Width = 600;
            Height = 700;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            ResizeMode = ResizeMode.NoResize;
            Background = new SolidColorBrush(Color.FromRgb(248, 249, 250));

            var mainGrid = new Grid();
            mainGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // Header
            mainGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) }); // Content
            mainGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // Buttons

            // Header with gradient background
            var headerBorder = new Border
            {
                Background = new LinearGradientBrush
                {
                    StartPoint = new Point(0, 0),
                    EndPoint = new Point(1, 0),
                    GradientStops = new GradientStopCollection
                    {
                        new GradientStop(Color.FromRgb(59, 130, 246), 0.0), // Blue
                        new GradientStop(Color.FromRgb(37, 99, 235), 1.0)   // Darker Blue
                    }
                },
                Padding = new Thickness(25, 20, 25, 20),
                CornerRadius = new CornerRadius(0, 0, 0, 0)
            };
            var headerText = new TextBlock
            {
                Text = "Grid Line Generator - Input Parameters",
                FontSize = 20,
                FontWeight = FontWeights.SemiBold,
                Foreground = new SolidColorBrush(Colors.White),
                HorizontalAlignment = HorizontalAlignment.Center,
                Effect = new System.Windows.Media.Effects.DropShadowEffect
                {
                    Color = Colors.Black,
                    Direction = 270,
                    ShadowDepth = 2,
                    Opacity = 0.3,
                    BlurRadius = 3
                }
            };
            headerBorder.Child = headerText;
            Grid.SetRow(headerBorder, 0);
            mainGrid.Children.Add(headerBorder);

            // Content
            var scrollViewer = new ScrollViewer
            {
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                Background = new SolidColorBrush(Colors.Transparent),
                Padding = new Thickness(0, 10, 0, 10)
            };
            var contentPanel = new StackPanel 
            { 
                Margin = new Thickness(25, 25, 25, 25),
                Background = new SolidColorBrush(Colors.Transparent)
            };


            // Grid Count and Default Distances
            var gridCountGroup = new GroupBox
            {
                Header = "⚙️ Grid Configuration",
                Margin = new Thickness(0, 15, 0, 15),
                Background = new SolidColorBrush(Colors.White),
                BorderBrush = new SolidColorBrush(Color.FromRgb(220, 220, 220)),
                BorderThickness = new Thickness(1),
                Padding = new Thickness(15),
                FontWeight = FontWeights.SemiBold,
                Foreground = new SolidColorBrush(Color.FromRgb(55, 65, 81))
            };
            var gridCountPanel = new StackPanel();

            // Grid Count
            var countGrid = new Grid();
            countGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            countGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            countGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            countGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            var verticalCountLabel = new Label { Content = "Vertical Grid Count:", FontWeight = FontWeights.Medium, Foreground = new SolidColorBrush(Color.FromRgb(75, 85, 99)) };
            var verticalCountTextBox = new TextBox 
            { 
                Text = GridData.VerticalGridCount.ToString(), 
                Name = "VerticalCountTextBox",
                Padding = new Thickness(8, 6, 8, 6),
                BorderBrush = new SolidColorBrush(Color.FromRgb(209, 213, 219)),
                BorderThickness = new Thickness(1),
                Background = new SolidColorBrush(Colors.White),
                FontSize = 14
            };
            var horizontalCountLabel = new Label { Content = "Horizontal Grid Count:", FontWeight = FontWeights.Medium, Foreground = new SolidColorBrush(Color.FromRgb(75, 85, 99)) };
            var horizontalCountTextBox = new TextBox 
            { 
                Text = GridData.HorizontalGridCount.ToString(), 
                Name = "HorizontalCountTextBox",
                Padding = new Thickness(8, 6, 8, 6),
                BorderBrush = new SolidColorBrush(Color.FromRgb(209, 213, 219)),
                BorderThickness = new Thickness(1),
                Background = new SolidColorBrush(Colors.White),
                FontSize = 14
            };


            Grid.SetRow(verticalCountLabel, 0);
            Grid.SetColumn(verticalCountLabel, 0);
            Grid.SetRow(verticalCountTextBox, 0);
            Grid.SetColumn(verticalCountTextBox, 1);
            Grid.SetRow(horizontalCountLabel, 1);
            Grid.SetColumn(horizontalCountLabel, 0);
            Grid.SetRow(horizontalCountTextBox, 1);
            Grid.SetColumn(horizontalCountTextBox, 1);

            countGrid.Children.Add(verticalCountLabel);
            countGrid.Children.Add(verticalCountTextBox);
            countGrid.Children.Add(horizontalCountLabel);
            countGrid.Children.Add(horizontalCountTextBox);

            gridCountPanel.Children.Add(countGrid);
            gridCountGroup.Content = gridCountPanel;
            contentPanel.Children.Add(gridCountGroup);

            // Vertical Distances
            var verticalGroup = new GroupBox
            {
                Header = "📏 Vertical Grid Distances (millimeters)",
                Margin = new Thickness(0, 15, 0, 15),
                Background = new SolidColorBrush(Colors.White),
                BorderBrush = new SolidColorBrush(Color.FromRgb(220, 220, 220)),
                BorderThickness = new Thickness(1),
                Padding = new Thickness(15),
                FontWeight = FontWeights.SemiBold,
                Foreground = new SolidColorBrush(Color.FromRgb(55, 65, 81))
            };
            var verticalPanel = new StackPanel();
            var verticalTextBoxes = new List<TextBox>();
            
            // Create dynamic text boxes based on current grid count
            for (int i = 0; i < GridData.VerticalGridCount - 1; i++)
            {
                var rowPanel = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 5, 0, 5) };
                var label = new Label { Content = $"{i + 1}-{i + 2}:", Width = 40 };
                var textBox = new TextBox 
                { 
                    Text = "", 
                    Width = 140, 
                    Margin = new Thickness(8, 4, 8, 4), 
                    Name = $"VerticalTextBox{i}",
                    Tag = "โปรดกรอกข้อมูลระยะระหว่างกริด",
                    Padding = new Thickness(8, 6, 8, 6),
                    BorderBrush = new SolidColorBrush(Color.FromRgb(209, 213, 219)),
                    BorderThickness = new Thickness(1),
                    Background = new SolidColorBrush(Colors.White),
                    FontSize = 14
                };
                verticalTextBoxes.Add(textBox);
                rowPanel.Children.Add(label);
                rowPanel.Children.Add(textBox);
                verticalPanel.Children.Add(rowPanel);
            }
            verticalGroup.Content = verticalPanel;
            contentPanel.Children.Add(verticalGroup);

            // Horizontal Distances
            var horizontalGroup = new GroupBox
            {
                Header = "📐 Horizontal Grid Distances (millimeters)",
                Margin = new Thickness(0, 15, 0, 15),
                Background = new SolidColorBrush(Colors.White),
                BorderBrush = new SolidColorBrush(Color.FromRgb(220, 220, 220)),
                BorderThickness = new Thickness(1),
                Padding = new Thickness(15),
                FontWeight = FontWeights.SemiBold,
                Foreground = new SolidColorBrush(Color.FromRgb(55, 65, 81))
            };
            var horizontalPanel = new StackPanel();
            var horizontalTextBoxes = new List<TextBox>();
            
            // Create dynamic text boxes based on current grid count
            for (int i = 0; i < GridData.HorizontalGridCount - 1; i++)
            {
                var rowPanel = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 5, 0, 5) };
                var label = new Label { Content = $"{(char)('A' + i)}-{(char)('A' + i + 1)}:", Width = 40 };
                var textBox = new TextBox 
                { 
                    Text = "", 
                    Width = 140, 
                    Margin = new Thickness(8, 4, 8, 4), 
                    Name = $"HorizontalTextBox{i}",
                    Tag = "โปรดกรอกข้อมูลระยะระหว่างกริด",
                    Padding = new Thickness(8, 6, 8, 6),
                    BorderBrush = new SolidColorBrush(Color.FromRgb(209, 213, 219)),
                    BorderThickness = new Thickness(1),
                    Background = new SolidColorBrush(Colors.White),
                    FontSize = 14
                };
                horizontalTextBoxes.Add(textBox);
                rowPanel.Children.Add(label);
                rowPanel.Children.Add(textBox);
                horizontalPanel.Children.Add(rowPanel);
            }
            horizontalGroup.Content = horizontalPanel;
            contentPanel.Children.Add(horizontalGroup);

            // Add event handlers for grid count changes (after panels are created)
            verticalCountTextBox.TextChanged += (s, e) => {
                if (int.TryParse(verticalCountTextBox.Text, out int count) && count > 0 && count <= 26)
                {
                    UpdateVerticalTextBoxes(verticalPanel, verticalTextBoxes, count);
                }
                else if (count > 26)
                {
                    // Show warning and reset to maximum allowed value
                    MessageBox.Show("Maximum grid count is 26. Please enter a value between 1 and 26.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    verticalCountTextBox.Text = "26";
                }
            };
            horizontalCountTextBox.TextChanged += (s, e) => {
                if (int.TryParse(horizontalCountTextBox.Text, out int count) && count > 0 && count <= 26)
                {
                    UpdateHorizontalTextBoxes(horizontalPanel, horizontalTextBoxes, count);
                }
                else if (count > 26)
                {
                    // Show warning and reset to maximum allowed value
                    MessageBox.Show("Maximum grid count is 26. Please enter a value between 1 and 26.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    horizontalCountTextBox.Text = "26";
                }
            };

            // Tag Position Settings
            var tagGroup = new GroupBox
            {
                Header = "🏷️ Grid Tag Position",
                Margin = new Thickness(0, 15, 0, 15),
                Background = new SolidColorBrush(Colors.White),
                BorderBrush = new SolidColorBrush(Color.FromRgb(220, 220, 220)),
                BorderThickness = new Thickness(1),
                Padding = new Thickness(15),
                FontWeight = FontWeights.SemiBold,
                Foreground = new SolidColorBrush(Color.FromRgb(55, 65, 81))
            };
            var tagPanel = new StackPanel();

            var verticalTagGroup = new GroupBox
            {
                Header = "Vertical Grid Tags",
                Margin = new Thickness(0, 5, 0, 5)
            };
            var verticalTagPanel = new StackPanel();
            var verticalTagTopRadio = new RadioButton
            {
                Content = "Top",
                IsChecked = GridData.VerticalTagPosition == "Top",
                Name = "VerticalTagTopRadio"
            };
            var verticalTagBottomRadio = new RadioButton
            {
                Content = "Bottom",
                IsChecked = GridData.VerticalTagPosition == "Bottom",
                Name = "VerticalTagBottomRadio"
            };
            verticalTagPanel.Children.Add(verticalTagTopRadio);
            verticalTagPanel.Children.Add(verticalTagBottomRadio);
            verticalTagGroup.Content = verticalTagPanel;

            var horizontalTagGroup = new GroupBox
            {
                Header = "Horizontal Grid Tags",
                Margin = new Thickness(0, 5, 0, 5)
            };
            var horizontalTagPanel = new StackPanel();
            var horizontalTagLeftRadio = new RadioButton
            {
                Content = "Left",
                IsChecked = GridData.HorizontalTagPosition == "Left",
                Name = "HorizontalTagLeftRadio"
            };
            var horizontalTagRightRadio = new RadioButton
            {
                Content = "Right",
                IsChecked = GridData.HorizontalTagPosition == "Right",
                Name = "HorizontalTagRightRadio"
            };
            horizontalTagPanel.Children.Add(horizontalTagLeftRadio);
            horizontalTagPanel.Children.Add(horizontalTagRightRadio);
            horizontalTagGroup.Content = horizontalTagPanel;

            tagPanel.Children.Add(verticalTagGroup);
            tagPanel.Children.Add(horizontalTagGroup);
            tagGroup.Content = tagPanel;
            contentPanel.Children.Add(tagGroup);

            scrollViewer.Content = contentPanel;
            Grid.SetRow(scrollViewer, 1);
            mainGrid.Children.Add(scrollViewer);

            // Buttons
            var buttonPanel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(10, 10, 10, 10)
            };

            var okButton = new Button
            {
                Content = "✅ OK",
                Width = 100,
                Height = 35,
                Margin = new Thickness(8, 5, 8, 5),
                IsDefault = true,
                Background = new SolidColorBrush(Color.FromRgb(34, 197, 94)), // Green
                Foreground = new SolidColorBrush(Colors.White),
                FontWeight = FontWeights.SemiBold,
                FontSize = 14,
                BorderThickness = new Thickness(0),
                Cursor = System.Windows.Input.Cursors.Hand
            };
            okButton.Click += (s, e) =>
            {
                // Validate grid count values
                if (int.TryParse(verticalCountTextBox.Text, out int verticalCount))
                {
                    if (verticalCount > 0 && verticalCount <= 26)
                        GridData.VerticalGridCount = verticalCount;
                    else
                    {
                        MessageBox.Show("Vertical grid count must be between 1 and 26.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                }
                else
                {
                    MessageBox.Show("Please enter a valid number for vertical grid count.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (int.TryParse(horizontalCountTextBox.Text, out int horizontalCount))
                {
                    if (horizontalCount > 0 && horizontalCount <= 26)
                        GridData.HorizontalGridCount = horizontalCount;
                    else
                    {
                        MessageBox.Show("Horizontal grid count must be between 1 and 26.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                }
                else
                {
                    MessageBox.Show("Please enter a valid number for horizontal grid count.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Get individual distances (if user has customized them)
                var verticalDistances = new List<double>();
                for (int i = 0; i < verticalTextBoxes.Count; i++)
                {
                    if (double.TryParse(verticalTextBoxes[i].Text, out double distance))
                        verticalDistances.Add(distance); // Use mm directly
                }
                if (verticalDistances.Count > 0)
                    GridData.VerticalDistances = verticalDistances;

                var horizontalDistances = new List<double>();
                for (int i = 0; i < horizontalTextBoxes.Count; i++)
                {
                    if (double.TryParse(horizontalTextBoxes[i].Text, out double distance))
                        horizontalDistances.Add(distance); // Use mm directly
                }
                if (horizontalDistances.Count > 0)
                    GridData.HorizontalDistances = horizontalDistances;

                // Get tag positions and set to GridData
                GridData.VerticalTagPosition = verticalTagTopRadio.IsChecked == true ? "Top" : "Bottom";
                GridData.HorizontalTagPosition = horizontalTagLeftRadio.IsChecked == true ? "Left" : "Right";

                DialogResult = true;
                Close();
            };

            var cancelButton = new Button
            {
                Content = "❌ Cancel",
                Width = 100,
                Height = 35,
                Margin = new Thickness(8, 5, 8, 5),
                IsCancel = true,
                Background = new SolidColorBrush(Color.FromRgb(239, 68, 68)), // Red
                Foreground = new SolidColorBrush(Colors.White),
                FontWeight = FontWeights.SemiBold,
                FontSize = 14,
                BorderThickness = new Thickness(0),
                Cursor = System.Windows.Input.Cursors.Hand
            };
            cancelButton.Click += (s, e) =>
            {
                DialogResult = false;
                Close();
            };

            buttonPanel.Children.Add(okButton);
            buttonPanel.Children.Add(cancelButton);
            Grid.SetRow(buttonPanel, 2);
            mainGrid.Children.Add(buttonPanel);

            Content = mainGrid;
        }

        /// <summary>
        /// อัปเดต TextBox สำหรับระยะห่างกริดแนวตั้ง
        /// </summary>
        private void UpdateVerticalTextBoxes(StackPanel panel, List<TextBox> textBoxes, int count)
        {
            // Clear existing text boxes
            panel.Children.Clear();
            textBoxes.Clear();

            // Create new text boxes based on count
            for (int i = 0; i < count - 1; i++)
            {
                var rowPanel = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 5, 0, 5) };
                var label = new Label { Content = $"{i + 1}-{i + 2}:", Width = 40 };
                var textBox = new TextBox 
                { 
                    Text = "", 
                    Width = 140, 
                    Margin = new Thickness(8, 4, 8, 4), 
                    Name = $"VerticalTextBox{i}",
                    Tag = "โปรดกรอกข้อมูลระยะระหว่างกริด",
                    Padding = new Thickness(8, 6, 8, 6),
                    BorderBrush = new SolidColorBrush(Color.FromRgb(209, 213, 219)),
                    BorderThickness = new Thickness(1),
                    Background = new SolidColorBrush(Colors.White),
                    FontSize = 14
                };
                textBoxes.Add(textBox);
                rowPanel.Children.Add(label);
                rowPanel.Children.Add(textBox);
                panel.Children.Add(rowPanel);
            }
        }

        /// <summary>
        /// อัปเดต TextBox สำหรับระยะห่างกริดแนวนอน
        /// </summary>
        private void UpdateHorizontalTextBoxes(StackPanel panel, List<TextBox> textBoxes, int count)
        {
            // Clear existing text boxes
            panel.Children.Clear();
            textBoxes.Clear();

            // Create new text boxes based on count
            for (int i = 0; i < count - 1; i++)
            {
                var rowPanel = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 5, 0, 5) };
                var label = new Label { Content = $"{(char)('A' + i)}-{(char)('A' + i + 1)}:", Width = 40 };
                var textBox = new TextBox 
                { 
                    Text = "", 
                    Width = 140, 
                    Margin = new Thickness(8, 4, 8, 4), 
                    Name = $"HorizontalTextBox{i}",
                    Tag = "โปรดกรอกข้อมูลระยะระหว่างกริด",
                    Padding = new Thickness(8, 6, 8, 6),
                    BorderBrush = new SolidColorBrush(Color.FromRgb(209, 213, 219)),
                    BorderThickness = new Thickness(1),
                    Background = new SolidColorBrush(Colors.White),
                    FontSize = 14
                };
                textBoxes.Add(textBox);
                rowPanel.Children.Add(label);
                rowPanel.Children.Add(textBox);
                panel.Children.Add(rowPanel);
            }
        }
    }
}
