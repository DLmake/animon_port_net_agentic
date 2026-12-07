namespace Animon.Services;
public class SettingsService {
    public string GetApiKey() => Preferences.Default.Get("inat_api_key", "");
    public void SetApiKey(string key) => Preferences.Default.Set("inat_api_key", key);
}
