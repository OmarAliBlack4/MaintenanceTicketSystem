using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaintenanceTicketSystem.DAL.Models
{
    public class User : IdentityUser<Guid>
    {
        public string FullName { get; set; }

        public ICollection<Ticket> TicketsCreated { get; set; } = new List<Ticket>();

        public ICollection<Ticket> TicketsAssigned { get; set; } = new List<Ticket>();

        public ICollection<TicketComment> CommentsCreated { get; set; } = new List<TicketComment>();

        public ICollection<TicketAttachment> AttachmentsUploaded { get; set; } = new List<TicketAttachment>();

        public ICollection<TicketStatusHistory> StatusHistoriesChanged { get; set; } = new List<TicketStatusHistory>();
    }
}
