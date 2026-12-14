using System;
using System.Collections.Generic;
using System.Text;

namespace OnePiece_Labb2.Model
{
    public partial class Design
    {
        public int DesignID { get; set; }
        public int CardID { get; set; }

        public Card? Card { get; set; }

        public ICollection<CardVersion> CardVersions { get; set; } = new List<CardVersion>();
    }
}
