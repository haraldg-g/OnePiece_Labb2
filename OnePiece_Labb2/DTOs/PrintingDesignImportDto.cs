using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace OnePiece_Labb2.DTOs
{
    internal class PrintingDesignImportDto
    {
        [JsonPropertyName("printing_key")]
        public string CardVersionExternalID { get; set; } = string.Empty;

        [JsonPropertyName("design_key")]
        public string DesignExternalID { get; set; } = string.Empty;
    }
}
