using System.ComponentModel.DataAnnotations;

namespace MyStockAPIs.Models
{
    public class ABServiceProvider
    {
        [Key] public int Id { get; set; }

        [Required] public string FacilityType { get; set; } // e.g., hospital, police, car_repair
        [Required] public double Latitude { get; set; }
        [Required] public double Longitude { get; set; }

        // Optional Fields
        public string? Name { get; set; }
        public string? County { get; set; }
        public string? SubCounty { get; set; }
        public string? OperationalStatus { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Website { get; set; }
        public string? Address { get; set; }
        public string? Description { get; set; }
    }
}
