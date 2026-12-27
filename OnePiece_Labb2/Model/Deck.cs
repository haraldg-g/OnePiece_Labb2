using System.ComponentModel.DataAnnotations.Schema;

namespace OnePiece_Labb2.Model
{
    public partial class Deck
    {
        public int DeckID { get; set; }
        public string DeckName { get; set; } = string.Empty;
        public int? LeaderCardVersionID { get; set; }
        public string? Description { get; set; }
        public CardVersion? LeaderCardVersion { get; set; }

        [NotMapped]
        public int TotalCards => DeckCards.Sum(dc => dc.Quantity) + 1;
        [NotMapped]
        public int CharacterCount => DeckCards.Where(dc => dc.CardVersion.Card.Category == "character").Sum(dc => dc.Quantity);

        [NotMapped]
        public int EventCount => DeckCards.Where(dc => dc.CardVersion.Card.Category == "event").Sum(dc => dc.Quantity);
        [NotMapped]
        public int StageCount => DeckCards.Where(dc => dc.CardVersion.Card.Category == "stage").Sum(dc => dc.Quantity);
        [NotMapped]
        public string LeaderColors => LeaderCardVersion == null ? string.Empty : string.Join(" / ", LeaderCardVersion.Card.CardColors.Select(cc => cc.Color.ColorName));

        public ICollection<DeckCard> DeckCards { get; set; } = new List<DeckCard>();
    }
}