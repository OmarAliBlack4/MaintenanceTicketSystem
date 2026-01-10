using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaintenanceTicketSystem.DAL.Models
{
    public class TicketStatusHistory
    {
        public Guid Id { get; set; }

        public Guid TicketId { get; set; }
        public Ticket Ticket { get; set; } = default!;

        public TicketStatus OldStatus { get; set; }
        public TicketStatus NewStatus { get; set; }

        public DateTime ChangedAt { get; set; }

        public Guid ChangedByUserId { get; set; }
        public User ChangedByUser { get; set; } = default!;
    }


}
