namespace IssueTracker.DTOs;

public class CreateIssueDto
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int Category { get; set; }
    public int Status { get; set; }
    public int Priority { get; set; }
    public string? AssignedTo { get; set; }
}

public class UpdateIssueDto
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int Category { get; set; }
    public int Status { get; set; }
    public int Priority { get; set; }
    public string? AssignedTo { get; set; }
}

public class IssueDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int Category { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public int Status { get; set; }
    public string StatusName { get; set; } = string.Empty;
    public int Priority { get; set; }
    public string PriorityName { get; set; } = string.Empty;
    public string? AssignedTo { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public int CommentCount { get; set; }
}

public class CreateCommentDto
{
    public string Comment { get; set; } = string.Empty;
    public string? CreatedBy { get; set; }
}

public class CommentDto
{
    public int Id { get; set; }
    public int IssueId { get; set; }
    public string Comment { get; set; } = string.Empty;
    public string? CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
}