using OnePiece_Labb2.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace OnePiece_Labb2.Views
{
    /// <summary>
    /// Interaction logic for CollectionView.xaml
    /// </summary>
    public partial class CollectionView : UserControl
    {
        public CollectionView()
        {
            InitializeComponent();

        }

        private async void CollectionComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DataContext is not CollectionViewModel viewModel)
                return;

            await viewModel.LoadCollectionCardsAsync();

        }
    }
}
