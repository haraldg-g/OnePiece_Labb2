using OnePiece_Labb2.Model;
using OnePiece_Labb2.Services;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace OnePiece_Labb2.ViewModels
{
    internal class CardLibraryItemViewModel : ViewModelBase
    {
        private string? _localImagePath;

        public string ExternalID { get; set; } = string.Empty;
        public string CardNumber { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string PictureURL { get; set; } = string.Empty;
        public string Variant { get; set; } = string.Empty;
        public required Expansion Expansion { get; set; }
        public string Category { get; set; } = string.Empty;
        public int? Cost { get; set; }
        public required CardVersion CardVersion { get; set; }

        public string? LocalImagePath
        {
            get => _localImagePath;
            set => SetProperty(ref _localImagePath, value);
        }
        public string DisplayVariant => Variant switch
        {
            "base" => "Base Card",
            "parallel" => "Alternate Art",
            "reprint" => "Reprint",
            _ => Variant
        };

        public CardLibraryItemViewModel()
        {
            
        }
    }
}
