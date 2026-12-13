namespace OnePiece_Labb2.Model
{
    public partial class Card
    {
        public int CardID { get; set; }
        public string CardNumber { get; set; } = string.Empty;
        public int LanguageID { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Cost { get; set; }
        public int ExpansionID { get; set; }

        public Language Language { get; set; } = null!;
        public Expansion Expansion { get; set; } = null!;

        public ICollection<CardColor> CardColors { get; set; } = new List<CardColor>();
        public ICollection<Deck> LeaderDecks { get; set; } = new List<Deck>();
        public ICollection<CollectionCard> CollectionCards { get; set; } = new List<CollectionCard>();
        public ICollection<DeckCard> DeckCards { get; set; } = new List<DeckCard>();
    }
}