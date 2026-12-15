using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Runtime.InteropServices.JavaScript;
using System.Text;

namespace OnePiece_Labb2.Services
{
    internal class CardDataService
    {
        private readonly HttpClient _httpClient;

        public CardDataService()
        {
            _httpClient = new HttpClient();
        }

        public async Task<HttpResponseMessage> ImportCardDataAsync(string url)
        {

            var response = await _httpClient.GetAsync(url, HttpCompletionOption.ResponseHeadersRead);
           
            response.EnsureSuccessStatusCode();

            return response;
        }
    }
}
