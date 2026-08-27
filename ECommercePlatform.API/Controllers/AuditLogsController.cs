using ECommercePlatform.Business.DTOs.AuditLogs;
using ECommercePlatform.Business.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommercePlatform.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuditLogsController : ControllerBase
    {
        private readonly IAuditLogService _auditLogService;

        public AuditLogsController(IAuditLogService auditLogService)
        {
            _auditLogService = auditLogService;
        }

        // GET: api/auditlogs
        [HttpGet]
        [Authorize(Roles = "Admin,Manager")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<AuditLogDto>>> GetAll()
        {
            var logs = await _auditLogService.GetAllAsync();

            if (logs.Count == 0)
            {
                return NotFound("No Audit Logs Found!");
            }

            return Ok(logs);
        }

        // GET: api/auditlogs/1
        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Manager")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<AuditLogDto>> GetById(long id)
        {
            var log = await _auditLogService.GetByIdAsync(id);

            if (log == null)
            {
                return NotFound("Audit Log not found.");
            }

            return Ok(log);
        }

        // GET: api/auditlogs/entity/User/1
        [HttpGet("entity/{entityName}/{entityId}")]
        [Authorize(Roles = "Admin,Manager")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<AuditLogDto>>> GetByEntity(string entityName, long entityId)
        {
            var logs = await _auditLogService.GetByEntityAsync(entityName, entityId);

            if (logs.Count == 0)
            {
                return NotFound($"No logs found for entity '{entityName}' with ID {entityId}.");
            }

            return Ok(logs);
        }
    }
}