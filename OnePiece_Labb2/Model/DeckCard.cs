namespace OnePiece_Labb2.Model
{
    public partial class DeckCard
    {
        public int DeckID { get; set; }
        public int CardID { get; set; }
        public int Quantity { get; set; }

        public Card Card { get; set; } = null!;
        public Deck Deck { get; set; } = null!;
    }
}