namespace JobPortalAPI.Models;

public class Application
{
    public int Id { get; set; }
    public int JobId { get; set; }
    public int CandidateId { get; set; }
    public DateTime AppliedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public Job Job { get; set; } = null!;
    public User Candidate { get; set; } = null!;
}
