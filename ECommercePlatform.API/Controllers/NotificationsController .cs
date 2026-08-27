using ECommercePlatform.Business.DTOs.Notifications;
using ECommercePlatform.Business.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommercePlatform.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NotificationsController : ControllerBase
    {
        private readonly INotificationService _service;

        public NotificationsController(INotificationService service)
        {
            _service = service;
        }

        // ==================================================
        // GET USER NOTIFICATIONS - Admin, Manager, Customer
        // ==================================================

        [HttpGet("user/{userId:long}")]
        [Authorize(Roles = "Admin,Manager,Customer")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<List<NotificationDto>>>
            GetUserNotifications(long userId)
        {
            if (userId <= 0)
                return BadRequest("Invalid User ID.");

            var result =
                await _service.GetUserNotificationsAsync(userId);

            return Ok(result);
        }

        // ==================================================
        // GET BY ID - Admin, Manager, Customer
        // ==================================================

        [HttpGet("{notificationId:long}")]
        [Authorize(Roles = "Admin,Manager,Customer")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<NotificationDto>>
            GetById(long notificationId)
        {
            if (notificationId <= 0)
                return BadRequest("Invalid Notification ID.");

            var result =
                await _service.GetNotificationByIdAsync(
                    notificationId);

            if (result == null)
                return NotFound("Notification not found.");

            return Ok(result);
        }

        // ==================================================
        // POST - Admin, Manager
        // ==================================================

        [HttpPost]
        [Authorize(Roles = "Admin,Manager")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<NotificationDto>> Create(
            [FromBody] NotificationRequestDto dto)
        {
            if (dto == null)
                return BadRequest("Request data is required.");

            if (dto.UserId <= 0)
                return BadRequest("Invalid User ID.");

            if (string.IsNullOrWhiteSpace(dto.Title))
                return BadRequest("Title is required.");

            if (string.IsNullOrWhiteSpace(dto.Message))
                return BadRequest("Message is required.");

            var result =
                await _service.CreateNotificationAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new
                {
                    notificationId = result.NotificationId
                },
                result);
        }

        // ==================================================
        // MARK AS READ - Admin, Manager, Customer
        // ==================================================

        [HttpPut("{notificationId:long}/read")]
        [Authorize(Roles = "Admin,Manager,Customer")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult>
            MarkNotificationAsRead(long notificationId)
        {
            if (notificationId <= 0)
                return BadRequest("Invalid Notification ID.");

            var result =
                await _service.MarkNotificationAsReadAsync(
                    notificationId);

            if (!result)
                return NotFound("Notification not found.");

            return NoContent();
        }

        // ==================================================
        // DELETE - Admin, Manager, Customer
        // ==================================================

        [HttpDelete("{notificationId:long}")]
        [Authorize(Roles = "Admin,Manager,Customer")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(
            long notificationId)
        {
            if (notificationId <= 0)
                return BadRequest("Invalid Notification ID.");

            var result =
                await _service.DeleteNotificationAsync(
                    notificationId);

            if (!result)
                return NotFound("Notification not found.");

            return NoContent();
        }
    }
}

