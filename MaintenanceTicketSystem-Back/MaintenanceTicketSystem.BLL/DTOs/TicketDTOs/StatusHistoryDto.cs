using MaintenanceTicketSystem.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaintenanceTicketSystem.BLL.DTOs.TicketDTOs
{
    public class StatusHistoryDto
    {
        public TicketStatus OldStatus { get; set; }
        public TicketStatus NewStatus { get; set; }
        public DateTime ChangedAt { get; set; }
        public string ChangedByName { get; set; } = null!;
    }
}
