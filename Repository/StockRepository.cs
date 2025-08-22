using Microsoft.EntityFrameworkCore;
using MyStockAPIs.Data;
using MyStockAPIs.Interfaces;
using MyStockAPIs.Models;

namespace MyStockAPIs.Repository
{
    public class StockRepository : IStockRepository
    {
        private readonly ApplicationDBContext _context;

        public StockRepository(ApplicationDBContext context)
        {
            _context = context;
        }
        public Task<List<Stock>> GetAllAsync()
        {
            return _context.Stocks.ToListAsync();
        }
    }
}
