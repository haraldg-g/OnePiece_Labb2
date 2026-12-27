using Microsoft.EntityFrameworkCore;
using OnePiece_Labb2.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Net.Mime;
using System.Text;

namespace OnePiece_Labb2.ViewModels
{
    class DeckComparisonViewModel : ViewModelBase
    {
        private readonly MainWindowViewModel? _mainWindowViewModel;
        private Collection? _selectedCollection;
        public ObservableCollection<Deck> Decks { get; set; } = new();
        public ObservableCollection<Collection> Collections { get; set; } = new();

        public Collection? SelectedCollection
        {
            get => _selectedCollection;
            set
            {
                if (SetProperty(ref _selectedCollection, value))
                {
                    UpdateComparisonAsync();
                }
            }
        }


        public DeckComparisonViewModel(MainWindowViewModel? mainWindowViewModel)
        {
            _mainWindowViewModel = mainWindowViewModel;

            _ = LoadDataAsync();
            ComparisonCheckAsync();

        }

        private async Task LoadDataAsync()
        {
            await using var context = new OnePieceContext();

            Decks.Clear();

            var decks = await context.Decks.Include(d => d.DeckCards)
                                            .ThenInclude(dc => dc.CardVersion)
                                            .ThenInclude(cv => cv.Card)
                                           .ToListAsync();

            Collections.Clear();

            var collections = await context.Collections.ToListAsync();

            foreach (var deck in decks)
            {
                Decks.Add(deck);
            }

            foreach (var collection in collections)
            {
                Collections.Add(collection);
            }
        }
        private async void ComparisonCheckAsync()
        {
            await using var context = new OnePieceContext();

            var collectionCards = await context.CollectionCards.Include(cc => cc.CardVersion)
                                                                .ThenInclude(cv => cv.Card)
                                                               .Where(cc => cc.CollectionID == SelectedCollection.CollectionID).ToListAsync();

            

            foreach (Deck deck in Decks)
            {
                DeckComparison deckComparison = new();
                var deckCards = deck.DeckCards;

                foreach (var card in deckCards)
                {
                    var collectionCard = collectionCards.FirstOrDefault(cc => cc.CardVersion.Card.CardNumber == card.CardVersion.Card.CardNumber);

                    if (collectionCard != null)
                    {
                        int owned = collectionCard.Quantity;
                        deckComparison.OwnedCards += owned;
                    }
                    
                    int notOwned = card.Quantity;
                    deckComparison.MissingCards += notOwned;
                }
            }

        }


        private async void UpdateComparisonAsync()
        {
            await using var context = new OnePieceContext();


        }
    }
}
