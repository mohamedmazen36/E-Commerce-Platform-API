using ECommercePlatform.Business.DTOs.ProductVariantAttribute;
using ECommercePlatform.Business.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ECommercePlatform.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductVariantAttributesController : ControllerBase
    {
        private readonly IProductVariantAttributeService _service;

        public ProductVariantAttributesController(
            IProductVariantAttributeService service)
        {
            _service = service;
        }

        // ==================================================
        // GET - Admin, Manager, Customer
        // ==================================================

        // GET: api/ProductVariantAttributes/variant/{variantId}
        [HttpGet("variant/{variantId}")]
        [Authorize(Roles = "Admin,Manager,Customer")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<List<ProductVariantAttributeDto>>>
            GetByVariantId(long variantId)
        {
            if (variantId <= 0)
                return BadRequest("Invalid Variant ID.");

            var result = await _service.GetByVariantIdAsync(variantId);

            return Ok(result);
        }

        // ==================================================
        // POST - Admin, Manager
        // ==================================================

        // POST: api/ProductVariantAttributes
        [HttpPost]
        [Authorize(Roles = "Admin,Manager")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ProductVariantAttributeDto>>
            Create(ProductVariantAttributeRequestDto dto)
        {
            if (dto == null ||
                dto.ProductVariantId <= 0 ||
                dto.AttributeValueId <= 0)
            {
                return BadRequest("Invalid request data.");
            }

            var result = await _service.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetByVariantId),
                new { variantId = result.ProductVariantId },
                result);
        }

        // ==================================================
        // DELETE - Admin, Manager
        // ==================================================

        // DELETE:
        // api/ProductVariantAttributes/variant/{variantId}/attribute/{attributeValueId}
        [HttpDelete(
            "variant/{variantId}/attribute/{attributeValueId}")]
        [Authorize(Roles = "Admin,Manager")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(
            long variantId,
            int attributeValueId)
        {
            if (variantId <= 0 || attributeValueId <= 0)
                return BadRequest("Invalid parameters.");

            var result = await _service.DeleteAsync(
                variantId,
                attributeValueId);

            if (!result)
                return NotFound(
                    "Product variant attribute association not found.");

            return NoContent();
        }
    }
}