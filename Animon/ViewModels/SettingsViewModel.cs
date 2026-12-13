using Animon.Data;
using Animon.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
namespace Animon.ViewModels;
public partial class SettingsViewModel : BaseViewModel {
    readonly SettingsService _settings;
    readonly DatabaseContext _db;
    public SettingsViewModel(SettingsService settings, DatabaseContext db) {
        _settings = settings;
        _db = db;
        ApiKey = _settings.GetApiKey();
        UpdateStorageInfo();
    }
    [ObservableProperty] string apiKey = "";
    [ObservableProperty] string? apiKeyStatus;
    [ObservableProperty] string apiKeyStatusColor = "#94a3b8";
    [ObservableProperty] string storageInfo = "";
    [RelayCommand] void SaveApiKey() {
        // accepts the bare key or the whole {"api_token":"..."} page copied from iNaturalist
        var token = System.Text.RegularExpressions.Regex.Match(ApiKey ?? "", @"eyJ[\w-]+\.[\w-]+\.[\w-]+");
        ApiKey = token.Success ? token.Value : (ApiKey ?? "").Trim().Trim('"');
        _settings.SetApiKey(ApiKey);
        ApiKeyStatus = ApiKey.Length == 0 ? "No key saved"
            : token.Success ? "Key saved ✓"
            : "Saved, but this does not look like an iNaturalist key";
        ApiKeyStatusColor = token.Success ? "#6fcb9f" : "#fca5a5";
    }
    [RelayCommand] async Task ClearData() {
        await _db.Connection.DropTableAsync<Animon.Models.Sighting>();
        await _db.Connection.DropTableAsync<Animon.Models.Image>();
        await _db.Connection.DropTableAsync<Animon.Models.Species>();
        await _db.InitializeAsync();
        StorageInfo = "Data cleared.";
    }
    void UpdateStorageInfo() {
        var dbPath = Path.Combine(FileSystem.AppDataDirectory, "animon.db3");
        if (File.Exists(dbPath)) {
            var size = new FileInfo(dbPath).Length / 1024.0;
            StorageInfo = $"DB: {size:F1} KB";
        } else {
            StorageInfo = "DB: 0 KB";
        }
    }
}
