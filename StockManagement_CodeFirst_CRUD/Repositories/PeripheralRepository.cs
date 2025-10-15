using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using StockManagement_CodeFirst_CRUD.Models;

namespace StockManagement_CodeFirst_CRUD.Repositories
{
    public class PeripheralRepository : IPeripheralRepository
    {
        private readonly AppDbContext _context;
        public PeripheralRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task AddAsync(Peripheral peripheral)
        {
            await _context.Peripherals.AddAsync(peripheral);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var peri = await GetByIdAsync(id);
            if (peri != null)
            {
                _context.Peripherals.Remove(peri);
            }
            await _context.SaveChangesAsync();

        }

        public async Task<IEnumerable<Peripheral>> GetAllAsync()
        {
            await Task.Delay(1);
            return _context.Peripherals.AsEnumerable();
        }

        public async Task<Peripheral> GetByIdAsync(int id)
        {
            await Task.Delay(1);
            return await _context.Peripherals.FirstOrDefaultAsync(x => x.Id==id);
        }

        public async Task UpdateAsync(Peripheral peripheral)
        {
            _context.Peripherals.Update(peripheral);
            await _context.SaveChangesAsync();

        }
    }
}
