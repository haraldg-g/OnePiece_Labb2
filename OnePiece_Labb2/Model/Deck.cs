namespace OnePiece_Labb2.Model
{
    public partial class Deck
    {
        public int DeckID { get; set; }
        public string DeckName { get; set; } = string.Empty;
        public int? LeaderCardID { get; set; }
        public string? Description { get; set; } 
        public Card? LeaderCard { get; set; }

        public ICollection<DeckCard> DeckCards { get; set; } = new List<DeckCard>();
    }
}