using MyStockAPIs.DTOs;
using MyStockAPIs.Models;

namespace MyStockAPIs.CustomMappers
{
    public static class StockMappers // are extension methods so we added static to the class
    {

        //mapper used for StockDto Get requests 
       public static StockDto ToStockDto(this Stock stockModel)
        {
            return new StockDto
            {
                Id = stockModel.Id,
                Symbol = stockModel.Symbol,
                CompanyName = stockModel.CompanyName,
                Purchase = stockModel.Purchase,
                LastDividend = stockModel.LastDividend,
                Industry = stockModel.Industry,
                MarketCap = stockModel.MarketCap

            };
        }

        // mapper for CreateStockDto
        public static Stock ToStockFromCreateRequestDto(this CreateStockRequestDto stockDto)
        {
            return new Stock
            {
                Symbol=stockDto.Symbol,
                CompanyName=stockDto.CompanyName,
                Purchase= stockDto.Purchase,
                LastDividend=stockDto.LastDividend,
                Industry= stockDto.Industry,
                MarketCap= stockDto.MarketCap

            };
        }

        // mapper for UpdateStockDto
        //public static Stock ToStockFromUpdateRequestDto(this UpdateStockRequestDto stockDto, Stock stockModel)
        //{
        //    stockModel.Symbol = stockDto.Symbol;
        //    stockModel.CompanyName = stockDto.CompanyName;
        //    stockModel.Purchase = stockDto.Purchase;
        //    stockModel.LastDividend = stockDto.LastDividend;
        //    stockModel.Industry = stockDto.Industry;
        //    stockModel.MarketCap = stockDto.MarketCap;
        //    return stockModel; // return the updated model
        //}
    }
}
