using Reward.Models.Entities;
using Reward.Models.DTOs;

namespace Reward.Repositories.Interfaces
{
    public interface IPointReasonTemplateRepository
    {
        Task<List<PointReasonTemplate>> GetTemplatesAsync(int? operationType = null, bool? isActive = null);
        Task<List<PointReasonTemplate>> GetTemplatesForOperationAsync(int operationType);
        Task<PointReasonTemplate?> GetTemplateByIdAsync(int id);
        Task<PointReasonTemplate> CreateTemplateAsync(CreatePointReasonTemplateDto createDto);
        Task<PointReasonTemplate?> UpdateTemplateAsync(int id, UpdatePointReasonTemplateDto updateDto);
        Task<bool> DeleteTemplateAsync(int id);
        Task<bool> ToggleActiveStatusAsync(int id);
        Task<(List<PointReasonTemplate> Items, int TotalCount)> SearchTemplatesAsync(PointReasonTemplateSearchDto searchDto);
    }
}