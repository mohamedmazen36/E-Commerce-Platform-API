using ECommercePlatform.Business.DTOs.Inventory;
using ECommercePlatform.Business.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommercePlatform.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InventoryController : ControllerBase
    {
        private readonly IInventoryService _service;

        public InventoryController(IInventoryService service)
        {
            _service = service;
        }

        // ==================================================
        // GET - Admin, Manager, Customer
        // ==================================================

        // GET: api/inventory/1
        [HttpGet("{id:long}")]
        [Authorize(Roles = "Admin,Manager,Customer")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<InventoryDto>> GetById(long id)
        {
            if (id <= 0)
                return BadRequest("Invalid Inventory ID.");

            var inventory = await _service.GetByIdAsync(id);

            if (inventory == null)
                return NotFound("Inventory record not found.");

            return Ok(inventory);
        }

        // GET: api/inventory/variant/10
        [HttpGet("variant/{variantId:long}")]
        [Authorize(Roles = "Admin,Manager,Customer")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<List<InventoryDto>>> GetByVariantId(
            long variantId)
        {
            if (variantId <= 0)
                return BadRequest("Invalid Product Variant ID.");

            var result = await _service.GetByVariantIdAsync(variantId);

            return Ok(result);
        }

        // GET: api/inventory/variant/10/warehouse/2
        [HttpGet("variant/{variantId:long}/warehouse/{warehouseId:int}")]
        [Authorize(Roles = "Admin,Manager,Customer")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<InventoryDto>> GetByVariantAndWarehouse(
            long variantId,
            int warehouseId)
        {
            if (variantId <= 0 || warehouseId <= 0)
                return BadRequest(
                    "Invalid Product Variant ID or Warehouse ID.");

            var inventory =
                await _service.GetByVariantAndWarehouseAsync(
                    variantId,
                    warehouseId);

            if (inventory == null)
                return NotFound(
                    "Inventory record not found for the specified variant and warehouse.");

            return Ok(inventory);
        }

        // ==================================================
        // POST - Admin, Manager
        // ==================================================

        // POST: api/inventory
        [HttpPost]
        [Authorize(Roles = "Admin,Manager")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<InventoryDto>> Create(
            [FromBody] InventoryRequestDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _service.AddAsync(dto);

            if (result == null)
                return BadRequest(
                    "Failed to create inventory record. Ensure valid quantities (0 <= Reserved <= Hand), valid ReorderLevel, and unique Variant-Warehouse pair.");

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.InventoryId },
                result);
        }

        // ==================================================
        // PUT - Admin, Manager
        // ==================================================

        // PUT: api/inventory/1
        [HttpPut("{id:long}")]
        [Authorize(Roles = "Admin,Manager")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(
            long id,
            [FromBody] InventoryRequestDto dto)
        {
            if (id <= 0)
                return BadRequest("Invalid Inventory ID.");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _service.UpdateAsync(id, dto);

            if (!result)
                return NotFound(
                    "Inventory record not found or validation constraints failed.");

            return Ok(new
            {
                message = "Inventory record updated successfully."
            });
        }

        // ==================================================
        // DELETE - Admin, Manager
        // ==================================================

        // DELETE: api/inventory/1
        [HttpDelete("{id:long}")]
        [Authorize(Roles = "Admin,Manager")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(long id)
        {
            if (id <= 0)
                return BadRequest("Invalid Inventory ID.");

            var result = await _service.DeleteAsync(id);

            if (!result)
                return NotFound("Inventory record not found.");

            return Ok(new
            {
                message = "Inventory record deleted successfully."
            });
        }
    }
}