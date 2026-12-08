using Dayline.Api.Dtos;

namespace Dayline.Api.Services;

public interface IStoolLogService
{
    Task<IEnumerable<StoolLogDto>> GetStoolLogsByUserIdAsync(string userId);
    Task<StoolLogDto> AddStoolLogAsync(StoolLogRequestDto stoolLogRequestDto, string userId);
    Task<StoolLogDto> GetStoolLogByIdAsync(Guid stoolLogId, string userId);
    Task<StoolLogDto> UpdateStoolLogAsync(StoolLogRequestDto stoolLogRequestDto, string userId, Guid stoolLogId);
}
