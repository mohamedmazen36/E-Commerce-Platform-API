using ECommercePlatform.Business.DTOs.Addresses;
using ECommercePlatform.Business.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommercePlatform.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AddressesController : ControllerBase
    {
        private readonly IAddressService _addressService;

        public AddressesController(IAddressService addressService)
        {
            _addressService = addressService;
        }

        // GET: api/addresses
        [HttpGet]
        [Authorize(Roles = "Admin,Manager,Customer")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<AddressDto>>> GetAll()
        {
            var addresses = await _addressService.GetAllAsync();
            return Ok(addresses);
        }

        // GET: api/addresses/user/1
        [HttpGet("user/{userId}")]
        [Authorize(Roles = "Admin,Manager,Customer")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<AddressDto>>> GetUserAddresses(long userId)
        {
            var addresses = await _addressService.GetUserAddressesAsync(userId);
            return Ok(addresses);
        }

        // GET: api/addresses/5
        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Manager,Customer")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<AddressDto>> GetById(long id)
        {
            var address = await _addressService.GetByIdAsync(id);
            if (address == null) return NotFound("Address not found.");

            return Ok(address);
        }

        // POST: api/addresses
        [HttpPost]
        [Authorize(Roles = "Admin,Manager,Customer")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<AddressDto>> Create([FromBody] CreateAddressDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var result = await _addressService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = result.AddressId }, result);
        }

        // PUT: api/addresses/5
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Manager,Customer")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<AddressDto>> Update(long id, [FromBody] CreateAddressDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var result = await _addressService.UpdateAsync(id, dto);
            if (result == null) return NotFound("Address not found.");

            return Ok(result);
        }

        // DELETE: api/addresses/5
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin,Manager,Customer")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(long id)
        {
            var success = await _addressService.DeleteAsync(id);
            if (!success) return NotFound("Address not found.");

            return Ok(new { message = "Address deleted successfully." });
        }
    }
}