namespace OnePiece_Labb2.Model
{
    public partial class CollectionCard
    {

        public int CollectionID { get; set; }
        public int CardVersionID { get; set; }
        public int Quantity { get; set; }

        public Collection Collection { get; set; } = null!;
        public CardVersion CardVersion { get; set; } = null!;

    }
}