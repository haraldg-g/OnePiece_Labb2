using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace OnePiece_Labb2.DTOs
{
    internal class CardObservationImportDto
    {
        [JsonPropertyName("card_key")]
        public string CardExternalID { get; set; }

        [JsonPropertyName("lang")]
        public string Language { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("category")]
        public string Category { get; set; }

    }
}
