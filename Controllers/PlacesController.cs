
// File: Controllers/PlacesController.cs

using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Threading.Tasks;
using System.Text.Json;
using MyStockAPIs.Services;
using Newtonsoft.Json;

namespace MyStockAPIs.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PlacesController : ControllerBase
    {
        private readonly PlacesService _placesService;
        private readonly IHttpClientFactory _httpClientFactory;

        public PlacesController(PlacesService placesService, IHttpClientFactory httpClientFactory)
        {
            _placesService = placesService;
            _httpClientFactory = httpClientFactory;
        }

        // GET api/places/nearby?lat=...&lng=...&type=...
        [HttpGet("nearbyPlaceByGoogle")]
        public async Task<IActionResult> GetNearby([FromQuery] double? lat, [FromQuery] double? lng, [FromQuery] string type)
        {
            try{  // If coordinates are missing, use IP geolocation fallback
            if (!lat.HasValue || !lng.HasValue)
            {
                var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
                var client = _httpClientFactory.CreateClient();
                var ipApiResp = await client.GetStringAsync($"http://ip-api.com/json/{ip}");
                var json = JsonDocument.Parse(ipApiResp);
                lat = json.RootElement.GetProperty("lat").GetDouble();
                lng = json.RootElement.GetProperty("lon").GetDouble();
            }

            // Query nearby places from PlacesService
            var data = await _placesService.GetNearbyPlacesAsync(lat.Value, lng.Value, type);
                //var jsonData = JsonConvert.DeserializeObject(data);
                //  // Return raw Google API JSON as-is (parsed)
                var jsonData = JsonDocument.Parse(data).RootElement.Clone();
            return Ok( jsonData);
            }

            catch(Exception ex)
            {
                return StatusCode(500, new
                {
                    error_message = $"Internal server error: {ex.Message}",
                    html_attributions = new string[] { },
                    results = new object[] { },
                    status = "ERROR"
                });
            }
        }
    }
}




