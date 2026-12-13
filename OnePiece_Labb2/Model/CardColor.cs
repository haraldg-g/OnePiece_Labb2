using System.Windows.Media;

namespace OnePiece_Labb2.Model
{
    public partial class CardColor
    {

        public int CardID { get; set; }
        public int ColorID { get; set; }

        public Card Card { get; set; } = null!;
        public Color Color { get; set; } = null!;
    }
}