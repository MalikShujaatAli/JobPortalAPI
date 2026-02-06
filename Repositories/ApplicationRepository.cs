using JobPortalAPI.Data;
using JobPortalAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace JobPortalAPI.Repositories;

public class ApplicationRepository : IApplicationRepository
{
    private readonly ApplicationDbContext _context;

    public ApplicationRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Application?> GetByIdAsync(int id)
    {
        return await _context.Applications
            .Include(a => a.Job)
            .Include(a => a.Candidate)
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task<IEnumerable<Application>> GetApplicationsByJobIdAsync(int jobId)
    {
        return await _context.Applications
            .Include(a => a.Candidate)
            .Include(a => a.Job)
            .Where(a => a.JobId == jobId)
            .ToListAsync();
    }

    public async Task<IEnumerable<Application>> GetApplicationsByCandidateIdAsync(int candidateId)
    {
        return await _context.Applications
            .Include(a => a.Job)
            .Include(a => a.Candidate)
            .Where(a => a.CandidateId == candidateId)
            .ToListAsync();
    }

    public async Task<bool> HasAppliedAsync(int jobId, int candidateId)
    {
        return await _context.Applications
            .AnyAsync(a => a.JobId == jobId && a.CandidateId == candidateId);
    }

    public async Task<Application> CreateAsync(Application application)
    {
        _context.Applications.Add(application);
        await _context.SaveChangesAsync();
        return application;
    }

    public async Task DeleteAsync(int id)
    {
        var application = await _context.Applications.FindAsync(id);
        if (application != null)
        {
            _context.Applications.Remove(application);
            await _context.SaveChangesAsync();
        }
    }
}
