using Microsoft.EntityFrameworkCore;
using OnePiece_Labb2.Command;
using OnePiece_Labb2.Dialogs;
using OnePiece_Labb2.DTOs;
using OnePiece_Labb2.Model;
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
        private readonly OnePieceContext _onePieceContext;



        public string SelectedLanguage { get; set; } = "English";
        private CardLibraryItemViewModel? _selectedCard;

        public CardLibraryItemViewModel? SelectedCard
        {
            get => _selectedCard;
            set => SetProperty(ref _selectedCard, value);
        }

        public ObservableCollection<CardLibraryItemViewModel> Cards { get; set; } = new();
        public RelayCommand OpenCardInfoCommand { get; }

        public CardLibraryViewModel(MainWindowViewModel? mainWindowViewModel, OnePieceContext onePieceContext)
        {
            _mainWindowViewModel = mainWindowViewModel;
            _onePieceContext = onePieceContext;

            LoadCards("English");

            OpenCardInfoCommand = new RelayCommand(OpenCardInfo);
        }

        private async void OpenCardInfo(object? obj)
        {
            await _mainWindowViewModel.CollectionViewModel.LoadCollectionsAsync();

            if (obj is not CardLibraryItemViewModel selectedCard)
                return;

            SelectedCard = selectedCard;

            var viewModel = new CardInfoViewModel(_mainWindowViewModel, _onePieceContext, SelectedCard, _mainWindowViewModel.CollectionViewModel.Collections);
            var window = new CardInfoDialog(viewModel);

            window.Owner = System.Windows.Application.Current.MainWindow;
            window.ShowDialog();

          
        }

        private void LoadCards(string language)
        {

            var cards = _onePieceContext.CardVersions
                .Where(c => c.Language.LanguageName == language)
                .Include(c => c.Card)
                .Select(c => new CardLibraryItemViewModel()
                {
                    CardVersion = c,
                    ExternalID = c.ExternalID,
                    CardNumber = c.Card.CardNumber,
                    Name = c.Name,
                    PictureURL = c.PictureURL,
                    Category = c.Card.Category,
                    Cost = c.Card.Cost,
                    Variant = c.Variant
                }).ToList();

            Cards.Clear();

            foreach (CardLibraryItemViewModel clivm in cards)
            {
                Cards.Add(clivm);
            }
            
        }

        private void SelectLanguage()
        {
            using var db = new OnePieceContext();

            var language = db.CardVersions.Select(cv => cv.Language).ToList();


        }

    }
}
