using Microsoft.EntityFrameworkCore;
using OnePiece_Labb2.DTOs;
using OnePiece_Labb2.Helpers;
using OnePiece_Labb2.Model;
using System.IO;
using System.Net.Http;
using System.Security.Policy;

namespace OnePiece_Labb2.Services
{
    internal class ImageCacheService
    {

        private readonly HttpClient _httpClient;

        public ImageCacheService()
        {
            _httpClient = new HttpClient();
        }

        public async Task<string> GetImageAsync(string externalID, string pictureUrl)
        {
            var appDataLocation = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            var cacheLocation = Path.Combine(appDataLocation, "OnePieceLabb2", "ImageCache");
            var imageLocation = Path.Combine(cacheLocation, $"{externalID}.png");


            if (!Directory.Exists(cacheLocation))
            {
                Directory.CreateDirectory(cacheLocation);
            }

            if (File.Exists(imageLocation))
            {
                return imageLocation;
            }
            else
            {
                var response = await _httpClient.GetByteArrayAsync(pictureUrl);

                await File.WriteAllBytesAsync(imageLocation, response);


                return imageLocation;
            }
        }
    }
}
