// File: Services/PlacesService.cs

using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;

namespace MyStockAPIs.Services
{
    public class PlacesService
    {
        private readonly HttpClient _httpClient;
        private readonly IMemoryCache _cache;
        private readonly string _apiKey;

        public PlacesService(HttpClient httpClient, IMemoryCache cache, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _cache = cache;
            _apiKey = configuration["GoogleMaps:ApiKey"];
        }

        // Fetch nearby places from Google Places API or cache
        public async Task<string> GetNearbyPlacesAsync(double lat, double lng, string type, int radius = 10000)
        {
            var cacheKey = $"places:{lat}:{lng}:{type}:{radius}";

            // Return cached result if exists
            if (_cache.TryGetValue(cacheKey, out string cachedData))
            {
                return cachedData;
            }

            // Construct request URL for Google Maps API
            var url = $"https://maps.googleapis.com/maps/api/place/nearbysearch/json?location={lat},{lng}&radius={radius}&type={type}&key={_apiKey}";
            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();
            var result = await response.Content.ReadAsStringAsync();

            // Cache result with 30-minute absolute expiration
            var cacheEntryOptions = new MemoryCacheEntryOptions()
                .SetAbsoluteExpiration(TimeSpan.FromMinutes(30));

            _cache.Set(cacheKey, result, cacheEntryOptions);
            return result;
        }
    }
}
