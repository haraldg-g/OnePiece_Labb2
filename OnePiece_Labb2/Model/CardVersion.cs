using System;
using System.Collections.Generic;
using System.Text;

namespace OnePiece_Labb2.Model
{
    public partial class CardVersion
    {
        public int CardVersionID { get; set; }
        public int DesignID { get; set; }
        public int LanguageID { get; set; }
        public string Name { get; set; } = string.Empty;
        public string PictureURL { get; set; } = string.Empty;


        public Design Design { get; set; } = null!;
        public Language Language { get; set; } = null!;

        public ICollection<DeckCard> DeckCards { get; set; } = new List<DeckCard>();
        public ICollection<CollectionCard> CollectionCards { get; set; } = new List<CollectionCard>();
        public ICollection<Deck> LeaderDecks { get; set; } = new List<Deck>();
    }
}
