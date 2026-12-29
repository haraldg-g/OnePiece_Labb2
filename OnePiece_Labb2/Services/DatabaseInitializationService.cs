using Microsoft.EntityFrameworkCore;
using OnePiece_Labb2.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace OnePiece_Labb2.Services
{
    internal class DatabaseInitializationService
    {
        private readonly OnePieceContext _onePieceContext;
        private readonly CardImportService _cardImportService;

        public DatabaseInitializationService(CardImportService cardImportService, OnePieceContext onePieceContext)
        {
            _cardImportService = cardImportService;
            _onePieceContext = onePieceContext;

        }
        public async Task InitializeAsync()
        {
            try
            {
                await _onePieceContext.Database.MigrateAsync();

                await SeedLanguagesAsync();
                await SeedColorsAsync();

                bool cardsExist = await _onePieceContext.Cards.AnyAsync();

                if (!cardsExist)
                {
                    await _cardImportService.ImportInitialDataAsync();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to initialize the database. Please check your database connection and try again.", ex);
            }
        }

        public async Task SeedColorsAsync()
        {
            string[] colors =
            {"Red", "Green", "Blue", "Purple", "Black", "Yellow"};

            foreach (string colorName in colors)
            {
                bool exists = await _onePieceContext.Colors.AnyAsync(c => c.ColorName == colorName);

                if (!exists)
                {
                    Model.Color color = new()
                    {
                        ColorName = colorName
                    };

                    _onePieceContext.Colors.Add(color);
                }
            }

            await _onePieceContext.SaveChangesAsync();
        }

        public async Task SeedLanguagesAsync()
        {
            string[] languages =
            {"English", "Japanese"};

            foreach (string languageName in languages)
            {
                bool exists = await _onePieceContext.Languages.AnyAsync(l => l.LanguageName == languageName);

                if (!exists)
                {
                    Language language = new()
                    {
                        LanguageName = languageName
                    };

                    _onePieceContext.Languages.Add(language);
                }
            }

            await _onePieceContext.SaveChangesAsync();
        }

        public async Task<bool> CollectionExistsAsync()
        {
            return await _onePieceContext.Collections.AnyAsync();
        }

    }
}
