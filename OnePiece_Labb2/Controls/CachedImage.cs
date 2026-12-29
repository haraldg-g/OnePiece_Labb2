using OnePiece_Labb2.Services;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace OnePiece_Labb2.Controls
{
    internal class CachedImage : Image
    {
        public static readonly DependencyProperty ExternalIDProperty = DependencyProperty.Register(nameof(ExternalID), typeof(string), typeof(CachedImage), new PropertyMetadata(null, OnPictureURLChanged));
        public static readonly DependencyProperty PictureURLProperty = DependencyProperty.Register(nameof(PictureURL), typeof(string), typeof(CachedImage), new PropertyMetadata(null, OnPictureURLChanged));


        private readonly ImageCacheService _imageCacheService;
        public CachedImage()
        {
            _imageCacheService = new ImageCacheService();
        }

        public string ExternalID
        {
            get => (string)GetValue(ExternalIDProperty);
            set => SetValue(ExternalIDProperty, value);
        }

        public string PictureURL
        {
            get => (string)GetValue(PictureURLProperty);
            set => SetValue(PictureURLProperty, value);
        }

        private static async void OnPictureURLChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is CachedImage image)
            {
                try
                {
                    string localPath = await image._imageCacheService.GetImageAsync(image.ExternalID, image.PictureURL);

                    image.Source = new BitmapImage(new Uri(localPath));
                }
                    catch (Exception ex)
                {
                    Debug.WriteLine($"Could not load card image: {ex.Message}");

                    image.Source = new BitmapImage(
                        new Uri("pack://application:,,,/Images/placeholder.png"));
                }
            }
        }
    }
}
