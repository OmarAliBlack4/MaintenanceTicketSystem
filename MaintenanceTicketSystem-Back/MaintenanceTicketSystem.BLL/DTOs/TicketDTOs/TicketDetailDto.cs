using MaintenanceTicketSystem.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaintenanceTicketSystem.BLL.DTOs.TicketDTOs
{
    public class TicketDetailDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public TicketStatus Status { get; set; }
        public TicketPriority Priority { get; set; }
        public string CreatedByName { get; set; } = null!;
        public string? AssignedEngineerName { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ClosedAt { get; set; }

        public List<StatusHistoryDto> StatusHistory { get; set; } = new();
        public List<CommentDto> Comments { get; set; } = new();
        public List<AttachmentDto> Attachments { get; set; } = new();
    }
}
