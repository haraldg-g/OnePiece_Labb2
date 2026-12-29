using Microsoft.EntityFrameworkCore;
using OnePiece_Labb2.Command;
using OnePiece_Labb2.Dialogs;
using OnePiece_Labb2.Model;
using System.Collections.ObjectModel;

namespace OnePiece_Labb2.ViewModels
{
    internal class CollectionViewModel : ViewModelBase
    {
        private CollectionCard? _selectedCard;
        public RelayCommand OpenCreateCollectionCommand { get; }
        public RelayCommand OpenCardInfoCollectionCommand { get; }

        private readonly MainWindowViewModel _mainWindowViewModel;

        public ObservableCollection<CollectionCard> CollectionCards { get; set; } = new();
        public ObservableCollection<Collection> Collections { get; set; } = new();
      
        public CollectionCard? SelectedCard
        {
            get => _selectedCard;
            set => SetProperty(ref _selectedCard, value);
        }

        public CollectionViewModel(MainWindowViewModel mainWindowViewModel)
        {
            _mainWindowViewModel = mainWindowViewModel;

            OpenCreateCollectionCommand = new RelayCommand(OpenCreateCollectionButton);
            OpenCardInfoCollectionCommand = new RelayCommand(OpenCardInfoCollection);
        }

        private async void OpenCardInfoCollection(object? obj)
        {
            try
            {
                if (obj is not CollectionCard selectedCard)
                    return;

                SelectedCard = selectedCard;
                var collection = SelectedCard.Collection;

                var viewModel = new CardInfoViewModel(_mainWindowViewModel, SelectedCard, collection);
                var window = new CardInfoDialog(viewModel);

                viewModel.IsCollectionView = true;

                try
                {
                    await LoadCollectionCardsAsync();
                    await _mainWindowViewModel.DeckComparisonViewModel.ComparisonCheckAsync();
                }
                catch (Exception ex)
                {
                    HandleError(ex, "Failed to update collection.");
                }

                window.Owner = System.Windows.Application.Current.MainWindow;
                window.ShowDialog();
            }
            catch (Exception ex)
            {
                HandleError(ex, "Failed to open card information.");
            }

        }

        private async void OpenCreateCollectionButton(object? obj)
        {
            await OpenCreateCollection();
        }

        public async Task OpenCollectionAsync(Collection collection)
        {
            await LoadCollectionsAsync();
            _mainWindowViewModel.SelectedCollection = Collections.FirstOrDefault(c => c.CollectionID == collection.CollectionID);
            await LoadCollectionCardsAsync();
            _mainWindowViewModel.ChangeCurrentView(_mainWindowViewModel.CollectionViewModel);
        }

        public async Task OpenCreateCollection()
        {
            try
            {
                var viewModel = new CreateCollectionViewModel(Collections);
                var window = new CreateCollectionDialog(viewModel);

                window.Owner = System.Windows.Application.Current.MainWindow;
                bool? result = window.ShowDialog();

                if (result == true && viewModel.CreatedCollection != null)
                {
                    await OpenCollectionAsync(viewModel.CreatedCollection);
                }
            }
            catch (Exception ex)
            {
                HandleError(ex, "Failed to open create collection.");
            }
        }

        public async Task LoadCollectionCardsAsync()
        {
            await using var context = new OnePieceContext();

            CollectionCards.Clear();

            var selectedCollection = _mainWindowViewModel?.SelectedCollection;

            if (selectedCollection == null)
                return;

            var collectionCards = await context.CollectionCards
                .Include(cc => cc.CardVersion)
                    .ThenInclude(cv => cv.Card)
                .Include(cc => cc.Collection)
                .Where(cc => cc.CollectionID == selectedCollection.CollectionID)
                .ToListAsync();

            foreach (var card in collectionCards)
            {
                CollectionCards.Add(card);
            }

        }

        public async Task LoadCollectionsAsync()
        {
            await using var context = new OnePieceContext();
            var collections = await context.Collections.ToListAsync();

            Collections.Clear();

            foreach (var collection in collections)
            {
                Collections.Add(collection);
            }
        }


    }
}
