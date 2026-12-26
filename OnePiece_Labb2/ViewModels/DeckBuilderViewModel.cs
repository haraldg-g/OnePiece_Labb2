using Microsoft.EntityFrameworkCore;
using OnePiece_Labb2.Command;
using OnePiece_Labb2.Dialogs;
using OnePiece_Labb2.Model;
using OnePiece_Labb2.ViewModels;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows;

namespace OnePiece_Labb2.ViewModels
{
    internal class DeckBuilderViewModel : ViewModelBase
    {
        private readonly MainWindowViewModel? _mainWindowViewModel;
        private Deck? _selectedDeck;

        public RelayCommand OpenCreateDeckCommand { get; }
        public RelayCommand ImportDeckCommand { get; }
        public RelayCommand BackToDecksCommand { get; }
        public RelayCommand ExportDeckCommand { get; }
        public ObservableCollection<Deck> Decks { get; set; } = new();
        public string DeckName { get; set; }
        public string DecklistText { get; set; }
        public event Action? DeckCreated;

        public Deck? SelectedDeck
        {
            get => _selectedDeck;
            set => SetProperty(ref _selectedDeck, value);

        }

        public DeckBuilderViewModel(MainWindowViewModel? mainWindowViewModel)
        {
            _mainWindowViewModel = mainWindowViewModel;

            _ = LoadDecksAsync();

            OpenCreateDeckCommand = new RelayCommand(OpenCreateDeck);
            ImportDeckCommand = new RelayCommand(ImportDeck);
            BackToDecksCommand = new RelayCommand(_ => SelectedDeck = null);
            ExportDeckCommand = new RelayCommand(ExportDeck);
        }

        private void ExportDeck(object? obj)
        {
            throw new NotImplementedException();
        }

        private async void ImportDeck(object? obj)
        {
            await using var context = new OnePieceContext();

            var cards = ParseDecklist();

            if (!await ValidateDecklist(cards, context))
                return;

            await SaveDeckAsync(cards, context);
        }
        private async void OpenCreateDeck(object? obj)
        {
            var window = new CreateDeckDialog(this);

            window.Owner = System.Windows.Application.Current.MainWindow;
            window.ShowDialog();


        }

        private async Task LoadDecksAsync()
        {
            await using var context = new OnePieceContext();

            Decks.Clear();

            var decks = await context.Decks.Include(d => d.DeckCards)
                                                .ThenInclude(dc => dc.CardVersion)
                                                .ThenInclude(cv => cv.Card)
                                            .Include(d => d.LeaderCardVersion).ThenInclude(cv => cv.Card).ThenInclude(c => c.CardColors).ThenInclude(cc => cc.Color)
                                                .ToListAsync();


            foreach (var deck in decks)
            {
                Decks.Add(deck);
            }
    
        }

        private List<ParsedDeckCard> ParseDecklist()
        {
            string[] lines = DecklistText.Split(
                new[] { "\r\n", "\n" },
                StringSplitOptions.RemoveEmptyEntries);

            List<ParsedDeckCard> cards = new();

            foreach (string line in lines)
            {
                string cardNumber = line.Substring(line.LastIndexOf("x") + 1);

                int quantity = int.Parse(
                    new string(line
                        .SkipWhile(c => !char.IsDigit(c))
                        .TakeWhile(c => char.IsDigit(c))
                        .ToArray()));

                cards.Add(new ParsedDeckCard
                {
                    CardNumber = cardNumber,
                    Quantity = quantity
                });
            }

            return cards;
        }

        private async Task<bool> ValidateDecklist(List<ParsedDeckCard> cards, OnePieceContext context)
        {
            var leader = await context.CardVersions
            .Include(cv => cv.Card)
            .Include(cv => cv.Language)
            .FirstOrDefaultAsync(cv =>
                cv.Card.CardNumber == cards[0].CardNumber &&
                cv.Language.LanguageName == "English");

            if (leader == null || leader.Card.Category != "leader")
            {
                MessageBox.Show("Invalid Leader!");
                return false;
            }

            foreach (var card in cards.Skip(1))
            {
                var cardVersion = await context.CardVersions
                    .Include(cv => cv.Card)
                    .FirstOrDefaultAsync(cv =>
                        cv.Card.CardNumber == card.CardNumber &&
                        cv.Language.LanguageName == "English");

                if (cardVersion == null || cardVersion.Card.Category == "leader")
                {
                    MessageBox.Show($"Invalid card: {card.CardNumber}");
                    return false;
                }
            }

            return true;
        }

        private async Task SaveDeckAsync(List<ParsedDeckCard> cards, OnePieceContext context)
        {
            string leaderCardNumber = cards[0].CardNumber;

            var leaderCardVersion = await context.CardVersions
                .Include(cv => cv.Card)
                .FirstOrDefaultAsync(cv =>
                    cv.Card.CardNumber == leaderCardNumber &&
                    cv.Language.LanguageName == "English");

            if (leaderCardVersion == null || leaderCardVersion.Card.Category != "leader")
            {
                MessageBox.Show("Invalid Leader!");
                return;
            }

            Deck deck = new()
            {
                DeckName = DeckName,
                LeaderCardVersion = leaderCardVersion
            };

            context.Decks.Add(deck);

            int failedCards = 0;
            int importedCards = 0;

            foreach (ParsedDeckCard card in cards.Skip(1))
            {
                string cardNumber = card.CardNumber;
                var quantity = card.Quantity;
                var cardVersion = await context.CardVersions.Include(cv => cv.Card).ThenInclude(c => c.CardColors).ThenInclude(cc => cc.Color).FirstOrDefaultAsync(cv => cv.Card.CardNumber == cardNumber && cv.Language.LanguageName == "English");

                if (cardVersion == null)
                {
                    failedCards++;
                    continue;
                }

                if (cardVersion.Card.Category == "Leader")
                {
                    failedCards++;
                    continue;
                }

                DeckCard deckCard = new()
                {
                    Quantity = quantity,
                    CardVersion = cardVersion,
                    Deck = deck
                };

                context.DeckCards.Add(deckCard);
                importedCards++;
            }

            await context.SaveChangesAsync();
            MessageBox.Show($"Import completed!\n\n" + $"Imported cards: {importedCards}\n" + $"Failed cards: {failedCards}", "Import result", MessageBoxButton.OK, MessageBoxImage.Information);
            Decks.Add(deck);
            SelectedDeck = deck;
        }

        

    }
}
