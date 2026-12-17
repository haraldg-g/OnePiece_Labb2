using System;
using System.Collections.Generic;
using System.Text;

namespace OnePiece_Labb2.ViewModels
{
    internal class CardLibraryItemViewModel
    {
        public string CardNumber { get; set; }
        public string Name { get; set; }
        public string PictureURL { get; set; }
        public string Variant { get; set; }
        public string Category { get; set; }
        public int? Cost { get; set; }

        public string DisplayVariant => Variant switch
        {
            "base" => "Base Card",
            "parallel" => "Alternate Art",
            "reprint" => "Reprint",
            _ => Variant
        };
    }
}
