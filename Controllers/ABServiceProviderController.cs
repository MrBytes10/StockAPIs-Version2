// B:\mytestProjects\MyStockAPIs\Controllers\ABServiceProviderController.cs

using CsvHelper.Configuration;
using CsvHelper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyStockAPIs.Services;
using System.Globalization;

namespace MyStockAPIs.Controllers
{
    [ApiController]
    //[Route("api/[controller]")]
    [Route("api/v1/ABServiceProvider")]
    public class ABServiceProviderController : ControllerBase
    {
        private readonly ABServiceProviderService _service;

        public ABServiceProviderController(ABServiceProviderService service)
        {
            _service = service;
        }

        //[HttpPost("import/Import")]
        //public async Task<IActionResult> Import([FromForm] IFormFile file)
        //{
        //    if (file == null || file.Length == 0)
        //        return BadRequest("File is required.");

        //    await _service.ImportFromStreamAsync(file.OpenReadStream());
        //    return Ok("Upload successful");
        //}
        /// <summary>
        /// Import health facilities from CSV file
        /// </summary>
        /// <param name="file">CSV file containing health facility data</param>
        /// <returns>Success message</returns>
        [HttpPost("importdatafile")]
        [Consumes("multipart/form-data")]
        //[ProducesResponseType(200)]
        //[ProducesResponseType(400)]
        public async Task<IActionResult> Import(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("File is required.");

            // Validate file type
            var allowedExtensions = new[] { ".csv", ".xlsx", ".xls" };
            var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(fileExtension))
            {
                return BadRequest($"Only {string.Join(", ", allowedExtensions)} files are allowed.");
            }
            //if (!file.FileName.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
            //    return BadRequest("Only CSV files are allowed.");
            // fileSiize validation
            const long maxFileSize = 10 * 1024 * 1024; // 10MB
            if (file.Length > maxFileSize)
            {
                return BadRequest("File size cannot exceed 10MB.");
            }


            try
            {
                using var stream = file.OpenReadStream();
                await _service.ImportFromStreamAsync(stream, file.FileName);
                return Ok(new 
                {
                    message = "Upload successful",
                    filename = file.FileName 
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message+ $"\n {ex.StackTrace}" + $"\n {ex.InnerException}");
                return BadRequest(new
                {
                    message = "Import failed",
                    error = ex.Message,
                    errorException = ex.InnerException + ex.StackTrace + ex.InnerException?.Message
                });
            }
        }

        // An API to export health facilities to CSV

        [HttpGet("export")]
        public async Task<IActionResult> ExportToCsv(
             [FromQuery] double lat,
             [FromQuery] double lng,
             [FromQuery] string county,
             [FromQuery] string facilityType)
        {
            var facilities = await _service.GetNearbyAsync(lat, lng, 10, county, facilityType);

            using var memoryStream = new MemoryStream();
            using (var writer = new StreamWriter(memoryStream))
            using (var csv = new CsvWriter(writer, new CsvConfiguration(CultureInfo.InvariantCulture)))
            {
                csv.WriteRecords(facilities);
                writer.Flush();
                memoryStream.Position = 0;

                return File(memoryStream.ToArray(), "text/csv", "health_facilities_export.csv");
            }
        }

        // An API to calculate distance between two coordinates
        [HttpGet("nearby/GetNearby")]
        public async Task<IActionResult> GetNearby(
            [FromQuery] double lat,
            [FromQuery] double lng,
            [FromQuery] string? county,
            [FromQuery] string facilityType,
            [FromQuery] string? status,
            [FromQuery] string? keyword,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            [FromQuery] string sortBy = "distance",
            [FromQuery] bool ascending = true)
        {
            var (facilities, total) = await _service.GetNearbyWithDistanceAsync(lat, lng, 10, county, facilityType, keyword, status, page, pageSize, sortBy, ascending);
            return Ok(new { total, page, pageSize, items = facilities });
        }

        //a filter API to get distinct values for filters
        [HttpGet("filters/GetFilters")]
        public async Task<IActionResult> GetFilters()
        {
            var filters = await _service.GetDistinctFiltersAsync();
            return Ok(filters);
        }
    }
}
