using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace OnePiece_Labb2.DTOs
{
    internal class DesignImportDto
    {
        [JsonPropertyName("key")]
        public string DesignID { get; set; }

        [JsonPropertyName("card_key")]
        public string CardExternalID { get; set; }

    }
}
