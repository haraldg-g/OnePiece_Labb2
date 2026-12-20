using OnePiece_Labb2.Model;
using OnePiece_Labb2.Services;
using OnePiece_Labb2.ViewModels;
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

namespace OnePiece_Labb2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            var context = new OnePieceContext();
            var viewModel = new MainWindowViewModel(context);
            DataContext = viewModel;
        }
    }
}