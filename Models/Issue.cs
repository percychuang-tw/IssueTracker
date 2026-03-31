using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IssueTracker.Models;

[Table("Issues")]
public class Issue
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public IssueCategory Category { get; set; }

    public IssueStatus Status { get; set; }

    public IssuePriority Priority { get; set; }

    [MaxLength(100)]
    public string? AssignedTo { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public ICollection<IssueComment> Comments { get; set; } = new List<IssueComment>();
}