using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NuGet.Versioning;
using StockManagement_CodeFirst_CRUD.Models;
using StockManagement_CodeFirst_CRUD.Repositories;

namespace StockManagement_CodeFirst_CRUD.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PeripheralsController : ControllerBase
    {
        private readonly IPeripheralRepository _repo;

        public PeripheralsController(IPeripheralRepository repo)
        {
            _repo = repo;
        }

        // GET: api/Peripherals
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Peripheral>>> GetPeripherals()
        {
            var peripherals = await _repo.GetAllAsync();
            return Ok(peripherals);
        }

        // GET: api/Peripherals/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Peripheral>> GetPeripheral(int id)
        {
            var peripheral = await _repo.GetByIdAsync(id);

            if (peripheral == null)
            {
                return NotFound();
            }

            return peripheral;
        }

        // PUT: api/Peripherals/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutPeripheral(int id, [FromBody] Peripheral peripheral)
        {
            try
            {
                if (id != peripheral.Id)
                {
                    return BadRequest();
                }
                await _repo.UpdateAsync(peripheral);
                return Ok(peripheral);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }

        // POST: api/Peripherals
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Peripheral>> PostPeripheral(Peripheral peripheral)
        {
            await _repo.AddAsync(peripheral);

            return CreatedAtAction("GetPeripheral", new { id = peripheral.Id }, peripheral);
        }

        // DELETE: api/Peripherals/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePeripheral(int id)
        {
            var peripheral = await _repo.GetByIdAsync(id);
            if (peripheral == null)
            {
                return NotFound();
            }

            await _repo.DeleteAsync(id);
            

            return Ok();
        }

        //private bool PeripheralExists(int id)
        //{
        //    return _repo.Peripherals.Any(e => e.Id == id);


        //}
    }
}
