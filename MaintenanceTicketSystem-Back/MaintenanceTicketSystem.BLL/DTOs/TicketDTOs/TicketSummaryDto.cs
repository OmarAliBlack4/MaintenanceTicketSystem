using MaintenanceTicketSystem.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaintenanceTicketSystem.BLL.DTOs.TicketDTOs
{
    public class TicketSummaryDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = null!;
        public TicketStatus Status { get; set; }
        public TicketPriority Priority { get; set; }
        public string CreatedByName { get; set; } = null!;
        public string? AssignedEngineerName { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
