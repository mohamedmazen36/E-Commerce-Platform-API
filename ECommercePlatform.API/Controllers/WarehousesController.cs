using ECommercePlatform.Business.DTOs.Warehouses;
using ECommercePlatform.Business.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommercePlatform.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin,Manager")]
    public class WarehousesController : ControllerBase
    {
        private readonly IWarehouseService _warehouseService;

        public WarehousesController(IWarehouseService warehouseService)
        {
            _warehouseService = warehouseService;
        }

        // GET: api/warehouses
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<WarehouseDto>>> GetAll()
        {
            var warehouses = await _warehouseService.GetAllAsync();
            return Ok(warehouses);
        }

        // GET: api/warehouses/1
        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<WarehouseDto>> GetById(int id)
        {
            if (id <= 0)
                return BadRequest("Invalid Warehouse ID.");

            var warehouse = await _warehouseService.GetByIdAsync(id);

            if (warehouse == null)
                return NotFound("Warehouse not found.");

            return Ok(warehouse);
        }

        // GET: api/warehouses/code/WH-001
        [HttpGet("code/{code}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<WarehouseDto>> GetByCode(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
                return BadRequest("Invalid Warehouse Code.");

            var warehouse = await _warehouseService.GetByCodeAsync(code);

            if (warehouse == null)
                return NotFound("Warehouse not found.");

            return Ok(warehouse);
        }

        // POST: api/warehouses
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<WarehouseDto>> Create(
            [FromBody] WarehouseRequestDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _warehouseService.AddAsync(dto);

            if (result == null)
                return BadRequest(
                    "Failed to create warehouse. Code may already exist or data is invalid.");

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.WarehouseId },
                result);
        }

        // PUT: api/warehouses/1
        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] WarehouseRequestDto dto)
        {
            if (id <= 0)
                return BadRequest("Invalid Warehouse ID.");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _warehouseService.UpdateAsync(id, dto);

            if (!result)
                return NotFound(
                    "Warehouse not found or code already in use.");

            return Ok(new
            {
                message = "Warehouse updated successfully."
            });
        }

        // DELETE: api/warehouses/1
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
                return BadRequest("Invalid Warehouse ID.");

            var result = await _warehouseService.DeleteAsync(id);

            if (!result)
                return NotFound("Warehouse not found.");

            return Ok(new
            {
                message = "Warehouse deleted successfully."
            });
        }
    }
}