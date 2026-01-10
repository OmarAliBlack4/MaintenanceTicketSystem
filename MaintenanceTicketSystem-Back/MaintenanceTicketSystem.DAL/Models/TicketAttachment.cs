using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaintenanceTicketSystem.DAL.Models
{
    public class TicketAttachment
    {
        public Guid Id { get; set; }

        public Guid TicketId { get; set; }
        public Ticket Ticket { get; set; } = default!;

        public string FileName { get; set; } = default!;
        public string FileType { get; set; } = default!;
        public long FileSize { get; set; }
        public string FilePath { get; set; } = default!;

        public DateTime UploadedAt { get; set; }

        public Guid UploadedByUserId { get; set; }
        public User UploadedByUser { get; set; } = default!;
    }

}
