using MaintenanceTicketSystem.BLL.DTOs.TicketDTOs;
using MaintenanceTicketSystem.DAL.Models;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaintenanceTicketSystem.BLL.Services.TicketService
{
    public interface ITicketService
    {
        Task<TicketDetailDto> CreateTicketAsync(CreateTicketDto dto, Guid currentUserId);
        Task<List<TicketSummaryDto>> GetAllTicketsAsync(TicketStatus? status = null, TicketPriority? priority = null);
        Task<TicketDetailDto?> GetTicketByIdAsync(Guid id);
        Task<bool> AssignEngineerAsync(Guid ticketId, Guid engineerId, Guid currentUserId);
        Task<bool> ChangeStatusAsync(Guid ticketId, TicketStatus newStatus, Guid currentUserId);
        Task<CommentDto> AddCommentAsync(Guid ticketId, CreateCommentDto dto, Guid currentUserId);
        Task<AttachmentDto> AddAttachmentAsync(Guid ticketId, IFormFile file, Guid currentUserId);
    }
}
