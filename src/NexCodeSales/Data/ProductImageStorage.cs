namespace NexCodeSales.Data;

internal static class ProductImageStorage
{
    internal static string StoreSelectedImage(string sourcePath)
    {
        var extension = Path.GetExtension(sourcePath).ToLowerInvariant();
        var allowed = new[] { ".png", ".jpg", ".jpeg", ".webp", ".bmp" };
        if (!allowed.Contains(extension)) throw new InvalidOperationException("Elige una imagen PNG, JPG, WEBP o BMP.");

        var folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "NexCodeSales", "ProductImages");
        Directory.CreateDirectory(folder);
        var destination = Path.Combine(folder, $"{Guid.NewGuid():N}{extension}");
        File.Copy(sourcePath, destination);
        return destination;
    }

    internal static string Resolve(string? path)
    {
        if (string.IsNullOrWhiteSpace(path)) return "";
        return Path.IsPathRooted(path)
            ? path
            : Path.Combine(AppContext.BaseDirectory, path.Replace('/', Path.DirectorySeparatorChar));
    }

    internal static Image? CreateThumbnail(string? imagePath)
    {
        var resolved = Resolve(imagePath);
        if (!File.Exists(resolved)) return null;
        using var original = Image.FromFile(resolved);
        var thumbnail = new Bitmap(68, 56);
        using var graphics = Graphics.FromImage(thumbnail);
        graphics.Clear(Color.White);
        graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
        var ratio = Math.Min(64d / original.Width, 52d / original.Height);
        var width = (int)(original.Width * ratio);
        var height = (int)(original.Height * ratio);
        graphics.DrawImage(original, (68 - width) / 2, (56 - height) / 2, width, height);
        return thumbnail;
    }
}

