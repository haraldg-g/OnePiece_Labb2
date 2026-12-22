using Microsoft.EntityFrameworkCore;
using OnePiece_Labb2.Command;
using OnePiece_Labb2.Dialogs;
using OnePiece_Labb2.DTOs;
using OnePiece_Labb2.Model;
using OnePiece_Labb2.Model.Filters;
using OnePiece_Labb2.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace OnePiece_Labb2.ViewModels 
{
    internal class CardLibraryViewModel : ViewModelBase
    {
        private readonly MainWindowViewModel? _mainWindowViewModel;

        private CardLibraryItemViewModel? _selectedCard;
        private ColorFilter? _selectedColorFilter;
        private Language? _selectedLanguage;

        public CardLibraryItemViewModel? SelectedCard
        {
            get => _selectedCard;
            set => SetProperty(ref _selectedCard, value);
        }
        public ColorFilter? SelectedColorFilter
        {
            get => _selectedColorFilter;
            set => SetProperty(ref _selectedColorFilter, value);
        }

        public Language? SelectedLanguage
        {
            get => _selectedLanguage;
            set => SetProperty(ref _selectedLanguage, value);
        }

        public ObservableCollection<CardLibraryItemViewModel> Cards { get; set; } = new();
        public ObservableCollection<Color> Colors { get; set; } = new();
        public ObservableCollection<ColorFilter> ColorFilters { get; set; } = new();
        public ObservableCollection<Language> Languages { get; set; } = new();

        public RelayCommand OpenCardInfoCommand { get; }

        public CardLibraryViewModel(MainWindowViewModel? mainWindowViewModel)
        {
            _mainWindowViewModel = mainWindowViewModel;

            InitializeAsync();
            
            OpenCardInfoCommand = new RelayCommand(OpenCardInfo);
        }

        public async void InitializeAsync()
        {
            await LoadLanguagesAsync();
            await LoadColorsAsync();
            await LoadCardsAsync(SelectedLanguage!);

        }

        private async void OpenCardInfo(object? obj)
        {
            await _mainWindowViewModel.CollectionViewModel.LoadCollectionsAsync();

            if (obj is not CardLibraryItemViewModel selectedCard)
                return;

            SelectedCard = selectedCard;

            var viewModel = new CardInfoViewModel(_mainWindowViewModel,  SelectedCard, _mainWindowViewModel.CollectionViewModel.Collections);
            var window = new CardInfoDialog(viewModel);

            window.Owner = System.Windows.Application.Current.MainWindow;
            window.ShowDialog();

        }

        private async Task LoadCardsAsync(Language language)
        {
            await using var context = new OnePieceContext();

            var cards = await context.CardVersions
                .Where(c => c.LanguageID == language.LanguageID)
                .Include(c => c.Card)
                .Select(c => new CardLibraryItemViewModel
                {
                    CardVersion = c,
                    ExternalID = c.ExternalID,
                    CardNumber = c.Card.CardNumber,
                    Name = c.Name,
                    PictureURL = c.PictureURL,
                    Category = c.Card.Category,
                    Cost = c.Card.Cost,
                    Variant = c.Variant
                })
                .ToListAsync();

            Cards.Clear();

            foreach (var card in cards)
                Cards.Add(card);
        }

        private async Task LoadColorsAsync()
        {
            await using var context = new OnePieceContext();

            var colors = await context.Colors.ToListAsync();

            Colors.Clear();
            ColorFilters.Clear();

            ColorFilters.Add(new ColorFilter
            {
                Name = "All colors",
                ColorID = null
            });

            foreach (var color in colors)
            {
                Colors.Add(color);

                ColorFilters.Add(new ColorFilter
                {
                    Name = color.ColorName,
                    ColorID = color.ColorID
                });
            }

            SelectedColorFilter = ColorFilters.First();
        }

        private async Task LoadLanguagesAsync()
        {
            await using var context = new OnePieceContext();

            var languages = await context.Languages.ToListAsync();

            Languages.Clear();

            foreach (var language in languages)
            {
                Languages.Add(language);
            }
            SelectedLanguage = Languages.FirstOrDefault(l => l.LanguageName == "English");
        }

        private void SelectLanguage()
        {
            using var db = new OnePieceContext();

            var language = db.CardVersions.Select(cv => cv.Language).ToList();


        }

    }
}
