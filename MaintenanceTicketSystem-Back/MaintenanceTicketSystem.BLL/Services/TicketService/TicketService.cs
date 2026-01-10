using MaintenanceTicketSystem.BLL.DTOs.TicketDTOs;
using MaintenanceTicketSystem.DAL.Context;
using MaintenanceTicketSystem.DAL.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;



namespace MaintenanceTicketSystem.BLL.Services.TicketService
{
    public class TicketService : ITicketService
    {
        private readonly StoreContext _context;

        public TicketService(StoreContext context)
        {
            _context = context;
        }
        public async Task<TicketDetailDto?> GetTicketByIdAsync(Guid id)
        {
            var ticket = await _context.Tickets
                .Include(t => t.CreatedByUser)
                .Include(t => t.AssignedEngineer)
                .Include(t => t.StatusHistory)
                    .ThenInclude(h => h.ChangedByUser)
                .Include(t => t.Comments)
                    .ThenInclude(c => c.CreatedByUser)
                .Include(t => t.Attachments)
                    .ThenInclude(a => a.UploadedByUser)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (ticket == null) return null;

            return new TicketDetailDto
            {
                Id = ticket.Id,
                Title = ticket.Title,
                Description = ticket.Description,
                Status = ticket.Status,
                Priority = ticket.Priority,
                CreatedByName = ticket.CreatedByUser?.FullName ?? ticket.CreatedByUser?.UserName ?? "Not Found",
                AssignedEngineerName = ticket.AssignedEngineer?.FullName ?? ticket.AssignedEngineer?.UserName,
                CreatedAt = ticket.CreatedAt,
                ClosedAt = ticket.ClosedAt,
                StatusHistory = ticket.StatusHistory
                    .OrderBy(h => h.ChangedAt)
                    .Select(h => new StatusHistoryDto
                    {
                        OldStatus = h.OldStatus,
                        NewStatus = h.NewStatus,
                        ChangedAt = h.ChangedAt,
                        ChangedByName = h.ChangedByUser?.FullName ?? h.ChangedByUser?.UserName ?? "Unknown User"
                    }).ToList(),
                Comments = ticket.Comments
                    .OrderBy(c => c.CreatedAt)
                    .Select(c => new CommentDto
                    {
                        Id = c.Id,
                        Content = c.Content,
                        CreatedAt = c.CreatedAt,
                        CreatedByName = c.CreatedByUser?.FullName ?? c.CreatedByUser?.UserName ?? "Not Found"
                    }).ToList(),
                Attachments = ticket.Attachments
                    .OrderBy(a => a.UploadedAt)
                    .Select(a => new AttachmentDto
                    {
                        Id = a.Id,
                        FileName = a.FileName,
                        FilePath = a.FilePath,
                        UploadedAt = a.UploadedAt,
                    }).ToList()
            };
        }

        public async Task<List<TicketSummaryDto>> GetAllTicketsAsync(TicketStatus? status = null, TicketPriority? priority = null)
        {
            var query = _context.Tickets
                .Include(t => t.CreatedByUser)
                .Include(t => t.AssignedEngineer)
                .AsQueryable();

            if (status.HasValue)
                query = query.Where(t => t.Status == status.Value);

            if (priority.HasValue)
                query = query.Where(t => t.Priority == priority.Value);

            var tickets = await query
                .OrderByDescending(t => t.CreatedAt)
                .Select(t => new TicketSummaryDto
                {
                    Id = t.Id,
                    Title = t.Title,
                    Status = t.Status,
                    Priority = t.Priority,
                    CreatedByName = t.CreatedByUser!.FullName ?? t.CreatedByUser!.UserName ?? "Not Found",
                    AssignedEngineerName = t.AssignedEngineer != null
                        ? (t.AssignedEngineer.FullName ?? t.AssignedEngineer.UserName)
                        : null,
                    CreatedAt = t.CreatedAt
                })
                .ToListAsync();

            return tickets;
        }

