using OnePiece_Labb2.Interfaces;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace OnePiece_Labb2.Model
{
    public partial class CardVersion : IImportable
    {
        public int CardVersionID { get; set; }
        public int LanguageID { get; set; }
        public string Name { get; set; } = string.Empty;
        public string PictureURL { get; set; } = string.Empty;
        public string Variant { get; set; } = string.Empty;
        public string ExternalID { get; set; } = string.Empty;
        public int CardID { get; set; } 

        public Language Language { get; set; } = null!;
        public Card Card { get; set; } = null!;

        public ICollection<DeckCard> DeckCards { get; set; } = new List<DeckCard>();
        public ICollection<CollectionCard> CollectionCards { get; set; } = new List<CollectionCard>();
        public ICollection<Deck> LeaderDecks { get; set; } = new List<Deck>();

        public string DisplayVariant => Variant switch
        {
            "base" => "Base Card",
            "parallel" => "Alternate Art",
            "reprint" => "Reprint",
            _ => Variant
        };
    }
}
