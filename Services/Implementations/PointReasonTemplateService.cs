using Reward.Models.DTOs;
using Reward.Models.Entities;
using Reward.Repositories.Interfaces;
using Reward.Services.Interfaces;

namespace Reward.Services.Implementations
{
    public class PointReasonTemplateService : IPointReasonTemplateService
    {
        private readonly IPointReasonTemplateRepository _templateRepository;

        public PointReasonTemplateService(IPointReasonTemplateRepository templateRepository)
        {
            _templateRepository = templateRepository;
        }

        public async Task<List<PointReasonTemplateDto>> GetTemplatesForOperationAsync(int operationType)
        {
            try
            {
                var templates = await _templateRepository.GetTemplatesForOperationAsync(operationType);
                return templates.Select(MapToDto).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"GetTemplatesForOperationAsync Service 錯誤: {ex.Message}");
                throw;
            }
        }

        public async Task<List<PointReasonTemplateDto>> GetAllTemplatesAsync()
        {
            try
            {
                var templates = await _templateRepository.GetTemplatesAsync();
                return templates.Select(MapToDto).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"GetAllTemplatesAsync Service 錯誤: {ex.Message}");
                throw;
            }
        }

        public async Task<PointReasonTemplateDto?> GetTemplateByIdAsync(int id)
        {
            try
            {
                var template = await _templateRepository.GetTemplateByIdAsync(id);
                return template != null ? MapToDto(template) : null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"GetTemplateByIdAsync Service 錯誤: {ex.Message}");
                throw;
            }
        }

        public async Task<PointReasonTemplateDto> CreateTemplateAsync(CreatePointReasonTemplateDto createDto)
        {
            try
            {
                var template = await _templateRepository.CreateTemplateAsync(createDto);
                return MapToDto(template);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"CreateTemplateAsync Service 錯誤: {ex.Message}");
                throw;
            }
        }

        public async Task<PointReasonTemplateDto?> UpdateTemplateAsync(int id, UpdatePointReasonTemplateDto updateDto)
        {
            try
            {
                var template = await _templateRepository.UpdateTemplateAsync(id, updateDto);
                return template != null ? MapToDto(template) : null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"UpdateTemplateAsync Service 錯誤: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> DeleteTemplateAsync(int id)
        {
            try
            {
                return await _templateRepository.DeleteTemplateAsync(id);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"DeleteTemplateAsync Service 錯誤: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> ToggleActiveStatusAsync(int id)
        {
            try
            {
                return await _templateRepository.ToggleActiveStatusAsync(id);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ToggleActiveStatusAsync Service 錯誤: {ex.Message}");
                return false;
            }
        }

        public async Task<(List<PointReasonTemplateDto> Items, int TotalCount)> SearchTemplatesAsync(PointReasonTemplateSearchDto searchDto)
        {
            try
            {
                var (items, totalCount) = await _templateRepository.SearchTemplatesAsync(searchDto);
                var dtos = items.Select(MapToDto).ToList();
                return (dtos, totalCount);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"SearchTemplatesAsync Service 錯誤: {ex.Message}");
                throw;
            }
        }

        private PointReasonTemplateDto MapToDto(PointReasonTemplate template)
        {
            return new PointReasonTemplateDto
            {
                Id = template.Id,
                ReasonText = template.ReasonText,
                OperationType = template.OperationType,
                OperationTypeName = GetOperationTypeName(template.OperationType),
                IsActive = template.IsActive,
                SortOrder = template.SortOrder,
                CreatedAt = template.CreatedAt,
                UpdatedAt = template.UpdatedAt,
                CreatedBy = template.CreatedBy
            };
        }

        private string GetOperationTypeName(int operationType)
        {
            return operationType switch
            {
                1 => "加點",
                2 => "扣點",
                3 => "通用",
                _ => "未知"
            };
        }
    }
}