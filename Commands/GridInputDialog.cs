using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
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
            InitializeComponent();
            GridData = new GridData();
            DataContext = this;
        }

        private void InitializeComponent()
        {
            Title = "Grid Generator - Input Parameters";
            Width = 500;
            Height = 600;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            ResizeMode = ResizeMode.CanResize;

            var mainGrid = new Grid();
            mainGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // Header
            mainGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) }); // Content
            mainGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // Buttons

            // Header
            var headerBorder = new Border
            {
                Background = System.Windows.Media.Brushes.LightBlue,
                Padding = new Thickness(15)
            };
            var headerText = new TextBlock
            {
                Text = "Grid Line Generator - Input Parameters",
                FontSize = 18,
                FontWeight = FontWeights.Bold,
                HorizontalAlignment = HorizontalAlignment.Center
            };
            headerBorder.Child = headerText;
            Grid.SetRow(headerBorder, 0);
            mainGrid.Children.Add(headerBorder);

            // Content
            var scrollViewer = new ScrollViewer
            {
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto
            };
            var contentPanel = new StackPanel { Margin = new Thickness(20, 20, 20, 20) };

            // Start Point
            var startGroup = new GroupBox
            {
                Header = "Start Point (millimeters)",
                Margin = new Thickness(0, 10, 0, 10)
            };
            var startGrid = new Grid();
            startGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            startGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            startGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            startGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            var startXLabel = new Label { Content = "Start X:" };
            var startXTextBox = new TextBox { Text = "0", Name = "StartXTextBox" };
            var startYLabel = new Label { Content = "Start Y:" };
            var startYTextBox = new TextBox { Text = "0", Name = "StartYTextBox" };

            Grid.SetRow(startXLabel, 0);
            Grid.SetColumn(startXLabel, 0);
            Grid.SetRow(startXTextBox, 0);
            Grid.SetColumn(startXTextBox, 1);
            Grid.SetRow(startYLabel, 1);
            Grid.SetColumn(startYLabel, 0);
            Grid.SetRow(startYTextBox, 1);
            Grid.SetColumn(startYTextBox, 1);

            startGrid.Children.Add(startXLabel);
            startGrid.Children.Add(startXTextBox);
            startGrid.Children.Add(startYLabel);
            startGrid.Children.Add(startYTextBox);
            startGroup.Content = startGrid;
            contentPanel.Children.Add(startGroup);

            // Vertical Distances
            var verticalGroup = new GroupBox
            {
                Header = "Vertical Grid Distances (millimeters)",
                Margin = new Thickness(0, 10, 0, 10)
            };
            var verticalPanel = new StackPanel();
            var verticalLabels = new[] { "1-2:", "2-3:", "3-4:", "4-5:" };
            var verticalTextBoxes = new TextBox[4];
            for (int i = 0; i < 4; i++)
            {
                var rowPanel = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 5, 0, 5) };
                var label = new Label { Content = verticalLabels[i], Width = 40 };
                var textBox = new TextBox { Text = "3000", Width = 80, Margin = new Thickness(5, 0, 5, 0), Name = $"VerticalTextBox{i}" };
                verticalTextBoxes[i] = textBox;
                rowPanel.Children.Add(label);
                rowPanel.Children.Add(textBox);
                verticalPanel.Children.Add(rowPanel);
            }
            verticalGroup.Content = verticalPanel;
            contentPanel.Children.Add(verticalGroup);

            // Horizontal Distances
            var horizontalGroup = new GroupBox
            {
                Header = "Horizontal Grid Distances (millimeters)",
                Margin = new Thickness(0, 10, 0, 10)
            };
            var horizontalPanel = new StackPanel();
            var horizontalLabels = new[] { "A-B:", "B-C:", "C-D:", "D-E:", "E-F:" };
            var horizontalTextBoxes = new TextBox[5];
            for (int i = 0; i < 5; i++)
            {
                var rowPanel = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 5, 0, 5) };
                var label = new Label { Content = horizontalLabels[i], Width = 40 };
                var textBox = new TextBox { Text = "3000", Width = 80, Margin = new Thickness(5, 0, 5, 0), Name = $"HorizontalTextBox{i}" };
                horizontalTextBoxes[i] = textBox;
                rowPanel.Children.Add(label);
                rowPanel.Children.Add(textBox);
                horizontalPanel.Children.Add(rowPanel);
            }
            horizontalGroup.Content = horizontalPanel;
            contentPanel.Children.Add(horizontalGroup);

            // Tag Position Settings
            var tagGroup = new GroupBox
            {
                Header = "Grid Tag Position",
                Margin = new Thickness(0, 10, 0, 10)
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
                IsChecked = true,
                Name = "VerticalTagTopRadio"
            };
            var verticalTagBottomRadio = new RadioButton
            {
                Content = "Bottom",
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
                IsChecked = true,
                Name = "HorizontalTagLeftRadio"
            };
            var horizontalTagRightRadio = new RadioButton
            {
                Content = "Right",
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
                Content = "OK",
                Width = 80,
                Height = 30,
                Margin = new Thickness(5),
                IsDefault = true
            };
            okButton.Click += (s, e) =>
            {
                // Get values from text boxes (use millimeters directly)
                if (double.TryParse(startXTextBox.Text, out double startX))
                    GridData.StartX = startX; // Use mm directly
                if (double.TryParse(startYTextBox.Text, out double startY))
                    GridData.StartY = startY; // Use mm directly

                var verticalDistances = new List<double>();
                for (int i = 0; i < 4; i++)
                {
                    if (double.TryParse(verticalTextBoxes[i].Text, out double distance))
                        verticalDistances.Add(distance); // Use mm directly
                }
                GridData.VerticalDistances = verticalDistances;

                var horizontalDistances = new List<double>();
                for (int i = 0; i < 5; i++)
                {
                    if (double.TryParse(horizontalTextBoxes[i].Text, out double distance))
                        horizontalDistances.Add(distance); // Use mm directly
                }
                GridData.HorizontalDistances = horizontalDistances;

                // Get tag positions
                IsVerticalTagTop = verticalTagTopRadio.IsChecked == true;
                IsHorizontalTagLeft = horizontalTagLeftRadio.IsChecked == true;

                DialogResult = true;
                Close();
            };

            var cancelButton = new Button
            {
                Content = "Cancel",
                Width = 80,
                Height = 30,
                Margin = new Thickness(5),
                IsCancel = true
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
    }
}
