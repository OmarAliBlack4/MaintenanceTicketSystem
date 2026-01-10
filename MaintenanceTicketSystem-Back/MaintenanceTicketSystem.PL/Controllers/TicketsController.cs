using MaintenanceTicketSystem.BLL.DTOs.TicketDTOs;
using MaintenanceTicketSystem.BLL.Services.TicketService;
using MaintenanceTicketSystem.DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace MaintenanceTicketSystem.PL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TicketsController : ControllerBase
    {
        private readonly ITicketService _ticketService;

        public TicketsController(ITicketService ticketService)
        {
            _ticketService = ticketService;
        }

        //to get user id
        private Guid CurrentUserId
        {
            get
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userId))
                    throw new UnauthorizedAccessException("User ID not found .");

                return Guid.Parse(userId);
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] TicketStatus? status = null,
            [FromQuery] TicketPriority? priority = null)
        {
            var tickets = await _ticketService.GetAllTicketsAsync(status, priority);
            return Ok(tickets);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var ticket = await _ticketService.GetTicketByIdAsync(id);
            return ticket is null ? NotFound("Ticket not found") : Ok(ticket);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateTicketDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var created = await _ticketService.CreateTicketAsync(dto, CurrentUserId);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPatch("{id}/assign/{engineerId}")]
        public async Task<IActionResult> AssignEngineer(Guid id, Guid engineerId)
        {
            try
            {
                var success = await _ticketService.AssignEngineerAsync(id, engineerId, CurrentUserId);
                return success ? NoContent() : NotFound("Ticket not found");
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPatch("{id}/status")]
        public async Task<IActionResult> ChangeStatus(Guid id, [FromBody] ChangeTicketStatusDto dto)
        {
            try
            {
                var success = await _ticketService.ChangeStatusAsync(id, dto.NewStatus, CurrentUserId);
                return success ? NoContent() : NotFound("Ticket not found");
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("{ticketId}/comments")]
        public async Task<IActionResult> AddComment(Guid ticketId, [FromBody] CreateCommentDto dto)
        {
            try
            {
                var comment = await _ticketService.AddCommentAsync(ticketId, dto, CurrentUserId);
                return Ok(comment);
            }
            catch (KeyNotFoundException ex) { return NotFound(ex.Message); }
            catch (Exception ex) { return StatusCode(500, ex.Message); }
        }

        [HttpPost("{id}/attachments")]
        public async Task<IActionResult> AddAttachment(Guid id, IFormFile file)
        {
            if (file == null || file.Length == 0) return BadRequest("No file was sent");

            try
            {
                var result = await _ticketService.AddAttachmentAsync(id, file, CurrentUserId);
                return Ok(result);
            }
            catch (KeyNotFoundException ex) { return NotFound(ex.Message); }
            catch (Exception ex) { return StatusCode(500, $"Error : {ex.Message}"); }
        }
    }

    public class ChangeTicketStatusDto
    {
        public TicketStatus NewStatus { get; set; }
    }
}