namespace OnePiece_Labb2.Model
{
    public partial class Language
    {
        public int LanguageID { get; set; }
        public string LanguageName { get; set; }

        public ICollection<Card> Cards { get; set; }

    }
}