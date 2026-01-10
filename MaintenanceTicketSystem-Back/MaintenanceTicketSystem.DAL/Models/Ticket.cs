using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaintenanceTicketSystem.DAL.Models
{
    public enum TicketStatus { New, InProgress, Resolved, Closed }
    public enum TicketPriority { Low, Medium, High, Critical }

    public class Ticket
    {
        public Guid Id { get; set; }

        public string Title { get; set; } = default!;
        public string Description { get; set; } = default!;

        public TicketStatus Status { get; set; }
        public TicketPriority Priority { get; set; }

        public Guid CreatedByUserId { get; set; }
        public User CreatedByUser { get; set; } = default!;

        public Guid? AssignedEngineerId { get; set; }
        public User? AssignedEngineer { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? ClosedAt { get; set; }

        public ICollection<TicketStatusHistory> StatusHistory { get; set; } = new List<TicketStatusHistory>();
        public ICollection<TicketComment> Comments { get; set; } = new List<TicketComment>();
        public ICollection<TicketAttachment> Attachments { get; set; } = new List<TicketAttachment>();
    }


}
