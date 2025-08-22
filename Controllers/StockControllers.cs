using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using MyStockAPIs.CustomMappers;
using MyStockAPIs.Data;
using MyStockAPIs.DTOs;
using MyStockAPIs.Interfaces;

namespace MyStockAPIs.Controllers
{
    //[Route("api/[controller]")]
    [Route("api/v2/stock")]
    [ApiController]
    public class StockControllers:ControllerBase
    {
        private readonly ApplicationDBContext _context;
        private readonly IStockRepository _stockRepository;
        public StockControllers(ApplicationDBContext context, IStockRepository stockRepository)
        {
            _context = context;
            _stockRepository= stockRepository;

        }

        // making our endpoint 1
        //POST stocks endpoint
       [ HttpPost("CreateStock")]
       public async Task<IActionResult>  CreateStock([FromBody] CreateStockRequestDto stockDto)
        {
            var stockModel = stockDto.ToStockFromCreateRequestDto();
            await _context.Stocks.AddAsync(stockModel);
            await _context.SaveChangesAsync();
            // Option 1: Return a custom string message
           // return Ok($"Stock Created as: {stockModel.Symbol}, Price: {stockModel.Purchase}");

            // Option 2: Return a structured object (better for APIs)
             return Ok(new { message = "Stock Created", stock = stockModel });
            // REST best Practices recommends returning the id of the Stock you just created..so we can always be sure to create any POST API with a GetById :
            // return CreatedAtAction(nameof(GetStockById), new {id=stockModel.Id},stockModel.ToStockDto());

        }


        //Get all stocks
        [HttpGet("GetAllStocks")]
        public async Task<IActionResult> GetAllStocks() 
        {
            //var myStocks = _context.Stocks.ToList()
            //var myStocks = await _context.Stocks.ToListAsync();
            var myStocks=await _stockRepository.GetAllAsync(); // using our repository to get all stocks
            var stockDto= myStocks.Select(s => s.ToStockDto()); // now changed to use DTOs with our custom mapper...
            return Ok(stockDto); // mystocks already has been converted to DTOs using toStockDto() extension method
        }

        //Get stock by id
        [HttpGet("GetStockById/{id}")]
        public async Task<IActionResult> GetStockById([FromRoute] int id)
        {
            var singleStock = await _context.Stocks.FindAsync(id);
            if(singleStock==null)
            {
                return NotFound(); // a form of IActionResult
            }
            return Ok(singleStock.ToStockDto()); 
        }

        // Update stock by id
        [HttpPut("UpdateStock/{id}")]
        public async Task<IActionResult> UpdateStockById([FromRoute] int id, [FromBody] UpdateStockRequestDto UpdateDto)
        {
            var stockModel = await _context.Stocks.FirstOrDefaultAsync(x => x.Id == id);
            if (stockModel==null)
            {
                return NotFound("That stock Id doesn't exist");
            }
            stockModel.Symbol = UpdateDto.Symbol;
            stockModel.CompanyName = UpdateDto.CompanyName;
            stockModel.Purchase = UpdateDto.Purchase;
            stockModel.LastDividend = UpdateDto.LastDividend;
            stockModel.Industry = UpdateDto.Industry;
            stockModel.MarketCap = UpdateDto.MarketCap;

            await _context.SaveChangesAsync();
            // Option 1: Return the stockModel
            ////return Ok(stockModel.ToStockDto());
            
            // Option 2: Return a structured object (better for APIs)
            return Ok(new {
                message = "Stock Updated",
                stock = stockModel.ToStockDto() 
            });


        }
        // Delete Endpoint
        [HttpDelete]
        [Route("DeleteStockById/{id}")] // this is the same as [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStockById([FromRoute] int id)
        {
            var stockModel = await _context.Stocks.FirstOrDefaultAsync(x => x.Id == id);
            if (stockModel == null)
            {
                return NotFound(new { message="This stockId wasn't found", stockId=id});
            }
            _context.Stocks.Remove(stockModel); //never add Async to RemoveAsync, it is not an async method, because it is not an IO operation, it is a memory operation
            await _context.SaveChangesAsync();
            // Option 1: Return a custom string message
            // return NoContent(); // No content to return, but the deletion was successful

            // return Ok($"Stock with Id: {id} has been deleted");
            // Option 2: Return a structured object (better for APIs)
            return Ok(new { message = "Stock Deleted", stockId = id });

            // return Ok("Stock has been deleted");
        }

    }
}
