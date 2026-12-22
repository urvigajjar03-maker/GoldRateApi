using GoldRateApi.Models;
using Microsoft.Extensions.Caching.Memory;
using System.Text.Json;

namespace GoldRateApi.Services
{
    public class GoldRateService
    {
        private readonly HttpClient _httpClient;
        private readonly IMemoryCache _cache;
        private readonly IConfiguration _config;

        public GoldRateService(HttpClient httpClient, IMemoryCache cache, IConfiguration config)
        {
            _httpClient = httpClient;
            _cache = cache;
            _config = config;
        }

        public async Task<GoldRateResponse?> GetRateAsync(string metal, string currency, string? date = null)
        {
            // ઉદાહરણ તરીકે: metal = XAU, currency = INR
            metal = metal.ToUpper();
            currency = currency.ToUpper();

            // Cache માટે યુનિક Key બનાવો
            string cacheKey = $"goldrate_{metal}_{currency}_{date ?? "live"}";

            // 1. જો ડેટા પહેલેથી Cache માં હોય તો સીધો ત્યાંથી જ આપી દો
            if (_cache.TryGetValue(cacheKey, out GoldRateResponse? cachedRate))
            {
                return cachedRate;
            }

            // 2. API URL અને Key મેળવો
            string baseUrl = _config["GoldApi:BaseUrl"] ?? "https://www.goldapi.io/api";
            string apiKey = _config["GoldApi:ApiKey"] ?? string.Empty;

            // જો તારીખ આપી હોય (YYYY-MM-DD) તો URL માં ઉમેરો, નહીંતર Live રેટ લાવો
            string requestUrl = string.IsNullOrWhiteSpace(date)
                ? $"{baseUrl}/{metal}/{currency}"
                : $"{baseUrl}/{metal}/{currency}/{date.Replace("-", "")}";

            // 3. HTTP Request તૈયાર કરો
            using var request = new HttpRequestMessage(HttpMethod.Get, requestUrl);
            request.Headers.Add("x-access-token", apiKey);

            // 4. GoldAPI.io ને કોલ કરો
            var response = await _httpClient.SendAsync(request);
            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            var json = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<GoldRateResponse>(json);

            // 5. મળેલા ડેટાને 10 મિનિટ માટે Cache માં સેવ કરો
            if (result != null)
            {
                _cache.Set(cacheKey, result, TimeSpan.FromMinutes(10));
            }

            return result;
        }
    }
}
