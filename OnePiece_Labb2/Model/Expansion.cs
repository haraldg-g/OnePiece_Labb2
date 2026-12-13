namespace OnePiece_Labb2.Model
{
    public partial class Expansion
    {
        public int ExpansionID { get; set; }
        public string ExpansionCode { get; set; } = string.Empty;
        public string ExpansionName { get; set; } = string.Empty;

        public ICollection<Card> Cards { get; set; } = new List<Card>();
    }
}