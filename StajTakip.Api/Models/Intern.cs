using System.ComponentModel.DataAnnotations;

namespace StajTakip.Api.Models;

public class Intern
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Department { get; set; } = string.Empty;

    public DateTime StartDate { get; set; } = DateTime.UtcNow;

    public ICollection<WorkItem> WorkItems { get; set; }
        = new List<WorkItem>();
}
