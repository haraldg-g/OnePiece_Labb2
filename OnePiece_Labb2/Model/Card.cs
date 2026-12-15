using OnePiece_Labb2.Interfaces;

namespace OnePiece_Labb2.Model
{
    public partial class Card : IImportable
    {
        public int CardID { get; set; }
        public string CardNumber { get; set; } = string.Empty;
        public int Cost { get; set; }
        public int ExpansionID { get; set; }
        public string ExternalID { get; set; } = string.Empty;

        public Expansion Expansion { get; set; } = null!;

        public ICollection<CardColor> CardColors { get; set; } = new List<CardColor>();
        public ICollection<Design> Designs { get; set; } = new List<Design>();
        public ICollection<CardVersion> CardVersions { get; set; } = new List<CardVersion>();
    }
}