using ECommercePlatform.Business.DTOs.InventoryTransactions;
using ECommercePlatform.Business.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommercePlatform.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InventoryTransactionsController : ControllerBase
    {
        private readonly IInventoryTransactionService _service;

        public InventoryTransactionsController(
            IInventoryTransactionService service)
        {
            _service = service;
        }

        // ==================================================
        // GET ALL - Admin, Manager
        // ==================================================

        [HttpGet]
        [Authorize(Roles = "Admin,Manager")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<InventoryTransactionDto>>> GetAll(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            var items =
                await _service.GetAllAsync(
                    pageNumber,
                    pageSize);

            return Ok(items);
        }

        // ==================================================
        // GET BY ID - Admin, Manager
        // ==================================================

        [HttpGet("{id:long}")]
        [Authorize(Roles = "Admin,Manager")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<InventoryTransactionDto>>
            GetById(long id)
        {
            if (id <= 0)
                return BadRequest("Invalid InventoryTransaction ID.");

            var transaction =
                await _service.GetByIdAsync(id);

            if (transaction == null)
                return NotFound("Inventory transaction not found.");

            return Ok(transaction);
        }

        // ==================================================
        // GET BY INVENTORY ID - Admin, Manager
        // ==================================================

        [HttpGet("inventory/{inventoryId:long}")]
        [Authorize(Roles = "Admin,Manager")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<List<InventoryTransactionDto>>>
            GetByInventoryId(
                long inventoryId,
                [FromQuery] int pageNumber = 1,
                [FromQuery] int pageSize = 10)
        {
            if (inventoryId <= 0)
                return BadRequest("Invalid Inventory ID.");

            var items =
                await _service.GetByInventoryIdAsync(
                    inventoryId,
                    pageNumber,
                    pageSize);

            return Ok(items);
        }

        // ==================================================
        // POST - Admin, Manager
        // ==================================================

        [HttpPost]
        [Authorize(Roles = "Admin,Manager")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<InventoryTransactionDto>> Create(
            [FromBody] InventoryTransactionRequestDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result =
                await _service.AddAsync(dto);

            if (result == null)
                return BadRequest(
                    "Failed to create inventory transaction. " +
                    "Ensure valid InventoryId and Quantity != 0.");

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.InventoryTransactionId },
                result);
        }
    }
}

