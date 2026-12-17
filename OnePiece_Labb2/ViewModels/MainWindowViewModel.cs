using OnePiece_Labb2.Command;

namespace OnePiece_Labb2.ViewModels
{
    internal class MainWindowViewModel : ViewModelBase
    {
        private object? _currentView;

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

        public MainWindowViewModel()
        {
            CardLibraryViewModel = new CardLibraryViewModel(this);
            CollectionViewModel = new CollectionViewModel(this);
            DeckBuilderViewModel = new DeckBuilderViewModel(this);
            DeckComparisonViewModel = new DeckComparisonViewModel(this);


            CurrentView = CardLibraryViewModel;

            ShowCardLibraryCommand = new RelayCommand(_ => ChangeCurrentView(CardLibraryViewModel));
            ShowCollectionCommand = new RelayCommand(_ => ChangeCurrentView(CollectionViewModel));
            ShowDeckBuilderCommand = new RelayCommand(_ => ChangeCurrentView(DeckBuilderViewModel));
            ShowDeckComparisonCommand = new RelayCommand(_ => ChangeCurrentView(DeckComparisonViewModel));
            //ShowSettingsCommand = new RelayCommand(_ => ChangeCurrentView(SettingsViewModel));
        }



        public void RaiseCurrentViewChanged() => RaisePropertyChanged(nameof(CurrentView));

        public void ChangeCurrentView(object? viewModel)
        {
            CurrentView = viewModel;
        }

    }
}
