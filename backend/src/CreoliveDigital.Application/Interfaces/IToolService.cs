using CreoliveDigital.Application.DTOs.Tools;

namespace CreoliveDigital.Application.Interfaces;

public interface IToolService
{
    Task<IEnumerable<ToolDto>> GetAllToolsAsync();
    Task<IEnumerable<ToolDto>> GetFeaturedToolsAsync();
    Task<ToolDetailDto?> GetToolBySlugAsync(string slug);
    Task<ToolDto> CreateToolAsync(CreateToolDto dto);
    Task<ToolDto?> UpdateToolAsync(int id, CreateToolDto dto);
    Task<bool> DeleteToolAsync(int id);
}
