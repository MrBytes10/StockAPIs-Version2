using MyStockAPIs.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyStockAPIs.DTOs
{
    // for a DTO we can use the same class as the model, but what happens is that we leave out the properties that we do not want to expose/return to the client
    public class StockDto
    {
        public int Id { get; set; }
        public string Symbol { get; set; } = string.Empty;
        public string CompanyName { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")] // prevents precision loss, limits to 2 decimal places
        public decimal Purchase { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal LastDividend { get; set; }
        public string Industry { get; set; } = string.Empty;
        //[Column(TypeName = "decimal(18,2)")]
        public long MarketCap { get; set; } // whole value of the company..can be in Trillions, so we set long..not decimal
    }

    // this limits the user to send actually what we need
    public class CreateStockRequestDto
    {
        public string Symbol { get; set; } = string.Empty;
        public string CompanyName { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")] // prevents precision loss, limits to 2 decimal places
        public decimal Purchase { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal LastDividend { get; set; }
        public string Industry { get; set; } = string.Empty;
        //[Column(TypeName = "decimal(18,2)")]
        public long MarketCap { get; set; } // whole value of the company..can be in Trillions, so we set long..not decimal
    }

    public class UpdateStockRequestDto
    {
        public string Symbol { get; set; } = string.Empty;
        public string CompanyName { get; set; } = string.Empty;
        [Column(TypeName = "decimal(18,2)")] // prevents precision loss, limits to 2 decimal places
        public decimal Purchase { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal LastDividend { get; set; }
        public string Industry { get; set; } = string.Empty;
        //[Column(TypeName = "decimal(18,2)")]
        public long MarketCap { get; set; } // whole value of the company..can be in Trillions, so we set long..not decimal
    }
}
