using OnePiece_Labb2.Helpers;
using OnePiece_Labb2.Model;
using OnePiece_Labb2.Services;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Windows;

namespace OnePiece_Labb2
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {

        protected override async void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var context = new OnePieceContext();
            var cardDataService = new CardDataService();
            var jsonLineReader = new JsonLineReader();

            var cardImportService = new CardImportService(
                cardDataService,
                jsonLineReader,
                context);

            var databaseInitializationService = new DatabaseInitializationService(
                cardImportService,
                context);

            try
            {
                await databaseInitializationService.InitializeAsync();

                var mainWindow = new MainWindow(cardImportService);
                MainWindow = mainWindow;
                mainWindow.Show();
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.ToString());

                MessageBox.Show(ex.Message,"Initialization Error",MessageBoxButton.OK,MessageBoxImage.Error);

                Shutdown();
            }
        }
    }

}
