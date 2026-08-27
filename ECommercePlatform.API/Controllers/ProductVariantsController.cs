using ECommercePlatform.Business.DTOs.ProductVariants;
using ECommercePlatform.Business.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommercePlatform.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductVariantsController : ControllerBase
    {
        private readonly IProductVariantService _variantService;

        public ProductVariantsController(IProductVariantService variantService)
        {
            _variantService = variantService;
        }

        // ==================================================
        // GET - Admin, Manager, Customer
        // ==================================================

        [HttpGet]
        [Authorize(Roles = "Admin,Manager,Customer")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<ProductVariantDto>>> GetAll()
        {
            var variants = await _variantService.GetAllAsync();
            return Ok(variants);
        }

        [HttpGet("{id:long}")]
        [Authorize(Roles = "Admin,Manager,Customer")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ProductVariantDto>> GetById(long id)
        {
            if (id <= 0)
                return BadRequest("Invalid Product Variant ID.");

            var variant = await _variantService.GetByIdAsync(id);

            if (variant == null)
                return NotFound("Product variant not found.");

            return Ok(variant);
        }

        [HttpGet("product/{productId:long}")]
        [Authorize(Roles = "Admin,Manager,Customer")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<List<ProductVariantDto>>> GetByProductId(long productId)
        {
            if (productId <= 0)
                return BadRequest("Invalid Product ID.");

            var variants = await _variantService.GetByProductIdAsync(productId);

            return Ok(variants);
        }

        // ==================================================
        // POST - Admin, Manager
        // ==================================================

        [HttpPost]
        [Authorize(Roles = "Admin,Manager")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ProductVariantDto>> Create(
            [FromBody] ProductVariantRequestDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _variantService.AddAsync(dto);

            if (result == null)
                return BadRequest(
                    "Failed to create product variant. Ensure SKU is unique, price >= 0, compareAtPrice >= price, and weight > 0.");

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.ProductVariantId },
                result);
        }

        // ==================================================
        // PUT - Admin, Manager
        // ==================================================

        [HttpPut("{id:long}")]
        [Authorize(Roles = "Admin,Manager")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(
            long id,
            [FromBody] ProductVariantRequestDto dto)
        {
            if (id <= 0)
                return BadRequest("Invalid Product Variant ID.");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _variantService.UpdateAsync(id, dto);

            if (!result)
                return NotFound(
                    "Product variant not found or validation rules failed.");

            return Ok(new
            {
                message = "Product variant updated successfully."
            });
        }

        // ==================================================
        // DELETE - Admin, Manager
        // ==================================================

        [HttpDelete("{id:long}")]
        [Authorize(Roles = "Admin,Manager")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(long id)
        {
            if (id <= 0)
                return BadRequest("Invalid Product Variant ID.");

            var result = await _variantService.DeleteAsync(id);

            if (!result)
                return NotFound("Product variant not found.");

            return Ok(new
            {
                message = "Product variant deleted successfully."
            });
        }
    }
}