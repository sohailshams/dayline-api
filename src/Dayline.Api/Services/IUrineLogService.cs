using Dayline.Api.Dtos;

namespace Dayline.Api.Services;

public interface IUrineLogService
{
    Task<IEnumerable<UrineLogDto>> GetUrineLogsByUserIdAsync(string userId);
    Task<UrineLogDto> AddUrineLogAsync(UrineLogRequestDto urineLogRequestDto, string userId);
}
