using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace OnePiece_Labb2.DTOs
{
    internal class CardImportDto
    {
        [JsonPropertyName("key")]
        public string ExternalID { get; set; }

        [JsonPropertyName("number")]
        public string CardNumber { get; set; }

        [JsonPropertyName("category")]
        public string Category { get; set; }

        [JsonPropertyName("colors")]
        public List<string> Colors { get; set; } = new();

        [JsonPropertyName("cost")]
        public int Cost { get; set; }
    }
}
