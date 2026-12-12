namespace OnePiece_Labb2.Model
{
    public partial class CollectionCard
    {

        public int CollectionID { get; set; }
        public int CardID { get; set; }
        public int Quantity { get; set; }

        public Collection Collection { get; set; }
        public Card Card { get; set; }

        public ICollection<Card> Cards { get; set; }

    }
}