using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using OnePiece_Labb2.Services;

namespace OnePiece_Labb2.ViewModels
{
    internal class CardLibraryItemViewModel : ViewModelBase
    {
        private readonly ImageCacheService _imageCacheService;
        private string _localImagePath;

        public string ExternalID { get; set; }
        public string CardNumber { get; set; }
        public string Name { get; set; }
        public string PictureURL { get; set; }
        public string Variant { get; set; }
        public string Category { get; set; }
        public int? Cost { get; set; }


        public string LocalImagePath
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

        public CardLibraryItemViewModel(ImageCacheService imageCacheService)
        {
            _imageCacheService = imageCacheService;

        }
        public async Task<string> LoadImageAsync(string externalID, string pictureUrl)
        {

            LocalImagePath = await _imageCacheService.GetImageAsync(externalID, pictureUrl);
            return LocalImagePath;
        }
    }
}
