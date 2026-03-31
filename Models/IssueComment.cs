using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IssueTracker.Models;

[Table("IssueComments")]
public class IssueComment
{
    [Key]
    public int Id { get; set; }

    public int IssueId { get; set; }

    [Required]
    public string Comment { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    [ForeignKey("IssueId")]
    public Issue? Issue { get; set; }
}