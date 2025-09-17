using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EFCorePlayground.Data.Models;

[Table("Issues")]
public class Issue
{
    [Key]
    public int Id { get; set; }

    [MaxLength(25, ErrorMessage = "Title cannot exceed 25 characters.")]
    public required string Title { get; set; }
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool IsResolved { get; set; } = false;

    public IssueCategory Category { get; set; } = IssueCategory.General;

    // Navigation Property - collection of Comments (VIRTUAL for lazy loading!)
    public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();
}

public enum IssueCategory
{
    General,
    Bug,
    FeatureRequest,
    Improvement
}