        public async Task<bool> AssignEngineerAsync(Guid ticketId, Guid engineerId, Guid currentUserId)
        {
            var ticket = await _context.Tickets
                .FirstOrDefaultAsync(t => t.Id == ticketId);

            if (ticket == null)
                return false;

            if (ticket.Status == TicketStatus.Closed)
                throw new InvalidOperationException("Cannot assign engineer to a closed ticket");

            ticket.AssignedEngineerId = engineerId;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ChangeStatusAsync(Guid ticketId, TicketStatus newStatus, Guid currentUserId)
        {
            var ticket = await _context.Tickets
                .FirstOrDefaultAsync(t => t.Id == ticketId);

            if (ticket == null) return false;

            if (!IsValidStatusTransition(ticket.Status, newStatus))
                throw new InvalidOperationException($"Cannot change status from {ticket.Status} to {newStatus}");

            var oldStatus = ticket.Status;
            ticket.Status = newStatus;

            if (newStatus == TicketStatus.Closed)
                ticket.ClosedAt = DateTime.UtcNow;

            var historyEntry = new TicketStatusHistory
            {
                Id = Guid.NewGuid(),
                TicketId = ticketId, 
                OldStatus = oldStatus,
                NewStatus = newStatus,
                ChangedAt = DateTime.UtcNow,
                ChangedByUserId = currentUserId
            };

            try
            {
                _context.Set<TicketStatusHistory>().Add(historyEntry);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new Exception("Ticket not found");
            }
        }
        public async Task<TicketDetailDto> CreateTicketAsync(CreateTicketDto dto, Guid currentUserId)
        {
            var ticket = new Ticket
            {
                Id = Guid.NewGuid(),
                Title = dto.Title,
                Description = dto.Description,
                Priority = dto.Priority,
                Status = TicketStatus.New,
                CreatedByUserId = currentUserId,
                CreatedAt = DateTime.UtcNow,

                StatusHistory = new List<TicketStatusHistory>
                {
                    new TicketStatusHistory
                    {
                        Id = Guid.NewGuid(),
                        OldStatus = TicketStatus.New, 
                        NewStatus = TicketStatus.New,
                        ChangedAt = DateTime.UtcNow,
                        ChangedByUserId = currentUserId
                    }
                }
            };

            _context.Tickets.Add(ticket);
            await _context.SaveChangesAsync();

            var createdTicket = await GetTicketByIdAsync(ticket.Id);
            return createdTicket ?? throw new Exception("Failed to retrieve created ticket");
        }

        public async Task<CommentDto> AddCommentAsync(Guid ticketId, CreateCommentDto dto, Guid currentUserId)
        {
            if (string.IsNullOrWhiteSpace(dto.Content))
                throw new ArgumentException("Comment content cannot be empty");

            var ticket = await _context.Tickets
                .Select(t => new { t.Id, t.Status })
                .FirstOrDefaultAsync(t => t.Id == ticketId);

            if (ticket == null)
                throw new KeyNotFoundException("Ticket not found");

            if (ticket.Status == TicketStatus.Closed)
                throw new InvalidOperationException("Cannot add comments to closed ticket");

            var comment = new TicketComment
            {
                Id = Guid.NewGuid(),
                TicketId = ticketId, 
                Content = dto.Content.Trim(),
                CreatedAt = DateTime.UtcNow,
                CreatedByUserId = currentUserId
            };

            _context.Set<TicketComment>().Add(comment);
            await _context.SaveChangesAsync();

            var user = await _context.Users
                .Where(u => u.Id == currentUserId)
                .Select(u => u.FullName ?? u.UserName)
                .FirstOrDefaultAsync();

            return new CommentDto
            {
                Id = comment.Id,
                Content = comment.Content,
                CreatedAt = comment.CreatedAt,
                CreatedByName = user ?? "Not Found"
            };
        }
        public async Task<AttachmentDto> AddAttachmentAsync(Guid ticketId, IFormFile file, Guid currentUserId)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("file is empty");

            var ticketExists = await _context.Tickets.AnyAsync(t => t.Id == ticketId);
            if (!ticketExists)
                throw new KeyNotFoundException($"Ticket {ticketId} not found");

            var projectRoot = Directory.GetCurrentDirectory();
            var uploadsPath = Path.Combine(projectRoot, "wwwroot", "uploads");

            if (!Directory.Exists(uploadsPath))
                Directory.CreateDirectory(uploadsPath);

            var extension = Path.GetExtension(file.FileName);
            var uniqueFileName = $"{Guid.NewGuid()}{extension}";
            var physicalPath = Path.Combine(uploadsPath, uniqueFileName);

            using (var stream = new FileStream(physicalPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            try
            {
                var attachment = new TicketAttachment
                {
                    Id = Guid.NewGuid(),
                    TicketId = ticketId,
                    FileName = file.FileName,
                    FileType = file.ContentType, 
                    FilePath = $"/uploads/{uniqueFileName}",
                    UploadedAt = DateTime.UtcNow,
                    UploadedByUserId = currentUserId
                };

                _context.TicketAttachments.Add(attachment);
                await _context.SaveChangesAsync();

                return new AttachmentDto
                {
                    Id = attachment.Id,
                    FileName = attachment.FileName,
                    FilePath = attachment.FilePath,
                    UploadedAt = attachment.UploadedAt
                };
            }
            catch (Exception ex)
            {
                if (File.Exists(physicalPath)) File.Delete(physicalPath);
                var realError = ex.InnerException?.Message ?? ex.Message;
                throw new Exception($"Database error: {realError}");
            }
        }

        private bool IsValidStatusTransition(TicketStatus current, TicketStatus next)
        {
            if (current == TicketStatus.New && next == TicketStatus.InProgress)
                return true;

            if (current == TicketStatus.InProgress && next == TicketStatus.Resolved)
                return true;

            if (current == TicketStatus.Resolved && next == TicketStatus.Closed)
                return true;

            return false;
        }


    }
}