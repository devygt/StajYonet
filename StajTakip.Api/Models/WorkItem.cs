using System.ComponentModel.DataAnnotations;

namespace StajTakip.Api.Models;

public class WorkItem
{
    public int Id { get; set; }

    [Required]
    [MaxLength(150)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string? Description { get; set; }

    public WorkItemStatus Status { get; set; }
        = WorkItemStatus.Pending;

    public DateTime CreatedAt { get; set; }
        = DateTime.UtcNow;

    public DateTime? DueDate { get; set; }

    public int InternId { get; set; }

    public Intern? Intern { get; set; }
}
