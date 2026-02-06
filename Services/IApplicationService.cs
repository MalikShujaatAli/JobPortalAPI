using JobPortalAPI.DTOs;

namespace JobPortalAPI.Services;

public interface IApplicationService
{
    Task<ApplicationResponse?> GetApplicationByIdAsync(int id);
    Task<IEnumerable<ApplicationResponse>> GetApplicationsByJobIdAsync(int jobId);
    Task<IEnumerable<ApplicationResponse>> GetApplicationsByCandidateIdAsync(int candidateId);
    Task<ApplicationResponse?> ApplyForJobAsync(int jobId, int candidateId);
    Task<bool> WithdrawApplicationAsync(int id, int candidateId);
}
