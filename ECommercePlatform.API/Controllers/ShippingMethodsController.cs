using ECommercePlatform.Business.DTOs.ShippingMethods;
using ECommercePlatform.Business.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommercePlatform.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin,Manager")]
    public class ShippingMethodsController : ControllerBase
    {
        private readonly IShippingMethodService _shippingMethodService;

        public ShippingMethodsController(
            IShippingMethodService shippingMethodService)
        {
            _shippingMethodService = shippingMethodService;
        }

        // GET: api/shippingmethods
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<ShippingMethodDto>>> GetAll()
        {
            var methods = await _shippingMethodService.GetAllAsync();
            return Ok(methods);
        }

        // GET: api/shippingmethods/1
        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ShippingMethodDto>> GetById(int id)
        {
            if (id <= 0)
                return BadRequest("Invalid Shipping Method ID.");

            var method = await _shippingMethodService.GetByIdAsync(id);

            if (method == null)
                return NotFound("Shipping method not found.");

            return Ok(method);
        }

        // POST: api/shippingmethods
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ShippingMethodDto>> Create(
            [FromBody] ShippingMethodRequestDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _shippingMethodService.AddAsync(dto);

            if (result == null)
                return BadRequest(
                    "Failed to create shipping method. Name may already exist or data (Cost/Days) is invalid.");

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.ShippingMethodId },
                result);
        }

        // PUT: api/shippingmethods/1
        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] ShippingMethodRequestDto dto)
        {
            if (id <= 0)
                return BadRequest("Invalid Shipping Method ID.");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _shippingMethodService.UpdateAsync(id, dto);

            if (!result)
                return NotFound(
                    "Shipping method not found, name already exists, or values are invalid.");

            return Ok(new
            {
                message = "Shipping method updated successfully."
            });
        }

        // DELETE: api/shippingmethods/1
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
                return BadRequest("Invalid Shipping Method ID.");

            var result = await _shippingMethodService.DeleteAsync(id);

            if (!result)
                return NotFound("Shipping method not found.");

            return Ok(new
            {
                message = "Shipping method deleted successfully."
            });
        }
    }
}