using System;
using OnePiece_Labb2.ViewModels;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace OnePiece_Labb2.Dialogs
{
    /// <summary>
    /// Interaction logic for AddToCollectionDialog.xaml
    /// </summary>
    public partial class CardInfoDialog : Window
    {
        internal CardInfoDialog(CardInfoViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;

            viewModel.CollectionUpdated += () => DialogResult = true;
        }
    }
}
