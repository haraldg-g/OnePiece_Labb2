namespace OnePiece_Labb2.Model
{
    public partial class Color
    {
        public int ColorID { get; set; }
        public string ColorName { get; set; } = string.Empty;

        public ICollection<CardColor> CardColors { get; set; } = new List<CardColor>();
    }
}