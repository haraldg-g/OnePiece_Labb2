namespace OnePiece_Labb2.Model
{
    public partial class Collection
    {
        public int CollectionID { get; set; }
        public string CollectionName { get; set; } = string.Empty;

        public ICollection<CollectionCard> CollectionCards { get; set; } = new List<CollectionCard>();
    }
}