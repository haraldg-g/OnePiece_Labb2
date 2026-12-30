using Microsoft.EntityFrameworkCore;
using OnePiece_Labb2.DTOs;
using OnePiece_Labb2.Helpers;
using OnePiece_Labb2.Model;
using System.Net.Http;


namespace OnePiece_Labb2.Services
{
    internal class CardImportService
    {
        private readonly CardDataService _cardDataService;
        private readonly JsonLineReader _jsonLineReader;
        private readonly OnePieceContext _onePieceContext;

        public CardImportService(CardDataService cardDataService, JsonLineReader jsonLineReader, OnePieceContext onePieceContext)
        {
            _cardDataService = cardDataService;
            _jsonLineReader = jsonLineReader;
            _onePieceContext = onePieceContext;

        }

        public async Task ImportCardVersionsAsync()
        {
            await ImportCardVersionsFromSiteAsync("en");
            await ImportCardVersionsFromSiteAsync("jp");
        }

        public async Task ImportCardObservationsAsync()
        {
            await ImportCardObservationsFromSiteAsync("en");
            await ImportCardObservationsFromSiteAsync("jp");
        }

        public async Task ImportCardObservationsFromSiteAsync(string language)
        {
            try
            {
                string url = $"https://raw.githubusercontent.com/hotavocado/koala-kollect-data/main/data/card_observations/{language}.jsonl";
                using var response = await _cardDataService.ImportCardDataAsync(url);
                using var stream = await response.Content.ReadAsStreamAsync();

                string languageName = language switch
                {
                    "en" => "English",
                    "jp" => "Japanese",
                    _ => throw new ArgumentException("Unsupported language")
                };

                await foreach (CardObservationImportDto cardObservationDto in _jsonLineReader.ReadAsync<CardObservationImportDto>(stream))
                {
                    var result = await _onePieceContext.Cards.FirstOrDefaultAsync(e => e.ExternalID == cardObservationDto.CardExternalID);

                    if (result == null)
                        continue;

                    var cardVersions = await _onePieceContext.CardVersions.Where(c => c.CardID == result.CardID &&
                    languageName == c.Language.LanguageName).ToListAsync();

                    if (cardVersions.Count == 0)
                        continue;

                    foreach (CardVersion cv in cardVersions)
                    {
                        cv.Name = cardObservationDto.Name;
                    }

                }
                await _onePieceContext.SaveChangesAsync();
            }
            catch (HttpRequestException ex)
            {
                throw new Exception("Failed to retrieve card data. Please check your internet connection.", ex);
            }
            catch (TaskCanceledException ex)
            {
                throw new Exception("The import timed out and was cancelled.", ex);
            }
            catch (System.Text.Json.JsonException ex)
            {
                throw new Exception("Failed to read card data. The data format may be invalid.", ex);
            }
            catch (DbUpdateException ex)
            {
                throw new Exception("Failed to save card data to the database.", ex);
            }
        }
        public async Task ImportCardVersionsFromSiteAsync(string language)
        {
            try
            {
                string url = $"https://raw.githubusercontent.com/hotavocado/koala-kollect-data/main/data/printings/{language}.jsonl";
                using var response = await _cardDataService.ImportCardDataAsync(url);
                using var stream = await response.Content.ReadAsStreamAsync();

                string languageName = language switch
                {
                    "en" => "English",
                    "jp" => "Japanese",
                    _ => throw new ArgumentException("Unsupported language")
                };

                var languageEntity = await _onePieceContext.Languages.FirstOrDefaultAsync(l => l.LanguageName == languageName);

                if (languageEntity == null)
                    throw new InvalidOperationException("Language not found in database.");

                await foreach (CardversionDto cardVersionDto in _jsonLineReader.ReadAsync<CardversionDto>(stream))
                {
                    var result = await _onePieceContext.Cards.FirstOrDefaultAsync(e => e.ExternalID == cardVersionDto.CardExternalID);

                    if (result == null)
                        continue;

                    var cardVersionCheck = await _onePieceContext.CardVersions.FirstOrDefaultAsync(d => d.ExternalID == cardVersionDto.ExternalID);

                    if (cardVersionCheck == null)
                    {
                        cardVersionCheck = new CardVersion
                        {
                            ExternalID = cardVersionDto.ExternalID
                        };

                        _onePieceContext.CardVersions.Add(cardVersionCheck);
                    }

                    cardVersionCheck.PictureURL = cardVersionDto.PictureUrl;
                    cardVersionCheck.Variant = cardVersionDto.Variant;
                    cardVersionCheck.Language = languageEntity;
                    cardVersionCheck.Card = result;

                }
                await _onePieceContext.SaveChangesAsync();
            }
            catch (HttpRequestException ex)
            {
                throw new Exception("Failed to retrieve card data. Please check your internet connection.", ex);
            }
            catch (TaskCanceledException ex)
            {
                throw new Exception("The import timed out and was cancelled.", ex);
            }
            catch (System.Text.Json.JsonException ex)
            {
                throw new Exception("Failed to read card data. The data format may be invalid.", ex);
            }
            catch (DbUpdateException ex)
            {
                throw new Exception("Failed to save card data to the database.", ex);
            }
        }

