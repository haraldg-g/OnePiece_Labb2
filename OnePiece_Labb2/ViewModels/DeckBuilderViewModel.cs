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
        }

        private async void ImportDeck(object? obj)
        {
            await using var context = new OnePieceContext();

            string[] cards = DecklistText.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);

            Deck deck = new()
            {
                DeckName = DeckName,
            };

            context.Decks.Add(deck);

            int failedCards = 0;
            int importedCards = 0;

            foreach (string card in cards)
            {
                string cardNumber = card.Substring(card.LastIndexOf("x") + 1);
                var quantity = Int32.Parse(new string(card.SkipWhile(c => !char.IsDigit(c)).TakeWhile(c => char.IsDigit(c)).ToArray()));
                var cardVersion = await context.CardVersions.Include(cv => cv.Card).FirstOrDefaultAsync(cv => cv.Card.CardNumber == cardNumber && cv.Language.LanguageName == "English");

                if (cardVersion == null)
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

            var decks = await context.Decks.ToListAsync();

            foreach (var deck in decks)
            {
                Decks.Add(deck);
            }
        }
    }
}
