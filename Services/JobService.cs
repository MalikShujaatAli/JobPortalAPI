using JobPortalAPI.DTOs;
using JobPortalAPI.Models;
using JobPortalAPI.Repositories;

namespace JobPortalAPI.Services;

public class JobService : IJobService
{
    private readonly IJobRepository _jobRepository;

    public JobService(IJobRepository jobRepository)
    {
        _jobRepository = jobRepository;
    }

    public async Task<JobResponse?> GetJobByIdAsync(int id)
    {
        var job = await _jobRepository.GetByIdAsync(id);
        if (job == null)
            return null;

        return MapToJobResponse(job);
    }

    public async Task<PaginatedJobResponse> GetAllJobsAsync(int pageNumber = 1, int pageSize = 10, string? title = null, string? location = null)
    {
        var jobs = await _jobRepository.GetAllAsync(pageNumber, pageSize, title, location);
        var totalCount = await _jobRepository.GetTotalCountAsync(title, location);

        return new PaginatedJobResponse
        {
            // Select automatically handles the collection mapping
            Jobs = jobs.Select(MapToJobResponse),
            TotalCount = totalCount,
            PageNumber = pageNumber,
            PageSize = pageSize
        };
    }

    public async Task<JobResponse> CreateJobAsync(CreateJobRequest request, int employerId)
    {
        var job = new Job
        {
            Title = request.Title,
            Description = request.Description,
            Location = request.Location,
            Salary = request.Salary,
            EmployerId = employerId,
            IsApproved = false,
            CreatedAt = DateTime.UtcNow // Ensure timestamp is set if not handled by DB
        };

        // 1. Create the job in the database
        await _jobRepository.CreateAsync(job);

        // 2. Re-fetch the job from the repository.
        // This ensures the Employer navigation property is loaded via .Include()
        // so that EmployerName is not "Unknown" in the response.
        var fullJob = await _jobRepository.GetByIdAsync(job.Id);

        return MapToJobResponse(fullJob ?? job);
    }

    public async Task<JobResponse?> UpdateJobAsync(int id, UpdateJobRequest request, int employerId)
    {
        var job = await _jobRepository.GetByIdAsync(id);

        // Check existence and ownership
        if (job == null || job.EmployerId != employerId)
            return null;

        job.Title = request.Title;
        job.Description = request.Description;
        job.Location = request.Location;
        job.Salary = request.Salary;

        var updatedJob = await _jobRepository.UpdateAsync(job);
        return MapToJobResponse(updatedJob);
    }

    public async Task<bool> DeleteJobAsync(int id, int employerId)
    {
        var job = await _jobRepository.GetByIdAsync(id);
        if (job == null || job.EmployerId != employerId)
            return false;

        await _jobRepository.DeleteAsync(id);
        return true;
    }

    public async Task<bool> ApproveJobAsync(int id)
    {
        var job = await _jobRepository.GetByIdAsync(id);
        if (job == null)
            return false;

        job.IsApproved = true;
        await _jobRepository.UpdateAsync(job);
        return true;
    }

    /// <summary>
    /// Maps a Job entity to a JobResponse DTO.
    /// Added null-safe check for job.Employer to prevent 500 errors.
    /// </summary>
    private static JobResponse MapToJobResponse(Job job)
    {
        return new JobResponse
        {
            Id = job.Id,
            Title = job.Title,
            Description = job.Description,
            Location = job.Location,
            Salary = job.Salary,
            EmployerId = job.EmployerId,
            // Using ?. to avoid NullReferenceException if Employer is not loaded
            EmployerName = job.Employer?.Name ?? "Loading...",
            IsApproved = job.IsApproved,
            CreatedAt = job.CreatedAt
        };
    }
}