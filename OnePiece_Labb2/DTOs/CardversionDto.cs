using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace OnePiece_Labb2.DTOs
{
    internal class CardversionDto
    {
        [JsonPropertyName("key")]
        public string ExternalID { get; set; }

        [JsonPropertyName("card_key")]
        public string CardExternalID { get; set; }

        [JsonPropertyName("variant")]
        public string Variant { get; set; }

        [JsonPropertyName("site")]
        public string Language { get; set; }

        [JsonPropertyName("image_url")]
        public string PictureUrl { get; set; } 

    }
}
