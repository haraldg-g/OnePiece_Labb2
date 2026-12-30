using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace OnePiece_Labb2.DTOs
{
    internal class CardversionDto
    {
        [JsonPropertyName("key")]
        public string ExternalID { get; set; } = string.Empty;

        [JsonPropertyName("card_key")]
        public string CardExternalID { get; set; } = string.Empty;

        [JsonPropertyName("variant")]
        public string Variant { get; set; } = string.Empty;

        [JsonPropertyName("site")]
        public string Language { get; set; } = string.Empty;

        [JsonPropertyName("image_url")]
        public string PictureUrl { get; set; } = string.Empty;

    }
}
