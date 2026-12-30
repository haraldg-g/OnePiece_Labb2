using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace OnePiece_Labb2.DTOs
{
    internal class CardObservationImportDto
    {
        [JsonPropertyName("card_key")]
        public string CardExternalID { get; set; } = string.Empty;

        [JsonPropertyName("lang")]
        public string Language { get; set; } = string.Empty;

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("category")]
        public string Category { get; set; } = string.Empty;

    }
}
