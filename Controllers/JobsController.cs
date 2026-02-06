using JobPortalAPI.DTOs;
using JobPortalAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace JobPortalAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class JobsController : ControllerBase
{
    private readonly IJobService _jobService;

    public JobsController(IJobService jobService)
    {
        _jobService = jobService;
    }

    [HttpGet]
    public async Task<ActionResult<PaginatedJobResponse>> GetAll(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? title = null,
        [FromQuery] string? location = null)
    {
        if (pageNumber < 1 || pageSize < 1)
            return BadRequest("Page number and size must be greater than 0");

        var result = await _jobService.GetAllJobsAsync(pageNumber, pageSize, title, location);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<JobResponse>> GetById(int id)
    {
        var job = await _jobService.GetJobByIdAsync(id);
        if (job == null)
            return NotFound("Job not found");

        return Ok(job);
    }

    [Authorize(Roles = "Employer")]
    [HttpPost]
    public async Task<ActionResult<JobResponse>> Create([FromBody] CreateJobRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var employerId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
        var job = await _jobService.CreateJobAsync(request, employerId);
        return CreatedAtAction(nameof(GetById), new { id = job.Id }, job);
    }

    [Authorize(Roles = "Employer")]
    [HttpPut("{id}")]
    public async Task<ActionResult<JobResponse>> Update(int id, [FromBody] UpdateJobRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var employerId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
        var job = await _jobService.UpdateJobAsync(id, request, employerId);
        if (job == null)
            return NotFound("Job not found or you don't have permission to update it");

        return Ok(job);
    }

    [Authorize(Roles = "Employer")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var employerId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
        var result = await _jobService.DeleteJobAsync(id, employerId);
        if (!result)
            return NotFound("Job not found or you don't have permission to delete it");

        return NoContent();
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id}/approve")]
    public async Task<IActionResult> ApproveJob(int id)
    {
        var result = await _jobService.ApproveJobAsync(id);
        if (!result)
            return NotFound("Job not found");

        return NoContent();
    }
}
