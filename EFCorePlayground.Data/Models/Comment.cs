using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EFCorePlayground.Data.Models;

[Table("Comments")]
public class Comment
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(500)]
    public string Content { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Required]
    public string Author { get; set; } = string.Empty;

    // Foreign Key
    public int IssueId { get; set; }

    // Navigation Property - back reference to Issue
    public virtual Issue Issue { get; set; } = null!;
}