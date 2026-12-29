using Microsoft.EntityFrameworkCore;
using OnePiece_Labb2.Command;
using OnePiece_Labb2.Dialogs;
using OnePiece_Labb2.Model;
using System.Collections.ObjectModel;

namespace OnePiece_Labb2.ViewModels
{
    class DeckComparisonViewModel : ViewModelBase
    {
        private readonly MainWindowViewModel? _mainWindowViewModel;
        private Collection? _selectedCollection;
        public ObservableCollection<Deck> Decks { get; set; } = new();
        public ObservableCollection<Collection> Collections { get; set; } = new();
        public ObservableCollection<DeckComparison> DeckComparisons { get; set; } = new();
        public DeckComparison? SelectedDeckComparison { get; set; }
        public string BestDeckSummary => DeckComparisons.OrderBy(d => d.MissingCards).FirstOrDefault() is DeckComparison best ? $"{best.DeckName} ({best.MissingCards} cards)" : "No decks available";

        public Collection? SelectedCollection
        {
            get => _selectedCollection;
            set
            {
                if (SetProperty(ref _selectedCollection, value))
                {
                    _ = ComparisonCheckAsync();
                }
            }
        }

        public RelayCommand OpenDeckComparisonDetailsDialog { get; }

        public DeckComparisonViewModel(MainWindowViewModel? mainWindowViewModel)
        {
            _mainWindowViewModel = mainWindowViewModel;

            _ = InitializeAsync();

            OpenDeckComparisonDetailsDialog = new RelayCommand(OpenDeckComparisonDetails);
        }

        public async Task InitializeAsync()
        {
            try
            {
                await LoadDataAsync();
            }
            catch (Exception ex)
            {
                HandleError(ex, "Failed to load deck comparison data.");
            }
        }

        private void OpenDeckComparisonDetails(object? obj)
        {
            if (obj is not DeckComparison comparison)
                return;

            SelectedDeckComparison = comparison;

            var window = new DeckComparisonDetailsDialog(this);

            window.Owner = System.Windows.Application.Current.MainWindow;
            window.ShowDialog();
        }

        private async Task LoadDataAsync()
        {
            await using var context = new OnePieceContext();

            Decks.Clear();

            var decks = await context.Decks.Include(d => d.DeckCards)
                                            .ThenInclude(dc => dc.CardVersion)
                                            .ThenInclude(cv => cv.Card)
                                           .Include(d => d.LeaderCardVersion)
                                            .ThenInclude(cv => cv!.Card)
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

            SelectedCollection = Collections.FirstOrDefault();
        }
        public async Task ComparisonCheckAsync()
        {
            try
            {
                if (SelectedCollection == null)
                    return;

                DeckComparisons.Clear();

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
                        var quantityOwned = collectionCards.Where(cc => cc.CardVersion.Card.CardNumber == card.CardVersion.Card.CardNumber).Sum(cc => cc.Quantity);
                        var deckQuantity = card.Quantity;

                        deckComparison.OwnedCards += Math.Min(quantityOwned, deckQuantity);

                        var cardComparison = new CardComparison
                        {
                            CardVersion = card.CardVersion,
                            OwnedQuantity = Math.Min(quantityOwned, deckQuantity),
                            RequiredQuantity = deckQuantity
                        };

                        if (cardComparison.MissingQuantity > 0)
                        {
                            deckComparison.MissingCards += cardComparison.MissingQuantity;
                            deckComparison.CardComparisons.Add(cardComparison);
                        }
                    }

                    if (deck.LeaderCardVersion != null)
                    {
                        var leaderQuantityOwned = collectionCards
                            .Where(cc => cc.CardVersion.Card.CardNumber == deck.LeaderCardVersion.Card.CardNumber)
                            .Sum(cc => cc.Quantity);

                        if (leaderQuantityOwned >= 1)
                        {
                            deckComparison.OwnedCards += 1;
                        }
                        else
                        {
                            deckComparison.MissingCards += 1;

                            var leaderComparison = new CardComparison
                            {
                                CardVersion = deck.LeaderCardVersion,
                                OwnedQuantity = 0,
                                RequiredQuantity = 1
                            };

                            deckComparison.CardComparisons.Add(leaderComparison);
                        }
                    }

                    deckComparison.Deck = deck;
                    DeckComparisons.Add(deckComparison);
                }
                RaisePropertyChanged(nameof(BestDeckSummary));
            }
            catch (Exception ex)
            {
                HandleError(ex, "Failed to compare decks with collection.");
            }

        }
    }
}
