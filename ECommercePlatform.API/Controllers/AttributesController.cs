using ECommercePlatform.Business.DTOs.Attributes;
using ECommercePlatform.Business.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommercePlatform.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AttributesController : ControllerBase
    {
        private readonly IAttributeService _attributeService;

        public AttributesController(IAttributeService attributeService)
        {
            _attributeService = attributeService;
        }

        // GET: api/attributes
        [HttpGet]
        [Authorize(Roles = "Admin,Manager,Customer")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<AttributeDto>>> GetAll()
        {
            var attributes = await _attributeService.GetAllAsync();
            return Ok(attributes);
        }

        // GET: api/attributes/5
        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Manager,Customer")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<AttributeDto>> GetById(int id)
        {
            var attribute = await _attributeService.GetByIdAsync(id);
            if (attribute == null) return NotFound("Attribute not found.");

            return Ok(attribute);
        }

        // POST: api/attributes?currentUserId=1
        [HttpPost]
        [Authorize(Roles = "Admin,Manager")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<AttributeDto>> Create([FromBody] CreateAttributeDto dto, [FromQuery] long currentUserId)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            try
            {
                var result = await _attributeService.CreateAsync(dto, currentUserId);
                return CreatedAtAction(nameof(GetById), new { id = result.AttributeId }, result);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // PUT: api/attributes/5?currentUserId=1
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Manager")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<AttributeDto>> Update(int id, [FromBody] CreateAttributeDto dto, [FromQuery] long currentUserId)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            try
            {
                var result = await _attributeService.UpdateAsync(id, dto, currentUserId);
                if (result == null) return NotFound("Attribute not found.");

                return Ok(result);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // DELETE: api/attributes/5?currentUserId=1
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin,Manager")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id, [FromQuery] long currentUserId)
        {
            var success = await _attributeService.DeleteAsync(id, currentUserId);
            if (!success) return NotFound("Attribute not found.");

            return Ok(new { message = "Attribute deleted successfully." });
        }
    }
}