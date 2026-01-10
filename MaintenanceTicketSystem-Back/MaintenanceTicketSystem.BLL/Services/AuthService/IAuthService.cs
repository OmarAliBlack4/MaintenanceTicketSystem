using MaintenanceTicketSystem.BLL.DTOs.AuthDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaintenanceTicketSystem.BLL.Services.AuthService
{
    public interface IAuthService
    {
        Task RegisterAsync(RegisterDto dto);
        Task<string> LoginAsync(LoginDto dto);
        Task<List<UserSummaryDto>> GetAllUsersAsync();

    }
}
