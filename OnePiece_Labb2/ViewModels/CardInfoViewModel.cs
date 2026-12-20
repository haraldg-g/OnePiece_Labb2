using OnePiece_Labb2.Command;
using OnePiece_Labb2.Model;
using Microsoft.EntityFrameworkCore;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows;

namespace OnePiece_Labb2.ViewModels
{
    internal class CardInfoViewModel : ViewModelBase
    {
        private MainWindowViewModel? _mainWindowViewModel;
        private OnePieceContext _onePieceContext;
        private Collection? _selectedCollection;
        public event Action? CollectionUpdated;

        private int _quantity = 1;

        public ObservableCollection<Collection> Collections { get; }
        public CardLibraryItemViewModel SelectedCard { get; }
        public RelayCommand IncreaseQuantityCommand { get; }
        public RelayCommand DecreaseQuantityCommand { get; }
        public RelayCommand AddToCollectionCommand { get; }
        

        public Collection? SelectedCollection
        {
            get => _selectedCollection;
            set
            {
                if (SetProperty(ref _selectedCollection, value))
                    AddToCollectionCommand.RaiseCanExecuteChanged();
            }
        }
        public int Quantity
        {
            get => _quantity;
            set => SetProperty(ref _quantity, value);
        }

        

        public CardInfoViewModel(MainWindowViewModel? mainWindowViewModel, OnePieceContext onePeiceContext, CardLibraryItemViewModel selectedCard, ObservableCollection<Collection> collections)
        {
            Collections = collections;
            SelectedCard = selectedCard;
            _mainWindowViewModel = mainWindowViewModel;
            _onePieceContext = onePeiceContext;

            IncreaseQuantityCommand = new RelayCommand(_ => Quantity++);
            DecreaseQuantityCommand = new RelayCommand(_ =>{if (Quantity > 1) Quantity--;});
            AddToCollectionCommand = new RelayCommand(AddToCollection, CanAddToCollection);
        }

        private async void AddToCollection(object? obj)
        {
            if (SelectedCollection == null)
                return;

            var existingCard = await _onePieceContext.CollectionCards.FirstOrDefaultAsync(cc =>
        cc.CollectionID == SelectedCollection.CollectionID &&
        cc.CardVersionID == SelectedCard.CardVersion.CardVersionID);


            if (existingCard == null)
            {
                CollectionCard collectionCard = new()
                {
                    CollectionID = SelectedCollection.CollectionID,
                    CardVersion = SelectedCard.CardVersion,
                    Quantity = Quantity
                };

                _onePieceContext.CollectionCards.Add(collectionCard);
            }
            else
            {
                existingCard.Quantity += Quantity;
            }

            await _onePieceContext.SaveChangesAsync();

            CollectionUpdated?.Invoke();


        }
        private bool CanAddToCollection(object? arg)
        {
            return SelectedCollection != null && SelectedCard != null && Quantity > 0;
        }
    }
}
