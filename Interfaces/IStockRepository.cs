using MyStockAPIs.Models;

namespace MyStockAPIs.Interfaces
{
    public interface IStockRepository
    {
        Task<List<Stock>> GetAllAsync();
    }
}
