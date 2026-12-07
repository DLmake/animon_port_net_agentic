namespace Animon.Services;
public class PhotoService {
    public Task<string?> CapturePhotoAsync() => PickOrCaptureAsync(true);
    public Task<string?> PickPhotoAsync() => PickOrCaptureAsync(false);
    async Task<string?> PickOrCaptureAsync(bool camera) {
        try {
            FileResult? result = camera
                ? await MediaPicker.Default.CapturePhotoAsync()
                : await MediaPicker.Default.PickPhotoAsync();
            if (result == null) return null;
            var dir = Path.Combine(FileSystem.AppDataDirectory, "photos");
            Directory.CreateDirectory(dir);
            var dest = Path.Combine(dir, $"{Guid.NewGuid()}.jpg");
            using var src = await result.OpenReadAsync();
            using var dst = File.OpenWrite(dest);
            await src.CopyToAsync(dst);
            return dest;
        } catch { return null; }
    }
}
