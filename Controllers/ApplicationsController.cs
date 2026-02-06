using JobPortalAPI.DTOs;
using JobPortalAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace JobPortalAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ApplicationsController : ControllerBase
{
    private readonly IApplicationService _applicationService;

    public ApplicationsController(IApplicationService applicationService)
    {
        _applicationService = applicationService;
    }

    [Authorize(Roles = "Candidate")]
    [HttpPost("{jobId}")]
    public async Task<ActionResult<ApplicationResponse>> ApplyForJob(int jobId)
    {
        var candidateId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
        var result = await _applicationService.ApplyForJobAsync(jobId, candidateId);
        if (result == null)
            return BadRequest("Job not found, not approved, or you have already applied");

        return CreatedAtAction(nameof(GetApplicationById), new { id = result.Id }, result);
    }

    [Authorize(Roles = "Employer")]
    [HttpGet("job/{jobId}")]
    public async Task<ActionResult<IEnumerable<ApplicationResponse>>> GetApplicationsByJob(int jobId)
    {
        var applications = await _applicationService.GetApplicationsByJobIdAsync(jobId);
        return Ok(applications);
    }

    [Authorize(Roles = "Candidate")]
    [HttpGet("my")]
    public async Task<ActionResult<IEnumerable<ApplicationResponse>>> GetMyApplications()
    {
        var candidateId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
        var applications = await _applicationService.GetApplicationsByCandidateIdAsync(candidateId);
        return Ok(applications);
    }

    [Authorize(Roles = "Candidate")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> WithdrawApplication(int id)
    {
        var candidateId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
        var result = await _applicationService.WithdrawApplicationAsync(id, candidateId);
        if (!result)
            return NotFound("Application not found or you don't have permission to withdraw it");

        return NoContent();
    }

    [HttpGet("{id}")]
    [Authorize]
    private async Task<ActionResult<ApplicationResponse>> GetApplicationById(int id)
    {
        var application = await _applicationService.GetApplicationByIdAsync(id);
        if (application == null)
            return NotFound("Application not found");

        return Ok(application);
    }
}
