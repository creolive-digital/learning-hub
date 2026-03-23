using CreoliveDigital.Application.DTOs.Admin;

namespace CreoliveDigital.Application.Interfaces;

public interface IAdminService
{
    Task<AdminStatsDto> GetStatsAsync();
    Task<IEnumerable<AdminUserDto>> GetUsersAsync();
    Task<bool> UpdateUserRoleAsync(string userId, string role);
}
