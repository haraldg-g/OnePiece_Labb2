using Microsoft.EntityFrameworkCore;
using OnePiece_Labb2.Command;
using OnePiece_Labb2.Dialogs;
using OnePiece_Labb2.Model;
using System.Collections.ObjectModel;
using System.Windows;

namespace OnePiece_Labb2.ViewModels
{
    internal class DeckBuilderViewModel : ViewModelBase
    {
        private readonly MainWindowViewModel? _mainWindowViewModel;
        private Deck? _selectedDeck;
        private string _editDecklistText = string.Empty;

        
        public RelayCommand OpenCreateDeckCommand { get; }
        public RelayCommand ImportDeckCommand { get; }
        public RelayCommand BackToDecksCommand { get; }
        public RelayCommand ExportDeckCommand { get; }
        public RelayCommand EditDeckCommand { get; }
        public RelayCommand SaveEditChangesCommand { get; }
        public RelayCommand DeleteDeckCommand { get; }
        public bool IsEditing { get; set; }
        public ObservableCollection<Deck> Decks { get; set; } = new();
        public string DeckName { get; set; } = string.Empty;
        public string DecklistText { get; set; } = string.Empty;

        public Deck? SelectedDeck
        {
            get => _selectedDeck;
            set
            {
                if(SetProperty(ref _selectedDeck, value))
                {
                    ExportDeckCommand.RaiseCanExecuteChanged();
                }
            }   
        }
        public string EditDecklistText
        {
            get => _editDecklistText;
            set => SetProperty(ref _editDecklistText, value);
        }

        public Visibility ImportViewVisibility =>
    IsEditing ? Visibility.Collapsed : Visibility.Visible;

        public Visibility EditViewVisibility =>
            IsEditing ? Visibility.Visible : Visibility.Collapsed;

        

        public DeckBuilderViewModel(MainWindowViewModel? mainWindowViewModel)
        {
            _mainWindowViewModel = mainWindowViewModel;

            _ = InitializeAsync();

            OpenCreateDeckCommand = new RelayCommand(OpenCreateDeck);
            ImportDeckCommand = new RelayCommand(ImportDeck);
            BackToDecksCommand = new RelayCommand(_ => SelectedDeck = null);
            ExportDeckCommand = new RelayCommand(ExportDeck, CanExportDeck);
            EditDeckCommand = new RelayCommand(EditDeck);
            SaveEditChangesCommand = new RelayCommand(SaveEditChanges);
            DeleteDeckCommand = new RelayCommand(DeleteDeck);
        }

        public async Task InitializeAsync()
        {
            try
            {
                await LoadDecksAsync();
            }
            catch (Exception ex)
            {
                HandleError(ex, "Failed to load deck data.");
            }
        }
        private async void DeleteDeck(object? obj)
        {
            try
            {
                if (SelectedDeck == null)
                    return;

                await using var context = new OnePieceContext();

                context.Decks.Remove(SelectedDeck);
                await context.SaveChangesAsync();

                Decks.Remove(SelectedDeck);
                SelectedDeck = null;
            }
            catch (Exception ex)
            {
                HandleError(ex, "Failed to delete deck.");
            }

        }

        private async void SaveEditChanges(object? obj)
        {
            try
            {
                await using var context = new OnePieceContext();

                DecklistText = EditDecklistText;

                var cards = ParseDecklist();

                if (!await ValidateDecklist(cards, context))
                    return;

                await UpdateDeckAsync(cards, context);
            }
            catch (Exception ex)
            {
                HandleError(ex, "Failed to update deck.");
            }
        }

        private void EditDeck(object? obj)
        {
            if (SelectedDeck == null)
                return;

            IsEditing = true;
            DeckName = SelectedDeck.DeckName;
            EditDecklistText = CreateDecklistText(SelectedDeck);
            var window = new CreateDeckDialog(this);

            window.Owner = System.Windows.Application.Current.MainWindow;
            window.ShowDialog();
        }

        private bool CanExportDeck(object? arg)
        {
            return SelectedDeck != null;
        }

        private void ExportDeck(object? obj)
        {
            try
            {
                if (SelectedDeck == null)
                    return;

                var exportText = CreateDecklistText(SelectedDeck);

                Clipboard.SetText(exportText);
                MessageBox.Show("Decklist copied to clipboard!");
            }
            catch (Exception ex)
            {
                HandleError(ex, "Failed to export deck.");
            }
        }

