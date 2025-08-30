using Reward.Models.DTOs;

namespace Reward.Services.Interfaces
{
    public interface IPointReasonTemplateService
    {
        Task<List<PointReasonTemplateDto>> GetTemplatesForOperationAsync(int operationType);
        Task<List<PointReasonTemplateDto>> GetAllTemplatesAsync();
        Task<PointReasonTemplateDto?> GetTemplateByIdAsync(int id);
        Task<PointReasonTemplateDto> CreateTemplateAsync(CreatePointReasonTemplateDto createDto);
        Task<PointReasonTemplateDto?> UpdateTemplateAsync(int id, UpdatePointReasonTemplateDto updateDto);
        Task<bool> DeleteTemplateAsync(int id);
        Task<bool> ToggleActiveStatusAsync(int id);
        Task<(List<PointReasonTemplateDto> Items, int TotalCount)> SearchTemplatesAsync(PointReasonTemplateSearchDto searchDto);
    }
}