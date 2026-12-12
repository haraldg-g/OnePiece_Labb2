namespace OnePiece_Labb2.Model
{
    public partial class Card
    {
        public int CardID { get; set; }
        public string CardNumber { get; set; }
        public int LanguageID { get; set; }
        public string Name { get; set; }
        public int Cost { get; set; }
        public int ExpansionID { get; set; }

        public Language Language { get; set; }
        public Expansion Expansion { get; set; }
        public Color Color { get; set; }
        public ICollection<CardColor> CardColors { get; set; }
        public ICollection<Deck> LeaderDecks { get; set; }
        public ICollection<CollectionCard> CollectionCards { get; set; }
        public ICollection<Deck> Decks { get; set; }
        public ICollection<DeckCard> DeckCards { get; set; }
    }
}