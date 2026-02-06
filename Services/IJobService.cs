using JobPortalAPI.DTOs;

namespace JobPortalAPI.Services;

public interface IJobService
{
    Task<JobResponse?> GetJobByIdAsync(int id);
    Task<PaginatedJobResponse> GetAllJobsAsync(int pageNumber = 1, int pageSize = 10, string? title = null, string? location = null);
    Task<JobResponse> CreateJobAsync(CreateJobRequest request, int employerId);
    Task<JobResponse?> UpdateJobAsync(int id, UpdateJobRequest request, int employerId);
    Task<bool> DeleteJobAsync(int id, int employerId);
    Task<bool> ApproveJobAsync(int id);
}
