using System.IO;
using System.Windows.Media.Imaging;

namespace MidnightReplica.Core;

public static class AssetLoader
{
    public static BitmapImage Image(string fileName)
    {
        var image = new BitmapImage();
        image.BeginInit();
        image.UriSource = new Uri($"pack://application:,,,/Assets/Images/{fileName}", UriKind.Absolute);
        image.CacheOption = BitmapCacheOption.OnLoad;
        image.EndInit();
        image.Freeze();
        return image;
    }
}
