using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace OnePiece_Labb2.DTOs
{
    internal class CardImportDto
    {
        [JsonPropertyName("key")]
        public string ExternalID { get; set; } = string.Empty;

        [JsonPropertyName("number")]
        public string CardNumber { get; set; } = string.Empty;

        [JsonPropertyName("category")]
        public string Category { get; set; } = string.Empty;

        [JsonPropertyName("colors")]
        public List<string> Colors { get; set; } = new();

        [JsonPropertyName("cost")]
        public int Cost { get; set; }
    }
}
