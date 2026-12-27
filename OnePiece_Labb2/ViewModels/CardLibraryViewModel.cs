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
using System.Diagnostics;
using System.Text;

namespace OnePiece_Labb2.ViewModels 
{
    internal class CardLibraryViewModel : ViewModelBase
    {
        private readonly MainWindowViewModel? _mainWindowViewModel;
        private string _searchText = string.Empty;
        private bool _isInitialized;
        private int _resultCount;
        private CardLibraryItemViewModel? _selectedCard;
        private ColorFilter? _selectedColorFilter;
        private ExpansionFilter? _selectedExpansionFilter;
        private CategoryFilter _selectedCategoryFilter;
        private Language? _selectedLanguage;

        public int ResultCount
        {
            get => _resultCount;
            set => SetProperty(ref _resultCount, value);
        }
        public CardLibraryItemViewModel? SelectedCard
        {
            get => _selectedCard;
            set => SetProperty(ref _selectedCard, value);
        }
        public ColorFilter? SelectedColorFilter
        {
            get => _selectedColorFilter;
            set
            {
                if (SetProperty(ref _selectedColorFilter, value))
                {
                    FilterCards();
                }
            }
        }

        public ExpansionFilter? SelectedExpansionFilter
        {
            get => _selectedExpansionFilter;
            set
            {
                if (SetProperty(ref _selectedExpansionFilter, value))
                {
                    FilterCards();
                }
            }
        }
        public CategoryFilter SelectedCategoryFilter
        {
            get => _selectedCategoryFilter;
            set
            {
                if (SetProperty(ref _selectedCategoryFilter, value) && _isInitialized)
                {
                    ChangeLanguage();
                }
            }
        }

        public Language? SelectedLanguage
        {
            get => _selectedLanguage;
            set
            {
                if (SetProperty(ref _selectedLanguage, value))
                {
                    ChangeLanguage();
                }
            }
        }
        public string SearchText
        {
            get => _searchText;
            set => SetProperty(ref _searchText, value);
        }

        public ObservableCollection<CardLibraryItemViewModel> Cards { get; set; } = new();
        public ObservableCollection<CardLibraryItemViewModel> FilteredCards { get; set; } = new();
        public ObservableCollection<CardLibraryItemViewModel> CardColors { get; set; } = new();
        public ObservableCollection<Color> Colors { get; set; } = new();
        public ObservableCollection<ColorFilter> ColorFilters { get; set; } = new();
        public ObservableCollection<Expansion> Expansions { get; set; } = new();
        public ObservableCollection<ExpansionFilter> ExpansionFilters { get; set; } = new();
        public ObservableCollection<CategoryFilter> CategoryFilters { get; set; } = new();
        public ObservableCollection<Language> Languages { get; set; } = new();

        public RelayCommand OpenCardInfoCommand { get; }
        public RelayCommand SearchTextCommand { get; }

        public CardLibraryViewModel(MainWindowViewModel? mainWindowViewModel)
        {
            _mainWindowViewModel = mainWindowViewModel;

            InitializeAsync();
            
            OpenCardInfoCommand = new RelayCommand(OpenCardInfo);
            SearchTextCommand = new RelayCommand(SearchTextMethod);
        }

        private void SearchTextMethod(object? obj)
        {
            FilterCards();
        }

        public async void InitializeAsync()
        {
            var sw = Stopwatch.StartNew();

            await LoadLanguagesAsync();
            Debug.WriteLine($"Languages: {sw.ElapsedMilliseconds} ms");

            sw.Restart();
            await LoadColorsAsync();
            Debug.WriteLine($"Colors: {sw.ElapsedMilliseconds} ms");

            sw.Restart();
            await LoadExpansionsAsync();
            Debug.WriteLine($"Expansions: {sw.ElapsedMilliseconds} ms");

            sw.Restart();
            await LoadCategoriesAsync();
            Debug.WriteLine($"Categories: {sw.ElapsedMilliseconds} ms");

            sw.Restart();
            SelectedLanguage = Languages.FirstOrDefault(l => l.LanguageName == "English");

            await LoadCardsAsync(SelectedLanguage!);
            Debug.WriteLine($"Cards: {sw.ElapsedMilliseconds} ms");

            sw.Restart();
            FilterCards();
            Debug.WriteLine($"Filter: {sw.ElapsedMilliseconds} ms");

            _isInitialized = true;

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
                .ThenInclude(c => c.CardColors)
                .Select(c => new CardLibraryItemViewModel
                {
                    CardVersion = c,
                    ExternalID = c.ExternalID,
                    CardNumber = c.Card.CardNumber,
                    Name = c.Name,
                    PictureURL = c.PictureURL,
                    Category = c.Card.Category,
                    Cost = c.Card.Cost,
                    Variant = c.Variant,
                    Expansion = c.Card.Expansion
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

        private async Task LoadExpansionsAsync()
        {
            await using var context = new OnePieceContext();

            var expansions = await context.Expansions.ToListAsync();

            Expansions.Clear();
            ExpansionFilters.Clear();

            ExpansionFilters.Add(new ExpansionFilter
            {
                Name = "All expansions",
                ExpansionID = null
            });

            foreach (var expansion in expansions)
            {
                Expansions.Add(expansion);

                ExpansionFilters.Add(new ExpansionFilter
                {
                    Name = expansion.ExpansionCode,
                    ExpansionID = expansion.ExpansionID
                });
            }

            SelectedExpansionFilter = ExpansionFilters.First();
        }
        private async Task LoadCategoriesAsync()
        {
            await using var context = new OnePieceContext();

            var categories = await context.Cards.Select(c => c.Category).Distinct().ToListAsync();

            CategoryFilters.Clear();

            CategoryFilters.Add(new CategoryFilter
            {
                Name = "All categories",
            });

            foreach (var category in categories)
            {
                CategoryFilters.Add(new CategoryFilter
                {
                    Name = category,
                });

            }

            SelectedCategoryFilter = CategoryFilters.First();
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
        private void FilterCards()
        {
            var filtered = Cards.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                filtered = filtered.Where(c =>
                            c.Name.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                            c.CardNumber.Contains(SearchText, StringComparison.OrdinalIgnoreCase));
            }

            if (SelectedColorFilter?.ColorID != null)
            {
                filtered = filtered.Where(c => c.CardVersion.Card.CardColors.Any(cc => cc.ColorID == SelectedColorFilter.ColorID));
            }

            if (SelectedExpansionFilter?.ExpansionID != null)
            {
                filtered = filtered.Where(c => c.CardVersion.Card.Expansion.ExpansionID == SelectedExpansionFilter.ExpansionID);
            }

            if (SelectedCategoryFilter?.Name != "All categories")
            {
                filtered = filtered.Where(c => c.CardVersion.Card.Category == SelectedCategoryFilter?.Name);
            }

            FilteredCards.Clear();

            foreach (var card in filtered)
            {
                FilteredCards.Add(card);
            }

            ResultCount = FilteredCards.Count();
        }
              
        private async void ChangeLanguage()
        {
            if (SelectedLanguage == null)
                return;

            await LoadCardsAsync(SelectedLanguage);
            FilterCards();
        }
    }
}  

