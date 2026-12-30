using OnePiece_Labb2.Model;
using OnePiece_Labb2.Services;
using OnePiece_Labb2.ViewModels;
using System.Text;
using System.Windows;


namespace OnePiece_Labb2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        internal MainWindow(CardImportService cardImportService)
        {
            InitializeComponent();

            var viewModel = new MainWindowViewModel(cardImportService);
            DataContext = viewModel;
        }
    }
}