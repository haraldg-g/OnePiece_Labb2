namespace OnePiece_Labb2.Model
{
    public partial class Card
    {
        public int CardID { get; set; }
        public string CardNumber { get; set; } = string.Empty;
        public int Cost { get; set; }
        public int ExpansionID { get; set; }

        public Expansion Expansion { get; set; } = null!;

        public ICollection<CardColor> CardColors { get; set; } = new List<CardColor>();
        public ICollection<Design> Designs { get; set; } = new List<Design>();
    }
}