        private async void ImportDeck(object? obj)
        {
            try
            {
                await using var context = new OnePieceContext();

                var cards = ParseDecklist();

                if (!await ValidateDecklist(cards, context))
                    return;

                await SaveDeckAsync(cards, context);
            }
            catch (Exception ex)
            {
                HandleError(ex, "Failed to import deck.");
            }

        }
        private void OpenCreateDeck(object? obj)
        {
            IsEditing = false;
            DeckName = "";
            DecklistText = "";
            EditDecklistText = "";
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
                                            .Include(d => d.LeaderCardVersion).ThenInclude(cv => cv!.Card).ThenInclude(c => c.CardColors).ThenInclude(cc => cc.Color)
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
            if (cards.Count < 1)
            {
                MessageBox.Show("A deck must have atleast one card");
                return false;
            }

            var leader = await context.CardVersions
            .Include(cv => cv.Card)
                .ThenInclude(c => c.CardColors)
                    .ThenInclude(cc => cc.Color)
            .Include(cv => cv.Language)
            .FirstOrDefaultAsync(cv =>
                cv.Card.CardNumber == cards[0].CardNumber &&
                cv.Language.LanguageName == "English");

            if (leader == null || leader.Card.Category != "leader")
            {
                MessageBox.Show("Invalid Leader!");
                return false;
            }

            int totalCards = cards.Skip(1).Sum(c => c.Quantity);

            if (totalCards > 50)
            {
                MessageBox.Show("A deck cannot contain more than 50 cards.");
                return false;
            }

            var invalidQuantity = cards.Skip(1).Any(c => c.Quantity <= 0);

            if (invalidQuantity)
            {
                MessageBox.Show("A card must have a quantity greater than 0.");
                return false;
            }

            var moreThan4check = cards.Skip(1).GroupBy(c => c.CardNumber).Any(group => group.Sum(c => c.Quantity) > 4);

            if (moreThan4check)
            {
                MessageBox.Show("A deck cannot have more than 4 of the same card.");
                return false;
            }

            var leaderColors = leader.Card.CardColors;

            foreach (var card in cards.Skip(1))
            {
                var cardVersion = await context.CardVersions
                    .Include(cv => cv.Card)
                        .ThenInclude(c => c.CardColors)
                            .ThenInclude(cc => cc.Color)
                    .Include(cv => cv.Language)
                    .FirstOrDefaultAsync(cv =>
                        cv.Card.CardNumber == card.CardNumber &&
                        cv.Language.LanguageName == "English");

                if (cardVersion == null || cardVersion.Card.Category == "leader")
                {
                    MessageBox.Show($"Invalid card: {card.CardNumber}");
                    return false;
                }

                if (cardVersion.Card.CardColors.Any(cc =>!leaderColors.Any(lc => lc.ColorID == cc.ColorID)))
                {
                    MessageBox.Show($"A card must match one of the leader's colors. Invalid color for card: {card.CardNumber}");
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

            Deck deck = new()
            {
                DeckName = DeckName,
                LeaderCardVersion = leaderCardVersion
            };

            context.Decks.Add(deck);

            foreach (ParsedDeckCard card in cards.Skip(1))
            {
                string cardNumber = card.CardNumber;
                var quantity = card.Quantity;
                var cardVersion = await context.CardVersions.Include(cv => cv.Card).ThenInclude(c => c.CardColors).ThenInclude(cc => cc.Color).FirstOrDefaultAsync(cv => cv.Card.CardNumber == cardNumber && cv.Language.LanguageName == "English");

                DeckCard deckCard = new()
                {
                    Quantity = quantity,
                    CardVersion = cardVersion!,
                    Deck = deck
                };

                context.DeckCards.Add(deckCard);
            }

            await context.SaveChangesAsync();
            MessageBox.Show($"Import completed!", "Import result", MessageBoxButton.OK, MessageBoxImage.Information);
            Decks.Add(deck);
            SelectedDeck = deck;
        }
        private async Task UpdateDeckAsync(List<ParsedDeckCard> cards, OnePieceContext context)
        {
            string leaderCardNumber = cards[0].CardNumber;

            var leaderCardVersion = await context.CardVersions
                .Include(cv => cv.Card)
                .FirstOrDefaultAsync(cv =>
                    cv.Card.CardNumber == leaderCardNumber &&
                    cv.Language.LanguageName == "English");


            if (SelectedDeck == null)
                return;

            var deck = await context.Decks.Include(d => d.DeckCards).FirstOrDefaultAsync(d => d.DeckID == SelectedDeck.DeckID);

            if (deck == null)
                return;

            deck.DeckName = DeckName;
            deck.LeaderCardVersion = leaderCardVersion;
            context.DeckCards.RemoveRange(deck.DeckCards);


            foreach (ParsedDeckCard card in cards.Skip(1))
            {
                string cardNumber = card.CardNumber;
                var quantity = card.Quantity;
                var cardVersion = await context.CardVersions.Include(cv => cv.Card).ThenInclude(c => c.CardColors).ThenInclude(cc => cc.Color).FirstOrDefaultAsync(cv => cv.Card.CardNumber == cardNumber && cv.Language.LanguageName == "English");

                DeckCard deckCard = new()
                {
                    Quantity = quantity,
                    CardVersion = cardVersion!,
                    Deck = deck
                };

                context.DeckCards.Add(deckCard);
            }

            await context.SaveChangesAsync();
            MessageBox.Show("Deck updated successfully!", "Update result", MessageBoxButton.OK, MessageBoxImage.Information);
            int index = Decks.IndexOf(SelectedDeck);
            if (index >= 0)
                Decks[index] = deck;
            SelectedDeck = deck;
        }


        private string CreateDecklistText(Deck deck)
        {

            var exportList = new List<string>
            {
                $"1x{deck.LeaderCardVersion?.Card.CardNumber}"
            };

            foreach (var item in deck.DeckCards)
            {
                exportList.Add($"{item.Quantity}x{item.CardVersion.Card.CardNumber}");
            }

            string decklistText = string.Join(Environment.NewLine, exportList);

            return decklistText;
        }

    }
}