        public async Task ImportCardsAsync()
        {
            try
            {
                string url = "https://raw.githubusercontent.com/hotavocado/koala-kollect-data/main/data/cards.jsonl";

                using var response = await _cardDataService.ImportCardDataAsync(url);
                using var stream = await response.Content.ReadAsStreamAsync();

                await foreach (CardImportDto cardDto in _jsonLineReader.ReadAsync<CardImportDto>(stream))
                {
                    if (string.IsNullOrWhiteSpace(cardDto.CardNumber))
                        continue;

                    var result = _onePieceContext.Cards
                        .Include(c => c.CardColors)
                        .FirstOrDefault(e => e.ExternalID == cardDto.ExternalID);

                    Expansion expansion = await GetOrCreateExpansionAsync(cardDto);
                    Card card = new();

                    if (result != null)
                    {
                        _onePieceContext.Entry(result).CurrentValues.SetValues(cardDto);
                        result.Expansion = expansion;
                        card = result;
                    }
                    else
                    {
                        card = new Card
                        {
                            ExternalID = cardDto.ExternalID,
                            CardNumber = cardDto.CardNumber,
                            Cost = cardDto.Cost,
                            Category = cardDto.Category,
                            Expansion = expansion
                        };

                        _onePieceContext.Set<Card>().Add(card);
                    }

                    GetOrCreateColor(cardDto, card);
                }

                await _onePieceContext.SaveChangesAsync();
            }
            catch (HttpRequestException ex)
            {
                throw new Exception("Failed to retrieve card data. Please check your internet connection.", ex);
            }
            catch (TaskCanceledException ex)
            {
                throw new Exception("The import timed out and was cancelled.", ex);
            }
            catch (System.Text.Json.JsonException ex)
            {
                throw new Exception("Failed to read card data. The data format may be invalid.", ex);
            }
            catch (DbUpdateException ex)
            {
                throw new Exception("Failed to save card data to the database.", ex);
            }
        }


        public string GetExpansionCode(CardImportDto cardDto)
        {

            string[] parts = cardDto.CardNumber.Split('-');
            string expansionCode = parts[0];

            if (string.IsNullOrWhiteSpace(expansionCode))
                throw new InvalidOperationException("Invalid expansion code.");

            return expansionCode;
        }

        public async Task<Expansion> GetOrCreateExpansionAsync(CardImportDto cardDto)
        {
            var expansionCode = GetExpansionCode(cardDto);
            var expansion = _onePieceContext.Expansions.Local.FirstOrDefault(e => e.ExpansionCode == expansionCode);
            expansion ??= await _onePieceContext.Expansions.FirstOrDefaultAsync(e => e.ExpansionCode == expansionCode);

            if (expansion != null)
                return expansion;

                Expansion newExpansion = new()
                {
                    ExpansionCode = expansionCode,
                };

            _onePieceContext.Expansions.Add(newExpansion);

            return newExpansion;
        }

        public void GetOrCreateColor(CardImportDto cardDto, Card card)
        {
            if (cardDto.Colors == null)
                throw new InvalidOperationException("Card colors are missing.");

            foreach (String colorName in cardDto.Colors)
            {
                var color = _onePieceContext.Colors.FirstOrDefault(c => c.ColorName == colorName);

                if (color == null)
                    continue;

                var colorcheck = card.CardColors.Any(cc => cc.ColorID == color.ColorID);

                if (!colorcheck)
                {
                    CardColor cardColor = new()
                    {
                        Card = card,
                        Color = color
                    };
                    card.CardColors.Add(cardColor);
                }
            }

        }
        public async Task ImportInitialDataAsync()
        {
            await ImportCardsAsync();
            await ImportCardVersionsAsync();
            await ImportCardObservationsAsync();
        }
    }
}
