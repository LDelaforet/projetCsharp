using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjetCsharp2;

public partial class Form1 : Form
{
    private const string GeocodingBaseUrl = "https://geocoding-api.open-meteo.com/v1/search";
    private const string ForecastBaseUrl = "https://api.open-meteo.com/v1/forecast";
    private static readonly HttpClient HttpClient = new();

    private readonly string favoritesFilePath =
        Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "favorites.json");

    // Debug / logging
    private readonly string logFilePath =
        Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "requests.log");

    private readonly bool enableRequestFileLogging = true;

    private readonly List<string> favorites = [];
    private string? currentCity;

    public Form1()
    {
        InitializeComponent();
        BindEvents();
        LoadFavorites();
    }

    private void BindEvents()
    {
        btnSearch.Click += async (_, _) => await SearchAndDisplayAsync(txtCity.Text.Trim());
        btnAddFavorite.Click += (_, _) => AddCurrentCityToFavorites();
        btnRemoveFavorite.Click += (_, _) => RemoveSelectedFavorite();
        btnRefreshFavoritesWeather.Click += async (_, _) => await RefreshFavoritesWeatherAsync();

        txtCity.KeyDown += async (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await SearchAndDisplayAsync(txtCity.Text.Trim());
            }
        };

        lstFavorites.DoubleClick += async (_, _) =>
        {
            if (lstFavorites.SelectedItem is string city)
            {
                txtCity.Text = city;
                await SearchAndDisplayAsync(city);
            }
        };
    }

    // ========================= SEARCH =========================

    private async Task SearchAndDisplayAsync(string city)
    {
        if (string.IsNullOrWhiteSpace(city))
        {
            lblStatus.Text = "Saisis un nom de ville.";
            return;
        }

        SetLoadingState(true, $"Recherche de {city}...");

        try
        {
            var location = await GetLocationAsync(city);
            if (location is null)
            {
                lblStatus.Text = "Ville introuvable.";
                ClearWeatherDisplay();
                return;
            }

            var forecast = await GetForecastAsync(location.Latitude, location.Longitude);

            if (forecast?.Daily?.Time is null || forecast.Daily.Time.Count == 0)
            {
                lblStatus.Text = "Aucune donnée météo disponible.";
                ClearWeatherDisplay();
                return;
            }

            currentCity = location.Name;
            DisplayForecast(location, forecast);

            lblStatus.Text = $"Prévisions affichées pour {location.Name}, {location.Country}.";
        }
        catch (Exception ex)
        {
            lblStatus.Text = $"Erreur : {ex.Message}";
            ClearWeatherDisplay();
        }
        finally
        {
            SetLoadingState(false);
        }
    }

    // ========================= API =========================

    private async Task<GeoResult?> GetLocationAsync(string city)
    {
        var url = $"{GeocodingBaseUrl}?name={Uri.EscapeDataString(city)}&count=1&language=fr&format=json";
        var json = await GetStringWithDebugAsync(url);
        var payload = JsonSerializer.Deserialize<GeoResponse>(json);
        return payload?.Results?.FirstOrDefault();
    }

    private async Task<ForecastResponse?> GetForecastAsync(double latitude, double longitude)
    {
        var latitudeStr = latitude.ToString(CultureInfo.InvariantCulture);
        var longitudeStr = longitude.ToString(CultureInfo.InvariantCulture);
        var url =
            $"{ForecastBaseUrl}?latitude={latitudeStr}&longitude={longitudeStr}" +
            "&daily=weather_code,temperature_2m_max,temperature_2m_min,wind_speed_10m_max" +
            "&hourly=relative_humidity_2m,cloud_cover" +
            "&current=temperature_2m,relative_humidity_2m,wind_speed_10m,cloud_cover,weather_code" +
            "&forecast_days=7&timezone=auto";

        var json = await GetStringWithDebugAsync(url);
        return JsonSerializer.Deserialize<ForecastResponse>(json);
    }

    // ========================= DISPLAY =========================

    private void DisplayForecast(GeoResult location, ForecastResponse forecast)
    {
        dgvForecast.Rows.Clear();

        var daily = forecast.Daily!;
        var humidityByDay = ComputeDailyAverages(forecast.Hourly?.Time, forecast.Hourly?.Humidity);
        var cloudByDay = ComputeDailyAverages(forecast.Hourly?.Time, forecast.Hourly?.CloudCover);

        for (int i = 0; i < daily.Time.Count; i++)
        {
            var day = SafeIndex(daily.Time, i);
            var code = SafeIndex(daily.WeatherCode, i);

            var (icon, description) = WeatherCodeToIconAndText(code);

            humidityByDay.TryGetValue(day, out var avgHumidity);
            cloudByDay.TryGetValue(day, out var avgCloud);

            dgvForecast.Rows.Add(
                day,
                SafeIndex(daily.TemperatureMin, i).ToString("0.0"),
                SafeIndex(daily.TemperatureMax, i).ToString("0.0"),
                avgHumidity.ToString("0"),
                avgCloud.ToString("0"),
                SafeIndex(daily.WindMax, i).ToString("0.0"),
                icon,
                description
            );
        }

        if (forecast.Current is not null)
        {
            var current = forecast.Current;
            var (icon, description) = WeatherCodeToIconAndText(current.WeatherCode);

            lblCurrent.Text =
                $"{location.Name} ({location.Country}) - {current.Temperature:0.0}°C | " +
                $"Humidité {current.Humidity:0}% | Nuages {current.CloudCover:0}% | Vent {current.WindSpeed:0.0} km/h";

            lblDescription.Text = $"{icon} {description}";
        }
    }

    // ========================= HELPERS =========================

    private static T SafeIndex<T>(IReadOnlyList<T>? values, int index)
    {
        if (values is null || index < 0 || index >= values.Count)
            return default!;
        return values[index];
    }

    private static Dictionary<string, double> ComputeDailyAverages(
        IReadOnlyList<string>? times,
        IReadOnlyList<double>? values)
    {
        var result = new Dictionary<string, double>();

        if (times is null || values is null)
            return result;

        var groups = new Dictionary<string, List<double>>();
        int count = Math.Min(times.Count, values.Count);

        for (int i = 0; i < count; i++)
        {
            var time = times[i];
            if (string.IsNullOrWhiteSpace(time) || time.Length < 10)
                continue;

            var day = time[..10];

            if (!groups.TryGetValue(day, out var list))
            {
                list = [];
                groups[day] = list;
            }

            list.Add(values[i]);
        }

        foreach (var (day, vals) in groups)
        {
            if (vals.Count > 0)
                result[day] = vals.Average();
        }

        return result;
    }

    private static (string Icon, string Text) WeatherCodeToIconAndText(int code)
    {
        return code switch
        {
            0 => ("☀️", "Ciel dégagé"),
            1 or 2 => ("🌤️", "Peu nuageux"),
            3 => ("☁️", "Couvert"),
            45 or 48 => ("🌫️", "Brouillard"),
            51 or 53 or 55 => ("🌦️", "Bruine"),
            61 or 63 or 65 => ("🌧️", "Pluie"),
            71 or 73 or 75 or 77 => ("❄️", "Neige"),
            80 or 81 or 82 => ("🌧️", "Averses"),
            95 or 96 or 99 => ("⛈️", "Orage"),
            _ => ("🌡️", "Météo variable")
        };
    }

    // ========================= FAVORITES =========================

    private void AddCurrentCityToFavorites()
    {
        var city = currentCity ?? txtCity.Text.Trim();

        if (string.IsNullOrWhiteSpace(city))
        {
            lblStatus.Text = "Aucune ville à ajouter.";
            return;
        }

        if (favorites.Any(f => f.Equals(city, StringComparison.OrdinalIgnoreCase)))
        {
            lblStatus.Text = $"{city} est déjà en favoris.";
            return;
        }

        favorites.Add(city);
        RefreshFavoritesList();
        SaveFavorites();

        lblStatus.Text = $"{city} ajouté aux favoris.";
        _ = RefreshFavoritesWeatherAsync();
    }

    private void RemoveSelectedFavorite()
    {
        if (lstFavorites.SelectedItem is not string city)
        {
            lblStatus.Text = "Sélectionne une ville à supprimer.";
            return;
        }

        favorites.RemoveAll(f => f.Equals(city, StringComparison.OrdinalIgnoreCase));
        RefreshFavoritesList();
        SaveFavorites();

        lblStatus.Text = $"{city} supprimé des favoris.";
        _ = RefreshFavoritesWeatherAsync();
    }

    private void LoadFavorites()
    {
        if (!File.Exists(favoritesFilePath))
        {
            RefreshFavoritesList();
            return;
        }

        try
        {
            var json = File.ReadAllText(favoritesFilePath);
            var loaded = JsonSerializer.Deserialize<List<string>>(json) ?? [];

            favorites.Clear();
            favorites.AddRange(loaded.Distinct(StringComparer.OrdinalIgnoreCase));

            RefreshFavoritesList();
            _ = RefreshFavoritesWeatherAsync();
        }
        catch
        {
            favorites.Clear();
            RefreshFavoritesList();
            lblStatus.Text = "Fichier favoris invalide.";
        }
    }

    private void SaveFavorites()
    {
        var json = JsonSerializer.Serialize(favorites, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(favoritesFilePath, json);
    }

    private void RefreshFavoritesList()
    {
        lstFavorites.Items.Clear();

        foreach (var city in favorites.OrderBy(c => c))
            lstFavorites.Items.Add(city);
    }

    // ========================= UI =========================

    private void SetLoadingState(bool isLoading, string? status = null)
    {
        btnSearch.Enabled = !isLoading;
        btnAddFavorite.Enabled = !isLoading;
        btnRemoveFavorite.Enabled = !isLoading;
        btnRefreshFavoritesWeather.Enabled = !isLoading;
        txtCity.Enabled = !isLoading;

        if (!string.IsNullOrWhiteSpace(status))
            lblStatus.Text = status;
    }

    private void ClearWeatherDisplay()
    {
        lblCurrent.Text = "";
        lblDescription.Text = "";
        dgvForecast.Rows.Clear();
    }

    // ========================= FAVORITES WEATHER =========================

    private async Task RefreshFavoritesWeatherAsync()
    {
        dgvFavoritesWeather.Rows.Clear();

        if (favorites.Count == 0)
            return;

        SetLoadingState(true, "Mise à jour météo des favoris...");

        try
        {
            foreach (var city in favorites.OrderBy(c => c))
            {
                var location = await GetLocationAsync(city);
                if (location is null) continue;

                var forecast = await GetForecastAsync(location.Latitude, location.Longitude);
                var current = forecast?.Current;
                if (current is null) continue;

                var (icon, description) = WeatherCodeToIconAndText(current.WeatherCode);

                dgvFavoritesWeather.Rows.Add(
                    location.Name,
                    current.Temperature.ToString("0.0"),
                    current.Humidity.ToString("0"),
                    current.CloudCover.ToString("0"),
                    current.WindSpeed.ToString("0.0"),
                    icon,
                    description
                );
            }

            lblStatus.Text = "Météo des favoris actualisée.";
        }
        catch (Exception ex)
        {
            lblStatus.Text = $"Erreur favoris : {ex.Message}";
        }
        finally
        {
            SetLoadingState(false);
        }
    }

    // ========================= MODELS =========================

    private sealed class GeoResponse
    {
        [JsonPropertyName("results")]
        public List<GeoResult>? Results { get; set; }
    }

    private sealed class GeoResult
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("country")]
        public string Country { get; set; } = string.Empty;

        [JsonPropertyName("latitude")]
        public double Latitude { get; set; }

        [JsonPropertyName("longitude")]
        public double Longitude { get; set; }
    }

    private sealed class ForecastResponse
    {
        [JsonPropertyName("current")]
        public CurrentWeather? Current { get; set; }

        [JsonPropertyName("daily")]
        public DailyWeather? Daily { get; set; }

        [JsonPropertyName("hourly")]
        public HourlyWeather? Hourly { get; set; }
    }

    private sealed class CurrentWeather
    {
        [JsonPropertyName("temperature_2m")]
        public double Temperature { get; set; }

        [JsonPropertyName("relative_humidity_2m")]
        public double Humidity { get; set; }

        [JsonPropertyName("wind_speed_10m")]
        public double WindSpeed { get; set; }

        [JsonPropertyName("cloud_cover")]
        public double CloudCover { get; set; }

        [JsonPropertyName("weather_code")]
        public int WeatherCode { get; set; }
    }

    private sealed class DailyWeather
    {
        [JsonPropertyName("time")]
        public List<string> Time { get; set; } = [];

        [JsonPropertyName("temperature_2m_max")]
        public List<double> TemperatureMax { get; set; } = [];

        [JsonPropertyName("temperature_2m_min")]
        public List<double> TemperatureMin { get; set; } = [];

        [JsonPropertyName("wind_speed_10m_max")]
        public List<double> WindMax { get; set; } = [];

        [JsonPropertyName("weather_code")]
        public List<int> WeatherCode { get; set; } = [];
    }

    private sealed class HourlyWeather
    {
        [JsonPropertyName("time")]
        public List<string> Time { get; set; } = [];

        [JsonPropertyName("relative_humidity_2m")]
        public List<double> Humidity { get; set; } = [];

        [JsonPropertyName("cloud_cover")]
        public List<double> CloudCover { get; set; } = [];
    }

    // ========================= DEBUG HELPERS =========================

    private void LogDebug(string message)
    {
        try
        {
            Debug.WriteLine(message);

            if (enableRequestFileLogging)
            {
                // fire-and-forget append to file to avoid UI blocking
                _ = File.AppendAllTextAsync(logFilePath, $"{DateTime.Now:O} {message}{Environment.NewLine}");
            }
        }
        catch
        {
            // Never throw from logging
        }
    }

    private async Task<string> GetStringWithDebugAsync(string url)
    {
        var sw = Stopwatch.StartNew();
        LogDebug($"[REQ] GET {url}");

        try
        {
            using var response = await HttpClient.GetAsync(url);
            var content = await response.Content.ReadAsStringAsync();
            sw.Stop();

            LogDebug($"[RESP] {response.StatusCode} ({sw.ElapsedMilliseconds} ms) - {url} - {content?.Length ?? 0} chars");

            // If response is not successful, log body to help debugging
            if (!response.IsSuccessStatusCode)
            {
                LogDebug($"[RESP BODY] {content}");
                throw new HttpRequestException(
                    $"API météo en erreur ({(int)response.StatusCode} {response.StatusCode}). Détail: {content}");
            }

            return content ?? string.Empty;
        }
        catch (Exception ex)
        {
            sw.Stop();
            LogDebug($"[ERR] GET {url} ({sw.ElapsedMilliseconds} ms) : {ex}");
            throw;
        }
    }
}