using OnePiece_Labb2.Command;
using OnePiece_Labb2.Model;
using System.ComponentModel.Design;
using System.Runtime.InteropServices;

namespace OnePiece_Labb2.ViewModels
{
    internal class MainWindowViewModel : ViewModelBase
    {
        private object? _currentView;
        private readonly OnePieceContext _onePieceContext;
        private Collection? _selectedCollection;

        public CardLibraryViewModel? CardLibraryViewModel { get; }
        public CollectionViewModel? CollectionViewModel { get; }
        public DeckBuilderViewModel? DeckBuilderViewModel { get; }
        public DeckComparisonViewModel? DeckComparisonViewModel { get; }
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

        public MainWindowViewModel(OnePieceContext onePieceContext)
        {
            _onePieceContext = onePieceContext;

            CardLibraryViewModel = new CardLibraryViewModel(this, _onePieceContext);
            CollectionViewModel = new CollectionViewModel(this, _onePieceContext);
            DeckBuilderViewModel = new DeckBuilderViewModel(this);
            DeckComparisonViewModel = new DeckComparisonViewModel(this);

            CurrentView = CardLibraryViewModel;

            ShowCardLibraryCommand = new RelayCommand(_ => ChangeCurrentView(CardLibraryViewModel));
            ShowCollectionCommand = new RelayCommand(ShowCollection);
            ShowDeckBuilderCommand = new RelayCommand(_ => ChangeCurrentView(DeckBuilderViewModel));
            ShowDeckComparisonCommand = new RelayCommand(_ => ChangeCurrentView(DeckComparisonViewModel));
            //ShowSettingsCommand = new RelayCommand(_ => ChangeCurrentView(SettingsViewModel));
        }

        

        public void RaiseCurrentViewChanged() => RaisePropertyChanged(nameof(CurrentView));

        public void ChangeCurrentView(object? viewModel)
        {
            CurrentView = viewModel;
        }

        private async void ShowCollection(object? obj)
        {
            SelectedCollection = _onePieceContext.Collections.FirstOrDefault();

            if (CollectionViewModel == null)
                return;

            if (SelectedCollection == null )
            {
                await CollectionViewModel.OpenCreateCollection();
            }
            else
            {
                await CollectionViewModel.OpenCollectionAsync(SelectedCollection);
            }
        }

    }
}
