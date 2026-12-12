namespace OnePiece_Labb2.Model
{
    public partial class Expansion
    {
        public int ExpansionID { get; set; }
        public string ExpansionCode { get; set; }
        public string ExpansionName { get; set; }

        public ICollection<Card> Cards { get; set; }
    }
}