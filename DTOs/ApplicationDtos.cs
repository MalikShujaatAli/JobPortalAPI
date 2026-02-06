namespace JobPortalAPI.DTOs;

public class CreateApplicationRequest
{
    public int JobId { get; set; }
}

public class ApplicationResponse
{
    public int Id { get; set; }
    public int JobId { get; set; }
    public string JobTitle { get; set; } = string.Empty;
    public int CandidateId { get; set; }
    public string CandidateName { get; set; } = string.Empty;
    public string CandidateEmail { get; set; } = string.Empty;
    public DateTime AppliedAt { get; set; }
}
