namespace OnePiece_Labb2.Model
{
    public partial class Deck
    {
        public int DeckID { get; set; }
        public string DeckName { get; set; } = string.Empty;
        public int? LeaderCardVersionID { get; set; }
        public string? Description { get; set; }  
        public CardVersion? LeaderCardVersion { get; set; }

        public ICollection<DeckCard> DeckCards { get; set; } = new List<DeckCard>();
    }
}