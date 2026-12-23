using Dayline.Api.Models;

namespace Dayline.Api.EntityFramework.Repositories;

public interface IUrineLogRepository
{
    public Task<IEnumerable<UrineLog>> GetUrineLogsByUserIdAsync(string userId);
    public Task<UrineLog> AddUrineLogAsync(UrineLog urineLog);
    public Task<UrineLog?> GetUrineLogByIdAsync(Guid urineLogId, string userId);
    public Task<UrineLog> UpdateUrineLogAsync(UrineLog urineLog);
    public Task<IEnumerable<UrineLog>> GetUrineLogsByDateRangeAsync(string userId, DateTime from, DateTime to);
}
