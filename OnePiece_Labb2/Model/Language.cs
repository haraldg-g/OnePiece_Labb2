namespace OnePiece_Labb2.Model
{
    public partial class Language
    {
        public int LanguageID { get; set; }
        public string LanguageName { get; set; } = string.Empty;

        public ICollection<Card> Cards { get; set; } = new List<Card>();
        public ICollection<CardVersion> CardVersions { get; set; } = new List<CardVersion>();

    }
}