using System.Collections.Generic;
using System.Threading.Tasks;
using ECommercePlatform.Business.DTOs.OrderStatusHistory;
using ECommercePlatform.Business.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommercePlatform.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrderStatusHistoryController : ControllerBase
{
    private readonly IOrderStatusHistoryService _service;

    public OrderStatusHistoryController(IOrderStatusHistoryService service)
    {
        _service = service;
    }

    // ==================================================
    // GET - Admin, Manager, Customer
    // ==================================================

    [HttpGet("{id:long}")]
    [Authorize(Roles = "Admin,Manager,Customer")]
    [ProducesResponseType(typeof(OrderStatusHistoryDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(long id)
    {
        var history = await _service.GetByIdAsync(id);

        if (history == null)
            return NotFound(new
            {
                message = $"Status history with ID {id} not found."
            });

        return Ok(history);
    }

    [HttpGet("order/{orderId:long}")]
    [Authorize(Roles = "Admin,Manager,Customer")]
    [ProducesResponseType(typeof(List<OrderStatusHistoryDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByOrderId(long orderId)
    {
        var histories = await _service.GetByOrderIdAsync(orderId);

        return Ok(histories);
    }

    // ==================================================
    // POST - Admin, Manager
    // ==================================================

    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    [ProducesResponseType(typeof(OrderStatusHistoryDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create(
        [FromBody] CreateOrderStatusHistoryDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var created = await _service.CreateAsync(dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id = created.OrderStatusHistoryId },
            created);
    }
}