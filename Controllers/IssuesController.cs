using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using IssueTracker.Data;
using IssueTracker.Models;
using IssueTracker.DTOs;

namespace IssueTracker.Controllers;

[ApiController]
[Route("api/[controller]")]
public class IssuesController : ControllerBase
{
    private readonly IssueDbContext _context;

    public IssuesController(IssueDbContext context)
    {
        _context = context;
    }

    // GET: api/issues
    [HttpGet]
    public async Task<ActionResult<IEnumerable<IssueDto>>> GetIssues()
    {
        var issues = await _context.Issues
            .Include(i => i.Comments)
            .Select(i => new IssueDto
            {
                Id = i.Id,
                Title = i.Title,
                Description = i.Description,
                Category = (int)i.Category,
                CategoryName = i.Category.ToString(),
                Status = (int)i.Status,
                StatusName = i.Status.ToString(),
                Priority = (int)i.Priority,
                PriorityName = i.Priority.ToString(),
                AssignedTo = i.AssignedTo,
                CreatedAt = i.CreatedAt,
                UpdatedAt = i.UpdatedAt,
                CommentCount = i.Comments.Count
            })
            .ToListAsync();

        return Ok(issues);
    }

    // GET: api/issues/5
    [HttpGet("{id}")]
    public async Task<ActionResult<IssueDto>> GetIssue(int id)
    {
        var issue = await _context.Issues
            .Include(i => i.Comments)
            .Where(i => i.Id == id)
            .Select(i => new IssueDto
            {
                Id = i.Id,
                Title = i.Title,
                Description = i.Description,
                Category = (int)i.Category,
                CategoryName = i.Category.ToString(),
                Status = (int)i.Status,
                StatusName = i.Status.ToString(),
                Priority = (int)i.Priority,
                PriorityName = i.Priority.ToString(),
                AssignedTo = i.AssignedTo,
                CreatedAt = i.CreatedAt,
                UpdatedAt = i.UpdatedAt,
                CommentCount = i.Comments.Count
            })
            .FirstOrDefaultAsync();

        if (issue == null)
            return NotFound();

        return Ok(issue);
    }

    // POST: api/issues
    [HttpPost]
    public async Task<ActionResult<IssueDto>> CreateIssue(CreateIssueDto dto)
    {
        var issue = new Issue
        {
            Title = dto.Title,
            Description = dto.Description,
            Category = (IssueCategory)dto.Category,
            Status = (IssueStatus)dto.Status,
            Priority = (IssuePriority)dto.Priority,
            AssignedTo = dto.AssignedTo,
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now
        };

        _context.Issues.Add(issue);
        await _context.SaveChangesAsync();

        var result = new IssueDto
        {
            Id = issue.Id,
            Title = issue.Title,
            Description = issue.Description,
            Category = (int)issue.Category,
            CategoryName = issue.Category.ToString(),
            Status = (int)issue.Status,
            StatusName = issue.Status.ToString(),
            Priority = (int)issue.Priority,
            PriorityName = issue.Priority.ToString(),
            AssignedTo = issue.AssignedTo,
            CreatedAt = issue.CreatedAt,
            UpdatedAt = issue.UpdatedAt,
            CommentCount = 0
        };

        return CreatedAtAction(nameof(GetIssue), new { id = issue.Id }, result);
    }

    // PUT: api/issues/5
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateIssue(int id, UpdateIssueDto dto)
    {
        var issue = await _context.Issues.FindAsync(id);
        if (issue == null)
            return NotFound();

        issue.Title = dto.Title;
        issue.Description = dto.Description;
        issue.Category = (IssueCategory)dto.Category;
        issue.Status = (IssueStatus)dto.Status;
        issue.Priority = (IssuePriority)dto.Priority;
        issue.AssignedTo = dto.AssignedTo;
        issue.UpdatedAt = DateTime.Now;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/issues/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteIssue(int id)
    {
        var issue = await _context.Issues.FindAsync(id);
        if (issue == null)
            return NotFound();

        _context.Issues.Remove(issue);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    // GET: api/issues/5/comments
    [HttpGet("{id}/comments")]
    public async Task<ActionResult<IEnumerable<CommentDto>>> GetComments(int id)
    {
        var issue = await _context.Issues.FindAsync(id);
        if (issue == null)
            return NotFound();

        var comments = await _context.IssueComments
            .Where(c => c.IssueId == id)
            .OrderByDescending(c => c.CreatedAt)
            .Select(c => new CommentDto
            {
                Id = c.Id,
                IssueId = c.IssueId,
                Comment = c.Comment,
                CreatedBy = c.CreatedBy,
                CreatedAt = c.CreatedAt
            })
            .ToListAsync();

        return Ok(comments);
    }

    // POST: api/issues/5/comments
    [HttpPost("{id}/comments")]
    public async Task<ActionResult<CommentDto>> CreateComment(int id, CreateCommentDto dto)
    {
        var issue = await _context.Issues.FindAsync(id);
        if (issue == null)
            return NotFound();

        var comment = new IssueComment
        {
            IssueId = id,
            Comment = dto.Comment,
            CreatedBy = dto.CreatedBy,
            CreatedAt = DateTime.Now
        };

        _context.IssueComments.Add(comment);
        await _context.SaveChangesAsync();

        var result = new CommentDto
        {
            Id = comment.Id,
            IssueId = comment.IssueId,
            Comment = comment.Comment,
            CreatedBy = comment.CreatedBy,
            CreatedAt = comment.CreatedAt
        };

        return CreatedAtAction(nameof(GetComments), new { id }, result);
    }

    // DELETE: api/comments/5
    [HttpDelete("comments/{id}")]
    public async Task<IActionResult> DeleteComment(int id)
    {
        var comment = await _context.IssueComments.FindAsync(id);
        if (comment == null)
            return NotFound();

        _context.IssueComments.Remove(comment);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}