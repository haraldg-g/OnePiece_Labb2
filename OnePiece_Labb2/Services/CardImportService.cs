using Microsoft.EntityFrameworkCore;
using OnePiece_Labb2.DTOs;
using OnePiece_Labb2.Helpers;
using OnePiece_Labb2.Interfaces;
using OnePiece_Labb2.Model;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Documents;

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


        public async Task ImportCardsAsync(string url) 
        {
            using var response = await _cardDataService.ImportCardDataAsync(url);
            using var stream = await response.Content.ReadAsStreamAsync();

            await foreach (CardImportDto cardDto in _jsonLineReader.ReadAsync<CardImportDto>(stream))
            {

                if (string.IsNullOrWhiteSpace(cardDto.CardNumber))
                    continue;

                var result = _onePieceContext.Cards.Include(c => c.CardColors).FirstOrDefault(e => e.ExternalID == cardDto.ExternalID);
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
                        Expansion = expansion
                    };

                    _onePieceContext.Set<Card>().Add(card);
                }

                GetOrCreateColor(cardDto, card);
            }
            await _onePieceContext.SaveChangesAsync();
        }

        public string GetExpansionCode(CardImportDto cardDto)
        {

            string[] parts = cardDto.CardNumber.Split('-');
            string expansionCode = parts[0];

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
            foreach (String colorName in cardDto.Colors)
            {
                var color = _onePieceContext.Colors.FirstOrDefault(c => c.ColorName == colorName);

                if (color == null)
                    continue;

                var colorcheck = card.CardColors.Any(cc => cc.ColorID == color.ColorID);

                if(!colorcheck)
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
        public async Task TestImport()
        {
           string url = "https://raw.githubusercontent.com/hotavocado/koala-kollect-data/main/data/cards.jsonl";

            await ImportCardsAsync(url);
        }
    }
}
