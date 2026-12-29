using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace OnePiece_Labb2.Model
{
    internal class DeckComparison
    {
        public Deck Deck { get; set; } = null!;

        public string DeckName => Deck.DeckName;

        public int OwnedCards { get; set; }

        public int MissingCards { get; set; }

        [NotMapped]
        public int TotalCards => Deck.TotalCards;

        [NotMapped]
        public string CardProgress => $"{OwnedCards}/{TotalCards}";

        public double CompletionPercentage => TotalCards > 0 ? (double)OwnedCards / TotalCards * 100 : 0;


        public ObservableCollection<CardComparison> CardComparisons { get; set; } = new();
    }
}
