using JobPortalAPI.Models;

namespace JobPortalAPI.Repositories;

public interface IJobRepository
{
    Task<Job?> GetByIdAsync(int id);
    Task<IEnumerable<Job>> GetAllAsync(int pageNumber, int pageSize, string? titleFilter, string? locationFilter);
    Task<int> GetTotalCountAsync(string? titleFilter, string? locationFilter);
    Task<Job> CreateAsync(Job job);
    Task<Job> UpdateAsync(Job job);
    Task DeleteAsync(int id);
    Task<bool> ExistAsync(int id);
}
