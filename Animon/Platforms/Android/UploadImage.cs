using Android.Graphics;
using Android.Media;
namespace Animon.Services;

// Phone photos are many megabytes; identification only needs a small upright copy
static class UploadImage {
    const int MaxSide = 1024;

    public static byte[] SmallJpeg(string path) {
        var bounds = new BitmapFactory.Options { InJustDecodeBounds = true };
        BitmapFactory.DecodeFile(path, bounds);
        int sample = 1;
        while (Math.Max(bounds.OutWidth, bounds.OutHeight) / (sample * 2) >= MaxSide) sample *= 2;

        using var bitmap = BitmapFactory.DecodeFile(path, new BitmapFactory.Options { InSampleSize = sample })
            ?? throw new InvalidOperationException("Could not read that photo.");

        // the camera stores rotation as a note beside the pixels, so apply it here
        using var exif = new ExifInterface(path);
        int degrees = exif.GetAttributeInt(ExifInterface.TagOrientation, 1) switch {
            3 => 180, 6 => 90, 8 => 270, _ => 0
        };
        float scale = Math.Min(1f, (float)MaxSide / Math.Max(bitmap.Width, bitmap.Height));
        using var matrix = new Matrix();
        matrix.PostRotate(degrees);
        matrix.PostScale(scale, scale);

        using var small = Bitmap.CreateBitmap(bitmap, 0, 0, bitmap.Width, bitmap.Height, matrix, true);
        using var stream = new MemoryStream();
        small.Compress(Bitmap.CompressFormat.Jpeg!, 85, stream);
        return stream.ToArray();
    }
}
