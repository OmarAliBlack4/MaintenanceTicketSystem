using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaintenanceTicketSystem.BLL.DTOs.AuthDTOs
{
    public class RegisterDto
    {
        [Required(ErrorMessage = "User Name Required")]
        public string UserName { get; set; } = null!;

        [Required(ErrorMessage = "E-mail Required")]
        [EmailAddress(ErrorMessage = "Invaid Email")]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "  Password Required")]
        public string Password { get; set; } = null!;

        public string? FullName { get; set; }
        public string Role { get; set; } = "User";
    }
}
