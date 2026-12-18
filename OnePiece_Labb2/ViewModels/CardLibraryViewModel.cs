using Microsoft.EntityFrameworkCore;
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
        private readonly ImageCacheService _imageCacheService;


        public string SelectedLanguage { get; set; } = "English";
      
        public ObservableCollection<CardLibraryItemViewModel> Cards { get; set; } = new();


        public CardLibraryViewModel(MainWindowViewModel? mainWindowViewModel)
        {
            _mainWindowViewModel = mainWindowViewModel;
            _imageCacheService = new ImageCacheService();

            LoadCards("English");
        }

        private void LoadCards(string language)
        {
            using var db = new OnePieceContext();

            var cards = db.CardVersions
                .Where(c => c.Language.LanguageName == language)
                .Include(c => c.Card)
                .Select(c => new CardLibraryItemViewModel(_imageCacheService)
                {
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
