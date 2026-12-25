using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;

namespace KeenReloaded2.Framework.SpriteSheet
{
    public static class ImageCache
    {
        private static readonly Dictionary<string, Image> _images = new Dictionary<string, Image>(StringComparer.OrdinalIgnoreCase);
        //maps can be loaded on a background thread while the UI thread is also requesting images
        private static readonly object _lock = new object();

        public static Image GetImage(string imageFile)
        {
            if (string.IsNullOrWhiteSpace(imageFile))
                return null;

            string key = Path.GetFullPath(imageFile);

            lock (_lock)
            {
                if (!_images.TryGetValue(key, out Image image))
                {
                    image = Image.FromFile(key);
                    _images[key] = image;
                }
                return image;
            }
        }

        public static int Count
        {
            get
            {
                lock (_lock)
                {
                    return _images.Count;
                }
            }
        }

        public static List<string> CachedFiles
        {
            get
            {
                lock (_lock)
                {
                    return new List<string>(_images.Keys);
                }
            }
        }
    }
}
