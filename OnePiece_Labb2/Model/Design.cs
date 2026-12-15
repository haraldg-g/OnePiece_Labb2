using OnePiece_Labb2.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace OnePiece_Labb2.Model
{
    public partial class Design : IImportable
    {
        public int DesignID { get; set; }
        public int CardID { get; set; }
        public string ExternalID { get; set; } = string.Empty;

        public Card? Card { get; set; }

        public ICollection<CardVersion> CardVersions { get; set; } = new List<CardVersion>();
    }
}
