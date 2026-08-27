using ECommercePlatform.Business.DTOs.NewFoldeProductCategoriesr;
using ECommercePlatform.Business.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommercePlatform.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductCategoriesController : ControllerBase
    {
        private readonly IProductCategoryService _service;

        public ProductCategoriesController(
            IProductCategoryService service)
        {
            _service = service;
        }

        // GET - Admin, Manager, Customer
        [HttpGet]
        [Authorize(Roles = "Admin,Manager,Customer")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<ProductCategoryResponseDto>>> GetAll()
        {
            var result = await _service.GetAllAsync();

            return Ok(result);
        }

        [HttpGet("{productId:long}/{categoryId:int}")]
        [Authorize(Roles = "Admin,Manager,Customer")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ProductCategoryResponseDto>> GetById(
            long productId,
            int categoryId)
        {
            if (productId <= 0 || categoryId <= 0)
                return BadRequest(
                    "Invalid Product ID or Category ID.");

            var result = await _service.GetByIdAsync(
                productId,
                categoryId);

            if (result == null)
                return NotFound(
                    "Product category relationship not found.");

            return Ok(result);
        }

        // POST - Admin, Manager
        [HttpPost]
        [Authorize(Roles = "Admin,Manager")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ProductCategoryResponseDto>> Create(
            [FromBody] CreateProductCategoryDto dto)
        {
            if (dto == null)
                return BadRequest("Request data is required.");

            if (dto.ProductId <= 0)
                return BadRequest("Invalid Product ID.");

            if (dto.CategoryId <= 0)
                return BadRequest("Invalid Category ID.");

            try
            {
                var result = await _service.CreateAsync(dto);

                return CreatedAtAction(
                    nameof(GetById),
                    new
                    {
                        productId = result.ProductId,
                        categoryId = result.CategoryId
                    },
                    result);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
        }

        // PUT - Admin, Manager
        [HttpPut("{productId:long}/{categoryId:int}")]
        [Authorize(Roles = "Admin,Manager")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(
            long productId,
            int categoryId,
            [FromBody] UpdateProductCategoryDto dto)
        {
            if (productId <= 0 || categoryId <= 0)
                return BadRequest(
                    "Invalid Product ID or Category ID.");

            if (dto == null)
                return BadRequest("Request data is required.");

            var result = await _service.UpdateAsync(
                productId,
                categoryId,
                dto);

            if (!result)
                return NotFound(
                    "Product category relationship not found.");

            return Ok(new
            {
                message = "Product category updated successfully."
            });
        }

        // DELETE - Admin, Manager
        [HttpDelete("{productId:long}/{categoryId:int}")]
        [Authorize(Roles = "Admin,Manager")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(
            long productId,
            int categoryId)
        {
            if (productId <= 0 || categoryId <= 0)
                return BadRequest(
                    "Invalid Product ID or Category ID.");

            var result = await _service.DeleteAsync(
                productId,
                categoryId);

            if (!result)
                return NotFound(
                    "Product category relationship not found.");

            return Ok(new
            {
                message = "Product category deleted successfully."
            });
        }
    }
}

