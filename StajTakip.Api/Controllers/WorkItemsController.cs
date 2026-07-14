using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StajTakip.Api.Data;
using StajTakip.Api.DTOs;
using StajTakip.Api.Models;

namespace StajTakip.Api.Controllers;

[ApiController]
[Route("api/workitems")]
public class WorkItemsController : ControllerBase
{
    private readonly AppDbContext _context;

    public WorkItemsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<WorkItemResponse>>> GetAll(
        [FromQuery] WorkItemStatus? status,
        [FromQuery] int? internId)
    {
        IQueryable<WorkItem> query = _context.WorkItems
            .AsNoTracking()
            .Include(workItem => workItem.Intern);

        if (status.HasValue)
        {
            query = query.Where(workItem =>
                workItem.Status == status.Value);
        }

        if (internId.HasValue)
        {
            query = query.Where(workItem =>
                workItem.InternId == internId.Value);
        }

        List<WorkItemResponse> workItems = await query
            .OrderByDescending(workItem => workItem.CreatedAt)
            .Select(workItem => new WorkItemResponse
            {
                Id = workItem.Id,
                Title = workItem.Title,
                Description = workItem.Description,
                Status = workItem.Status,
                CreatedAt = workItem.CreatedAt,
                DueDate = workItem.DueDate,
                InternId = workItem.InternId,
                InternName = workItem.Intern != null
                    ? workItem.Intern.FullName
                    : string.Empty
            })
            .ToListAsync();

        return Ok(workItems);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<WorkItemResponse>> GetById(int id)
    {
        WorkItemResponse? workItem = await _context.WorkItems
            .AsNoTracking()
            .Where(item => item.Id == id)
            .Select(item => new WorkItemResponse
            {
                Id = item.Id,
                Title = item.Title,
                Description = item.Description,
                Status = item.Status,
                CreatedAt = item.CreatedAt,
                DueDate = item.DueDate,
                InternId = item.InternId,
                InternName = item.Intern != null
                    ? item.Intern.FullName
                    : string.Empty
            })
            .FirstOrDefaultAsync();

        if (workItem is null)
        {
            return NotFound(new
            {
                message = "Görev bulunamadı."
            });
        }

        return Ok(workItem);
    }

    [HttpPost]
    public async Task<ActionResult<WorkItemResponse>> Create(
        CreateWorkItemRequest request)
    {
        Intern? intern = await _context.Interns
            .FindAsync(request.InternId);

        if (intern is null)
        {
            return BadRequest(new
            {
                message = "Belirtilen stajyer bulunamadı."
            });
        }

        WorkItem workItem = new()
        {
            Title = request.Title.Trim(),
            Description = request.Description?.Trim(),
            Status = WorkItemStatus.Pending,
            CreatedAt = DateTime.UtcNow,
            DueDate = request.DueDate,
            InternId = request.InternId
        };

        _context.WorkItems.Add(workItem);
        await _context.SaveChangesAsync();

        WorkItemResponse response = new()
        {
            Id = workItem.Id,
            Title = workItem.Title,
            Description = workItem.Description,
            Status = workItem.Status,
            CreatedAt = workItem.CreatedAt,
            DueDate = workItem.DueDate,
            InternId = workItem.InternId,
            InternName = intern.FullName
        };

        return CreatedAtAction(
            nameof(GetById),
            new { id = workItem.Id },
            response);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        UpdateWorkItemRequest request)
    {
        WorkItem? workItem =
            await _context.WorkItems.FindAsync(id);

        if (workItem is null)
        {
            return NotFound(new
            {
                message = "Görev bulunamadı."
            });
        }

        bool internExists = await _context.Interns
            .AnyAsync(intern => intern.Id == request.InternId);

        if (!internExists)
        {
            return BadRequest(new
            {
                message = "Belirtilen stajyer bulunamadı."
            });
        }

        workItem.Title = request.Title.Trim();
        workItem.Description = request.Description?.Trim();
        workItem.DueDate = request.DueDate;
        workItem.InternId = request.InternId;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpPatch("{id:int}/status")]
    public async Task<IActionResult> UpdateStatus(
        int id,
        UpdateWorkItemStatusRequest request)
    {
        WorkItem? workItem =
            await _context.WorkItems.FindAsync(id);

        if (workItem is null)
        {
            return NotFound(new
            {
                message = "Görev bulunamadı."
            });
        }

        workItem.Status = request.Status;

        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "Görev durumu güncellendi.",
            workItem.Id,
            workItem.Status
        });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        WorkItem? workItem =
            await _context.WorkItems.FindAsync(id);

        if (workItem is null)
        {
            return NotFound(new
            {
                message = "Görev bulunamadı."
            });
        }

        _context.WorkItems.Remove(workItem);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
