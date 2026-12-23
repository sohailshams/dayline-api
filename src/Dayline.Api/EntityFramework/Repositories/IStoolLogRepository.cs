using Dayline.Api.Models;

namespace Dayline.Api.EntityFramework.Repositories;

public interface IStoolLogRepository
{
    public Task<IEnumerable<StoolLog>> GetStoolLogsByUserIdAsync(string userId);
    public Task<StoolLog> AddStoolLogAsync(StoolLog stoolLog);
    public Task<StoolLog?> GetStoolLogByIdAsync(Guid stoolLogId, string userId);
    public Task<StoolLog> UpdateStoolLogAsync(StoolLog stoolLog);
    public Task<IEnumerable<StoolLog>> GetStoolLogsByDateRangeAsync(string userId, DateTime from, DateTime to);
}
