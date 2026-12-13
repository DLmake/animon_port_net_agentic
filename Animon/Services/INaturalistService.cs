using System.Net.Http.Headers;
using System.Text.Json;
namespace Animon.Services;
public class INaturalistService {
    readonly SettingsService _settings;
    public INaturalistService(SettingsService settings) => _settings = settings;
    public async Task<IdentificationResult> ScoreImageAsync(string imagePath, double? lat, double? lng) {
        var apiKey = _settings.GetApiKey();
        if (string.IsNullOrWhiteSpace(apiKey))
            throw new InvalidOperationException("No API key set. Add it in Settings.");
        using var http = new HttpClient();
        http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
        using var form = new MultipartFormDataContent();
        var photo = new ByteArrayContent(await Task.Run(() => UploadImage.SmallJpeg(imagePath)));
        photo.Headers.ContentType = new MediaTypeHeaderValue("image/jpeg");
        form.Add(photo, "image", "photo.jpg");
        if (lat.HasValue) form.Add(new StringContent(lat.Value.ToString(System.Globalization.CultureInfo.InvariantCulture)), "lat");
        if (lng.HasValue) form.Add(new StringContent(lng.Value.ToString(System.Globalization.CultureInfo.InvariantCulture)), "lng");
        var resp = await http.PostAsync("https://api.inaturalist.org/v1/computervision/score_image", form);
        if (resp.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            throw new InvalidOperationException("Key expired or wrong. Get a new one and save it in Settings.");
        if (!resp.IsSuccessStatusCode) {
            var reply = await resp.Content.ReadAsStringAsync();
            var detail = reply.StartsWith('{') ? reply[..Math.Min(reply.Length, 120)] : "";
            throw new InvalidOperationException($"iNaturalist error {(int)resp.StatusCode}. {detail}");
        }
        var json = await resp.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(json);
        var results = doc.RootElement.GetProperty("results");
        if (results.GetArrayLength() == 0)
            return new IdentificationResult { CommonName = "Unknown species" };
        var top = results[0];
        var taxon = top.GetProperty("taxon");
        return new IdentificationResult {
            CommonName = taxon.TryGetProperty("preferred_common_name", out var cn) ? cn.GetString() ?? "" : taxon.GetProperty("name").GetString() ?? "",
            ScientificName = taxon.GetProperty("name").GetString() ?? "",
            Confidence = AsFraction(top.GetProperty("combined_score").GetDouble()),
            AiProviderId = taxon.GetProperty("id").GetInt32().ToString(),
            Category = MapIconicTaxon(taxon.TryGetProperty("iconic_taxon_name", out var itn) ? itn.GetString() : null),
            Rarity = "common"
        };
    }
    // the app shows confidence as 0..1; iNaturalist may send it as a percentage
    static double AsFraction(double score) => score > 1 ? score / 100 : score;
    static string MapIconicTaxon(string? name) => name?.ToLower() switch {
        "aves" => "bird", "mammalia" => "mammal", "reptilia" => "reptile",
        "amphibia" => "amphibian", "insecta" => "insect", "arachnida" => "arachnid",
        "plantae" => "plant", "fungi" => "fungi", "actinopterygii" => "fish", _ => "mammal"
    };
}
