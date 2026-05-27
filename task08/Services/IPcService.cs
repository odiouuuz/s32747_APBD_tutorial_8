using task08.DTOs.Requests;
using task08.DTOs.Responses;

namespace task08.Services;

public interface IPcService
{
    Task<IEnumerable<PcListItemDto>> GetAllAsync();
    Task<PcWithComponentsDto?> GetWithComponentsAsync(int id);
    Task<PcListItemDto> CreateAsync(CreatePcDto dto);
    Task<PcListItemDto?> UpdateAsync(int id, UpdatePcDto dto);
    Task<bool> DeleteAsync(int id);
}
