using OnePiece_Labb2.Command;
using OnePiece_Labb2.Model;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Windows;

namespace OnePiece_Labb2.ViewModels
{
    internal class CardInfoViewModel : ViewModelBase
    {
        private MainWindowViewModel? _mainWindowViewModel;
        private Collection? _selectedCollection;
        public event Action? CollectionUpdated;
        public bool IsCollectionView { get; set; }
        private int _quantity = 1;
        private int _currentQuantity;
        public ObservableCollection<Collection>? Collections { get; }
        public CardLibraryItemViewModel SelectedCard { get; }
        public RelayCommand? IncreaseQuantityCommand { get; set; }
        public RelayCommand? DecreaseQuantityCommand { get; set; }
        public RelayCommand? AddToCollectionCommand { get; }
        public RelayCommand? RemoveAmountCommand { get; }
        public RelayCommand? AddAmountCommand { get; }
        public RelayCommand? RemoveFromCollectionCommand { get; }

        public Visibility AddButtonVisibility =>
    IsCollectionView ? Visibility.Collapsed : Visibility.Visible;
        public Visibility RemoveButtonVisibility =>
    IsCollectionView ? Visibility.Visible : Visibility.Collapsed;

        public Visibility SelectCollectionVisibility =>
    IsCollectionView ? Visibility.Visible : Visibility.Collapsed;

        public Visibility ShowCollectionsVisibility =>
    !IsCollectionView ? Visibility.Visible : Visibility.Collapsed;

        public Collection? SelectedCollection
        {
            get => _selectedCollection;
            set
            {
                if (SetProperty(ref _selectedCollection, value))
                {
                    AddToCollectionCommand?.RaiseCanExecuteChanged();
                } 
            }
        }
        public int Quantity
        {
            get => _quantity;
            set
            {
                if (SetProperty(ref _quantity, value))
                    AddToCollectionCommand?.RaiseCanExecuteChanged();
            }
        }

        public int CurrentQuantity
        {
            get => _currentQuantity;
            set => SetProperty(ref _currentQuantity, value);
        }

        public CardInfoViewModel(MainWindowViewModel? mainWindowViewModel, CardLibraryItemViewModel selectedCard, ObservableCollection<Collection> collections)
        {
            Collections = collections;
            SelectedCard = selectedCard;
            _mainWindowViewModel = mainWindowViewModel;

            AddToCollectionCommand = new RelayCommand(AddToCollection, CanAddToCollection);

            InitializeCommands();
        }

        public CardInfoViewModel(MainWindowViewModel? mainWindowViewModel, CollectionCard selectedCard, Collection selectedCollection)
        {

            SelectedCard = new CardLibraryItemViewModel
            {
                CardVersion = selectedCard.CardVersion,
                ExternalID = selectedCard.CardVersion.ExternalID,
                CardNumber = selectedCard.CardVersion.Card.CardNumber,
                Name = selectedCard.CardVersion.Name,
                PictureURL = selectedCard.CardVersion.PictureURL,
                Category = selectedCard.CardVersion.Card.Category,
                Cost = selectedCard.CardVersion.Card.Cost,
                Variant = selectedCard.CardVersion.Variant,
                Expansion = selectedCard.CardVersion.Card.Expansion
            };

            SelectedCollection = selectedCollection;
            
            CurrentQuantity = selectedCard.Quantity;
            _mainWindowViewModel = mainWindowViewModel;

            RemoveAmountCommand = new RelayCommand(RemoveAmount);
            AddAmountCommand = new RelayCommand(AddAmount);
            RemoveFromCollectionCommand = new RelayCommand(RemoveFromCollection);

            InitializeCommands();
        }

        private async void AddToCollection(object? obj)
        {
            if (SelectedCollection == null)
                return;
            try
            {
                await using var context = new OnePieceContext();

                var existingCard = await context.CollectionCards.FirstOrDefaultAsync(cc =>
                                                                            cc.CollectionID == SelectedCollection.CollectionID &&
                                                                            cc.CardVersionID == SelectedCard.CardVersion.CardVersionID);


                if (existingCard == null)
                {
                    CollectionCard collectionCard = new()
                    {
                        CollectionID = SelectedCollection.CollectionID,
                        CardVersionID = SelectedCard.CardVersion.CardVersionID,
                        Quantity = Quantity
                    };

                    context.CollectionCards.Add(collectionCard);
                }
                else
                {
                    existingCard.Quantity += Quantity;
                }

                await context.SaveChangesAsync();

                CollectionUpdated?.Invoke();
            }
            catch (Exception ex)
            {
                HandleError(ex, "Failed to add card to collection.");
            }
        }

        private bool CanAddToCollection(object? arg)
        {
            return SelectedCollection != null && SelectedCard != null && Quantity > 0;
        }

        private async void RemoveAmount(object? obj)
        {
            if (SelectedCollection == null)
                return;
            if (SelectedCard == null)
                return;

            try
            {
                await using var context = new OnePieceContext();

                var collectionCard = await context.CollectionCards.FirstOrDefaultAsync(cc => cc.CollectionID == SelectedCollection.CollectionID && cc.CardVersionID == SelectedCard.CardVersion.CardVersionID);

                if (collectionCard == null)
                    return;

                collectionCard.Quantity -= Quantity;

                if (collectionCard.Quantity <= 0)
                {
                    context.CollectionCards.Remove(collectionCard);
                }

                await context.SaveChangesAsync();

                CollectionUpdated?.Invoke();
            }
            catch (Exception ex)
            {
                HandleError(ex, "Failed to remove card to collection.");
            }
        }

        private async void AddAmount(object? obj)
        {
            if (SelectedCollection == null)
                return;
            if (SelectedCard == null)
                return;

            try
            {
                await using var context = new OnePieceContext();

                var collectionCard = await context.CollectionCards.FirstOrDefaultAsync(cc => cc.CollectionID == SelectedCollection.CollectionID && cc.CardVersionID == SelectedCard.CardVersion.CardVersionID);

                if (collectionCard == null)
                    return;

                collectionCard.Quantity += Quantity;

                await context.SaveChangesAsync();

                CollectionUpdated?.Invoke();
            }
            catch (Exception ex)
            {
                HandleError(ex, "Failed to add card to collection.");
            }
        }

        private async void RemoveFromCollection(object? obj)
        {
            if (SelectedCollection == null)
                return;
            if (SelectedCard == null)
                return;

            try
            {
                var result = MessageBox.Show("Are you sure you want to remove this card from your collection?", "Confirm removal", MessageBoxButton.YesNo, MessageBoxImage.Warning);

                if (result != MessageBoxResult.Yes)
                    return;

                await using var context = new OnePieceContext();

                var collectionCard = await context.CollectionCards.FirstOrDefaultAsync(cc => cc.CollectionID == SelectedCollection.CollectionID && cc.CardVersionID == SelectedCard.CardVersion.CardVersionID);

                if (collectionCard == null)
                    return;

                context.CollectionCards.Remove(collectionCard);

                await context.SaveChangesAsync();

                CollectionUpdated?.Invoke();
            }
            catch (Exception ex)
            {
                HandleError(ex, "Failed to remove card to collection.");
            }
        }

        private void InitializeCommands()
        {
            IncreaseQuantityCommand = new RelayCommand(_ => Quantity++);
            DecreaseQuantityCommand = new RelayCommand(_ => { if (Quantity > 1) Quantity--; });
        }
    }
}
