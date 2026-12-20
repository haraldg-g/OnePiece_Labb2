using Microsoft.EntityFrameworkCore.Metadata;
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
using System.Windows.Shapes;

namespace OnePiece_Labb2.Dialogs
{
    /// <summary>
    /// Interaction logic for CreateCollectionDialog.xaml
    /// </summary>
    public partial class CreateCollectionDialog : Window
    {
        internal CreateCollectionDialog(CreateCollectionViewModel viewModel)
        {
            InitializeComponent();

            DataContext = viewModel;

            viewModel.CollectionCreated += OnCollectionCreated;

        }
        private void OnCollectionCreated()
        {
            DialogResult = true;
        }
    }
}
