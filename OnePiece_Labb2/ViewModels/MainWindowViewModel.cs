using Microsoft.EntityFrameworkCore;
using OnePiece_Labb2.Command;
using OnePiece_Labb2.Model;
using OnePiece_Labb2.Services;

namespace OnePiece_Labb2.ViewModels
{
    internal class MainWindowViewModel : ViewModelBase
    {
        private object? _currentView;
        private Collection? _selectedCollection;

        public CardLibraryViewModel CardLibraryViewModel { get; }
        public CollectionViewModel CollectionViewModel { get; }
        public DeckBuilderViewModel DeckBuilderViewModel { get; }
        public DeckComparisonViewModel DeckComparisonViewModel { get; }
        public RelayCommand ShowCardLibraryCommand { get; }
        public RelayCommand ShowCollectionCommand { get; }
        public RelayCommand ShowDeckBuilderCommand { get; }
        public RelayCommand ShowDeckComparisonCommand { get; }

        public object? CurrentView
        {
            get => _currentView;
            set
            {
                if (SetProperty(ref _currentView, value))
                {
                    RaisePropertyChanged();
                }
            }
        }

        public Collection? SelectedCollection
        {
            get => _selectedCollection;
            set => SetProperty(ref _selectedCollection, value);
            
        }

        public MainWindowViewModel(CardImportService cardImportService)
        {

            CardLibraryViewModel = new CardLibraryViewModel(this, cardImportService);
            CollectionViewModel = new CollectionViewModel(this);
            DeckBuilderViewModel = new DeckBuilderViewModel(this);
            DeckComparisonViewModel = new DeckComparisonViewModel(this);

            CardLibraryViewModel = new CardLibraryViewModel(this, cardImportService);
            CurrentView = CardLibraryViewModel;

            ShowCardLibraryCommand = new RelayCommand(_ => ChangeCurrentView(CardLibraryViewModel));
            ShowCollectionCommand = new RelayCommand(ShowCollection);
            ShowDeckBuilderCommand = new RelayCommand(_ => ChangeCurrentView(DeckBuilderViewModel));
            ShowDeckComparisonCommand = new RelayCommand(_ => ChangeCurrentView(DeckComparisonViewModel));
        }

        

        public void RaiseCurrentViewChanged() => RaisePropertyChanged(nameof(CurrentView));

        public void ChangeCurrentView(object? viewModel)
        {
            CurrentView = viewModel;
        }

        private async void ShowCollection(object? obj)
        {
            try
            {
                await using var context = new OnePieceContext();

                SelectedCollection = await context.Collections.FirstOrDefaultAsync();

                if (SelectedCollection == null)
                {
                    await CollectionViewModel.OpenCreateCollection();
                }
                else
                {
                    await CollectionViewModel.OpenCollectionAsync(SelectedCollection);
                }
            }
            catch (Exception ex)
            {
                HandleError(ex, "Failed to open collection.");
            }
        }
    }
}
