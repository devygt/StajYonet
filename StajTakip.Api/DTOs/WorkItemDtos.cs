using System.ComponentModel.DataAnnotations;
using StajTakip.Api.Models;

namespace StajTakip.Api.DTOs;

public class CreateWorkItemRequest
{
    [Required]
    [MaxLength(150)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string? Description { get; set; }

    public DateTime? DueDate { get; set; }

    [Range(1, int.MaxValue)]
    public int InternId { get; set; }
}

public class UpdateWorkItemRequest
{
    [Required]
    [MaxLength(150)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string? Description { get; set; }

    public DateTime? DueDate { get; set; }

    [Range(1, int.MaxValue)]
    public int InternId { get; set; }
}

public class UpdateWorkItemStatusRequest
{
    public WorkItemStatus Status { get; set; }
}

public class WorkItemResponse
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public WorkItemStatus Status { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? DueDate { get; set; }

    public int InternId { get; set; }

    public string InternName { get; set; } = string.Empty;
}
