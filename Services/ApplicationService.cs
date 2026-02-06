using JobPortalAPI.DTOs;
using JobPortalAPI.Models;
using JobPortalAPI.Repositories;

namespace JobPortalAPI.Services;

public class ApplicationService : IApplicationService
{
    private readonly IApplicationRepository _applicationRepository;
    private readonly IJobRepository _jobRepository;

    public ApplicationService(IApplicationRepository applicationRepository, IJobRepository jobRepository)
    {
        _applicationRepository = applicationRepository;
        _jobRepository = jobRepository;
    }

    public async Task<ApplicationResponse?> GetApplicationByIdAsync(int id)
    {
        var application = await _applicationRepository.GetByIdAsync(id);
        if (application == null)
            return null;

        return MapToApplicationResponse(application);
    }

    public async Task<IEnumerable<ApplicationResponse>> GetApplicationsByJobIdAsync(int jobId)
    {
        var applications = await _applicationRepository.GetApplicationsByJobIdAsync(jobId);
        return applications.Select(MapToApplicationResponse);
    }

    public async Task<IEnumerable<ApplicationResponse>> GetApplicationsByCandidateIdAsync(int candidateId)
    {
        var applications = await _applicationRepository.GetApplicationsByCandidateIdAsync(candidateId);
        return applications.Select(MapToApplicationResponse);
    }

    public async Task<ApplicationResponse?> ApplyForJobAsync(int jobId, int candidateId)
    {
        var job = await _jobRepository.GetByIdAsync(jobId);
        if (job == null || !job.IsApproved)
            return null;

        if (await _applicationRepository.HasAppliedAsync(jobId, candidateId))
            return null;

        var application = new Application
        {
            JobId = jobId,
            CandidateId = candidateId
        };

        var createdApplication = await _applicationRepository.CreateAsync(application);
        return MapToApplicationResponse(createdApplication);
    }

    public async Task<bool> WithdrawApplicationAsync(int id, int candidateId)
    {
        var application = await _applicationRepository.GetByIdAsync(id);
        if (application == null || application.CandidateId != candidateId)
            return false;

        await _applicationRepository.DeleteAsync(id);
        return true;
    }

    private static ApplicationResponse MapToApplicationResponse(Application application)
    {
        return new ApplicationResponse
        {
            Id = application.Id,
            JobId = application.JobId,
            JobTitle = application.Job.Title,
            CandidateId = application.CandidateId,
            CandidateName = application.Candidate.Name,
            CandidateEmail = application.Candidate.Email,
            AppliedAt = application.AppliedAt
        };
    }
}
