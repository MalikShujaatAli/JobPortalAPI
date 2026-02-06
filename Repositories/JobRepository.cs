using JobPortalAPI.Data;
using JobPortalAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace JobPortalAPI.Repositories;

public class JobRepository : IJobRepository
{
    private readonly ApplicationDbContext _context;

    public JobRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Job?> GetByIdAsync(int id)
    {
        return await _context.Jobs
            .Include(j => j.Employer)
            .FirstOrDefaultAsync(j => j.Id == id);
    }

    public async Task<IEnumerable<Job>> GetAllAsync(int pageNumber, int pageSize, string? titleFilter, string? locationFilter)
    {
        var query = _context.Jobs
            .Include(j => j.Employer)
            .Where(j => j.IsApproved)
            .AsQueryable();

        if (!string.IsNullOrEmpty(titleFilter))
        {
            query = query.Where(j => j.Title.Contains(titleFilter));
        }

        if (!string.IsNullOrEmpty(locationFilter))
        {
            query = query.Where(j => j.Location.Contains(locationFilter));
        }

        return await query
            .OrderByDescending(j => j.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }

    public async Task<int> GetTotalCountAsync(string? titleFilter, string? locationFilter)
    {
        var query = _context.Jobs
            .Where(j => j.IsApproved)
            .AsQueryable();

        if (!string.IsNullOrEmpty(titleFilter))
        {
            query = query.Where(j => j.Title.Contains(titleFilter));
        }

        if (!string.IsNullOrEmpty(locationFilter))
        {
            query = query.Where(j => j.Location.Contains(locationFilter));
        }

        return await query.CountAsync();
    }

    public async Task<Job> CreateAsync(Job job)
    {
        _context.Jobs.Add(job);
        await _context.SaveChangesAsync();
        return job;
    }

    public async Task<Job> UpdateAsync(Job job)
    {
        _context.Jobs.Update(job);
        await _context.SaveChangesAsync();
        return job;
    }

    public async Task DeleteAsync(int id)
    {
        var job = await _context.Jobs.FindAsync(id);
        if (job != null)
        {
            _context.Jobs.Remove(job);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<bool> ExistAsync(int id)
    {
        return await _context.Jobs.AnyAsync(j => j.Id == id);
    }
}
