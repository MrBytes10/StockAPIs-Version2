// B:\mytestProjects\MyStockAPIs\Services\ABServiceProviderService.cs

using CsvHelper;
using CsvHelper.Configuration;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using System.Globalization;
using System.Text;
using MyStockAPIs.Models;
using System;
using MyStockAPIs.Data;
using System.Collections;
using System.Security.AccessControl;

namespace MyStockAPIs.Services
{
    public class ABServiceProviderService
    {
        private readonly ApplicationDBContext _db;

        public ABServiceProviderService(ApplicationDBContext db)
        {
            _db = db;
        }

        // method to import facilities from a CSV file        

        // method 3
        public async Task ImportFromStreamAsync(Stream fileStream, string fileName, string? defaultType = null)
        {
            var extension = Path.GetExtension(fileName).ToLowerInvariant();
            var validRecords = new List<ABServiceProvider>();
            var rejected = new List<string>();

            if (extension == ".csv")
            {
                using var reader = new StreamReader(fileStream);
                using var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)
                {
                    HeaderValidated = null,
                    MissingFieldFound = null
                });

                csv.Context.RegisterClassMap<ABServiceProviderMappings>();
                var allRecords = csv.GetRecords<ABServiceProvider>().ToList();

                foreach (var p in allRecords)
                {
                    if (string.IsNullOrWhiteSpace(p.FacilityType))
                        p.FacilityType = defaultType ?? "unknown";

                    if (string.IsNullOrWhiteSpace(p.Name) ||
                        string.IsNullOrWhiteSpace(p.County) ||
                        p.Latitude == 0 || p.Longitude == 0)
                    {
                        rejected.Add($"Invalid CSV entry: {p.Name ?? "[Missing Name]"}, {p.County}, Lat:{p.Latitude}, Lng:{p.Longitude}");
                        continue;
                    }

                    validRecords.Add(p);
                }
            }
            else if (extension == ".xlsx" || extension == ".xls")
            {
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                using var package = new ExcelPackage(fileStream);
                var worksheet = package.Workbook.Worksheets.FirstOrDefault();

                if (worksheet == null)
                    throw new Exception("No worksheet found in Excel file.");

                var rowCount = worksheet.Dimension.Rows;
                for (int row = 2; row <= rowCount; row++) // Skip header
                {
                    try
                    {
                        var name = worksheet.Cells[row, 1].Text?.Trim();
                        var county = worksheet.Cells[row, 2].Text?.Trim();
                        var subCounty = worksheet.Cells[row, 3].Text?.Trim();
                        var facilityType = worksheet.Cells[row, 4].Text?.Trim();
                        var status = worksheet.Cells[row, 5].Text?.Trim();
                        var latitudeText = worksheet.Cells[row, 6].Text?.Trim();
                        var longitudeText = worksheet.Cells[row, 7].Text?.Trim();

                        if (string.IsNullOrWhiteSpace(facilityType))
                            facilityType = defaultType ?? "unknown";

                        if (!double.TryParse(latitudeText, out double lat) ||
                            !double.TryParse(longitudeText, out double lng))
                        {
                            rejected.Add($"Invalid Excel entry (coords): {name}, {county}, Lat:{latitudeText}, Lng:{longitudeText}");
                            continue;
                        }

                        if (string.IsNullOrWhiteSpace(name) ||
                            string.IsNullOrWhiteSpace(county) ||
                            lat == 0 || lng == 0)
                        {
                            rejected.Add($"Invalid Excel entry: {name}, {county}, Lat:{lat}, Lng:{lng}");
                            continue;
                        }

                        validRecords.Add(new ABServiceProvider
                        {
                            Name = name,
                            County = county,
                            SubCounty = subCounty,
                            FacilityType = facilityType,
                            OperationalStatus = status,
                            Latitude = lat,
                            Longitude = lng
                        });
                    }
                    catch (Exception ex)
                    {
                        rejected.Add($"Exception at row {row}: {ex.Message}");
                    }
                }
            }
            else
            {
                throw new NotSupportedException("Unsupported file format.");
            }

            _db.ABServiceProviders.AddRange(validRecords);
            await _db.SaveChangesAsync();

