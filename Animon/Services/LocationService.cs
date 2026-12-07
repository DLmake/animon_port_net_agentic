namespace Animon.Services;
public class LocationService {
    public async Task<(double lat, double lng)?> GetLocationAsync() {
        try {
            var loc = await Geolocation.Default.GetLocationAsync(
                new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(10)));
            if (loc != null) return (loc.Latitude, loc.Longitude);
        } catch { }
        return null;
    }
}
