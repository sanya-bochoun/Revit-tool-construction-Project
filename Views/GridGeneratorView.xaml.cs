using System;
using System.Windows;
using RevitStructureTools.ViewModels;

namespace RevitStructureTools.Views
{
    /// <summary>
    /// Interaction logic for GridGeneratorView.xaml
    /// </summary>
    public partial class GridGeneratorView : Window
    {
        public GridGeneratorView()
        {
            // InitializeComponent จะถูกสร้างโดย XAML compiler
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}