            if (rejected.Any())
            {
                var logPath = Path.Combine(Directory.GetCurrentDirectory(), "logs", $"rejected_{DateTime.Now:yyyyMMddHHmmss}.txt");
                Directory.CreateDirectory(Path.GetDirectoryName(logPath));
                await File.WriteAllLinesAsync(logPath, rejected);
            }
        }



        public double CalculateDistanceKm(double lat1, double lon1, double lat2, double lon2)
        {
            const double R = 6371;
            var dLat = Math.PI / 180 * (lat2 - lat1);
            var dLon = Math.PI / 180 * (lon2 - lon1);
            var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                    Math.Cos(Math.PI / 180 * lat1) * Math.Cos(Math.PI / 180 * lat2) *
                    Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
            var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            return R * c;
        }

        // method for GetNearbyWithDistanceAsync// which retrieves nearby facilities within a specified radius
        public async Task<(List<object> Items, int Total)> GetNearbyWithDistanceAsync(
            double lat, double lng, double radiusKm = 10, // later to  make this configurable
            string county = null, string facilityType = null, string keyword = null, string status = null,
            int page = 1, int pageSize = 20, string sortBy = "distance", bool ascending = true)
        {
            var query = _db.ABServiceProviders.AsQueryable();

            // Apply filters
            if (!string.IsNullOrWhiteSpace(county))
                query = query.Where(f => f.County == county);
            //if (!string.IsNullOrWhiteSpace(facilityType))
            //    query = query.Where(f => f.FacilityType == facilityType);
            //if (!string.IsNullOrWhiteSpace(facilityType))
            //    query = query.Where(f => f.FacilityType.Contains(facilityType, StringComparison.OrdinalIgnoreCase));
            if (!string.IsNullOrWhiteSpace(facilityType))
            {
                query = query.Where(f => f.FacilityType != null &&
                                         f.FacilityType.ToLower().Contains(facilityType.ToLower()));
            }


            if (!string.IsNullOrWhiteSpace(status))
                query = query.Where(f => f.OperationalStatus == status);
            if (!string.IsNullOrWhiteSpace(keyword))
                query = query.Where(f => f.Name.Contains(keyword));

            // Create bounding box filter (approximate distance filter in database)
            // 1 degree latitude ≈ 111 km
            // 1 degree longitude ≈ 111 km * cos(latitude)
            double latDegreeRadius = radiusKm / 111.0;
            double lngDegreeRadius = radiusKm / (111.0 * Math.Cos(lat * Math.PI / 180));

            query = query.Where(f =>
                Math.Abs(f.Latitude - lat) <= latDegreeRadius &&
                Math.Abs(f.Longitude - lng) <= lngDegreeRadius);

            // Get all matching records from database (within bounding box)
            var allRecords = await query.ToListAsync();

            // Calculate exact distances and apply radius filter in memory
            var recordsWithDistance = allRecords
                .Select(f => new
                {
                    Facility = f,
                    DistanceKm = Math.Round(CalculateDistanceKm(lat, lng, f.Latitude, f.Longitude), 2)
                })
                .Where(x => x.DistanceKm <= radiusKm)
                .ToList();

            // Apply sorting
            var sortedRecords = sortBy == "name"
                ? ascending
                    ? recordsWithDistance.OrderBy(x => x.Facility.Name).ToList()
                    : recordsWithDistance.OrderByDescending(x => x.Facility.Name).ToList()
                : ascending
                    ? recordsWithDistance.OrderBy(x => x.DistanceKm).ToList()
                    : recordsWithDistance.OrderByDescending(x => x.DistanceKm).ToList();

            // Apply pagination
            var total = sortedRecords.Count;
            var pagedRecords = sortedRecords
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            // Create result objects
            var result = pagedRecords.Select(x => new
            {
                x.Facility.Id,
                x.Facility.Name,
                x.Facility.County,
                x.Facility.SubCounty,
                x.Facility.FacilityType,
                x.Facility.OperationalStatus,
                x.Facility.Latitude,
                x.Facility.Longitude,
                DistanceKm = x.DistanceKm
            }).ToList<object>();

            return (result, total);
        }

        //public async Task<Dictionary<string, List<string>>> GetDistinctFiltersAsync()
        //{
        //    var counties = await _db.ABServiceProviders.Select(f => f.County).Distinct().ToListAsync();
        //    var types = await _db.ABServiceProviders.Select(f => f.FacilityType).Distinct().ToListAsync();
        //    var statuses = await _db.ABServiceProviders.Select(f => f.OperationalStatus).Distinct().ToListAsync();

        //    return new Dictionary<string, List<string>>
        //    {
        //        ["counties"] = counties,
        //        ["facilityTypes"] = types,
        //        ["statuses"] = statuses
        //    };
        //}
        public async Task<Dictionary<string, List<string>>> GetDistinctFiltersAsync()
        {
            var rawTypes = await _db.ABServiceProviders
                .Where(f => !string.IsNullOrWhiteSpace(f.FacilityType))
                .Select(f => f.FacilityType.Trim())
                .Distinct()
                .ToListAsync();

            return new Dictionary<string, List<string>>
            {
                ["facilityTypes"] = rawTypes.OrderBy(t => t).ToList()
            };
        }


        // // An API to export health facilities//service providers to CSV
        public async Task<IEnumerable> GetNearbyAsync(double lat, double lng, int v, string county, string facilityType)
        {
            //throw new NotImplementedException();
            //method to export all health facilities to CSV
            var query = _db.ABServiceProviders.AsQueryable();
            if (!string.IsNullOrWhiteSpace(county))
                query = query.Where(f => f.County == county);
            if (!string.IsNullOrWhiteSpace(facilityType))
                query = query.Where(f => f.FacilityType == facilityType);
            var facilities = await query.ToListAsync();
            using var memoryStream = new MemoryStream();
            using (var writer = new StreamWriter(memoryStream))
            using (var csv = new CsvWriter(writer, new CsvConfiguration(CultureInfo.InvariantCulture)))
            {
                csv.WriteRecords(facilities);
                writer.Flush();
                memoryStream.Position = 0;
                // Return the CSV file as a byte array
                return memoryStream.ToArray();

            }
        }
    }
}