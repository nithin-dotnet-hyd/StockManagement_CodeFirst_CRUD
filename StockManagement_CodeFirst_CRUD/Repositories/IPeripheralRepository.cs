using StockManagement_CodeFirst_CRUD.Models;

namespace StockManagement_CodeFirst_CRUD.Repositories
{
    public interface IPeripheralRepository
    {
        Task<IEnumerable<Peripheral>> GetAllAsync();
        Task<Peripheral> GetByIdAsync(int id);
        Task AddAsync(Peripheral peripheral);
        Task UpdateAsync(Peripheral peripheral);
        Task DeleteAsync(int id);
    }
}
