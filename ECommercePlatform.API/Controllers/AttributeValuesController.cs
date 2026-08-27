using ECommercePlatform.Business.DTOs.AttributeValues;
using ECommercePlatform.Business.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommercePlatform.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AttributeValuesController : ControllerBase
    {
        private readonly IAttributeValueService _attributeValueService;

        public AttributeValuesController(IAttributeValueService attributeValueService)
        {
            _attributeValueService = attributeValueService;
        }

        // GET: api/attributevalues
        [HttpGet]
        [Authorize(Roles = "Admin,Manager,Customer")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<AttributeValueDto>>> GetAll()
        {
            var values = await _attributeValueService.GetAllAsync();
            return Ok(values);
        }

        // GET: api/attributevalues/by-attribute/5
        [HttpGet("by-attribute/{attributeId}")]
        [Authorize(Roles = "Admin,Manager,Customer")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<AttributeValueDto>>> GetByAttributeId(int attributeId)
        {
            var values = await _attributeValueService.GetByAttributeIdAsync(attributeId);
            return Ok(values);
        }

        // GET: api/attributevalues/5
        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Manager,Customer")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<AttributeValueDto>> GetById(int id)
        {
            var value = await _attributeValueService.GetByIdAsync(id);
            if (value == null) return NotFound("Attribute value not found.");

            return Ok(value);
        }

        // POST: api/attributevalues?currentUserId=1
        [HttpPost]
        [Authorize(Roles = "Admin,Manager")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<AttributeValueDto>> Create([FromBody] CreateAttributeValueDto dto, [FromQuery] long currentUserId)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            try
            {
                var result = await _attributeValueService.CreateAsync(dto, currentUserId);
                return CreatedAtAction(nameof(GetById), new { id = result.AttributeValueId }, result);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // PUT: api/attributevalues/5?currentUserId=1
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Manager")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<AttributeValueDto>> Update(int id, [FromBody] CreateAttributeValueDto dto, [FromQuery] long currentUserId)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            try
            {
                var result = await _attributeValueService.UpdateAsync(id, dto, currentUserId);
                if (result == null) return NotFound("Attribute value not found.");

                return Ok(result);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // DELETE: api/attributevalues/5?currentUserId=1
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin,Manager")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id, [FromQuery] long currentUserId)
        {
            var success = await _attributeValueService.DeleteAsync(id, currentUserId);
            if (!success) return NotFound("Attribute value not found.");

            return Ok(new { message = "Attribute value deleted successfully." });
        }
    }
}