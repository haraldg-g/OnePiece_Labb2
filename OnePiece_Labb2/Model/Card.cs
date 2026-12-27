using OnePiece_Labb2.Interfaces;
using System.ComponentModel.DataAnnotations.Schema;
using System.Windows.Media;

namespace OnePiece_Labb2.Model
{
    public partial class Card : IImportable
    {
        public int CardID { get; set; }
        public string CardNumber { get; set; } = string.Empty;
        public int Cost { get; set; }
        public string Category { get; set; } = string.Empty;
        public int ExpansionID { get; set; }
        public string ExternalID { get; set; } = string.Empty;

        public Expansion Expansion { get; set; } = null!;

        public ICollection<CardColor> CardColors { get; set; } = new List<CardColor>();
        public ICollection<CardVersion> CardVersions { get; set; } = new List<CardVersion>();

        [NotMapped]
        public string DisplayCategory => Category switch
        {
            "character" => "Character",
            "event" => "Event",
            "stage" => "Stage",
            _ => Category
        };

        [NotMapped]
        public Brush CategoryBackground => Category switch
        {
            "character" => new SolidColorBrush(System.Windows.Media.Color.FromRgb(38, 59, 80)),
            "event" => new SolidColorBrush(System.Windows.Media.Color.FromRgb(73, 53, 43)),
            "stage" => new SolidColorBrush(System.Windows.Media.Color.FromRgb(41, 67, 51)),
            _ => Brushes.Transparent
        };
    }
}