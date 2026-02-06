using JobPortalAPI.Models;

namespace JobPortalAPI.Repositories;

public interface IApplicationRepository
{
    Task<Application?> GetByIdAsync(int id);
    Task<IEnumerable<Application>> GetApplicationsByJobIdAsync(int jobId);
    Task<IEnumerable<Application>> GetApplicationsByCandidateIdAsync(int candidateId);
    Task<bool> HasAppliedAsync(int jobId, int candidateId);
    Task<Application> CreateAsync(Application application);
    Task DeleteAsync(int id);
}
