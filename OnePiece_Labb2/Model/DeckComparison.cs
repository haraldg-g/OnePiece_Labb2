using System;
using System.Collections.Generic;
using System.Text;

namespace OnePiece_Labb2.Model
{
    internal class DeckComparison
    {
        public Deck Deck { get; set; } = null!;

        public string DeckName => Deck.DeckName;

        public int OwnedCards { get; set; }

        public int MissingCards { get; set; }

        public int TotalCards => 51;

        public double CompletionPercentage => (double)OwnedCards / TotalCards * 100;
    }
}
