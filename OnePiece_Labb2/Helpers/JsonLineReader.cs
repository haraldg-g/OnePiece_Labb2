using OnePiece_Labb2.Model;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Windows.Documents;

namespace OnePiece_Labb2.Helpers
{
    internal class JsonLineReader
    {
        public JsonLineReader()
        {
        }

        public async IAsyncEnumerable<T> ReadAsync<T>(Stream stream)
        {
            using var reader = new StreamReader(stream);
            var line = await reader.ReadLineAsync();

            while (line != null)
            { 
                var result = JsonSerializer.Deserialize<T>(line);
                line = await reader.ReadLineAsync();
                if (result == null)
                    continue;

                yield return result;   
            }
            
        }

    }
}
