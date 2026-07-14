using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StajTakip.Api.Data;
using StajTakip.Api.DTOs;
using StajTakip.Api.Models;

namespace StajTakip.Api.Controllers;

[ApiController]
[Route("api/interns")]
public class InternsController : ControllerBase
{
    private readonly AppDbContext _context;

    public InternsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<InternResponse>>> GetAll()
    {
        List<InternResponse> interns = await _context.Interns
            .AsNoTracking()
            .OrderBy(intern => intern.FullName)
            .Select(intern => new InternResponse
            {
                Id = intern.Id,
                FullName = intern.FullName,
                Email = intern.Email,
                Department = intern.Department,
                StartDate = intern.StartDate
            })
            .ToListAsync();

        return Ok(interns);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<InternResponse>> GetById(int id)
    {
        InternResponse? intern = await _context.Interns
            .AsNoTracking()
            .Where(intern => intern.Id == id)
            .Select(intern => new InternResponse
            {
                Id = intern.Id,
                FullName = intern.FullName,
                Email = intern.Email,
                Department = intern.Department,
                StartDate = intern.StartDate
            })
            .FirstOrDefaultAsync();

        if (intern is null)
        {
            return NotFound(new
            {
                message = "Stajyer bulunamadı."
            });
        }

        return Ok(intern);
    }

    [HttpPost]
    public async Task<ActionResult<InternResponse>> Create(
        CreateInternRequest request)
    {
        string normalizedEmail = request.Email.Trim().ToLower();

        bool emailExists = await _context.Interns
            .AnyAsync(intern => intern.Email == normalizedEmail);

        if (emailExists)
        {
            return Conflict(new
            {
                message = "Bu e-posta adresi daha önce kullanılmış."
            });
        }

        Intern intern = new()
        {
            FullName = request.FullName.Trim(),
            Email = normalizedEmail,
            Department = request.Department.Trim(),
            StartDate = request.StartDate ?? DateTime.UtcNow
        };

        _context.Interns.Add(intern);
        await _context.SaveChangesAsync();

        InternResponse response = new()
        {
            Id = intern.Id,
            FullName = intern.FullName,
            Email = intern.Email,
            Department = intern.Department,
            StartDate = intern.StartDate
        };

        return CreatedAtAction(
            nameof(GetById),
            new { id = intern.Id },
            response);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        UpdateInternRequest request)
    {
        Intern? intern = await _context.Interns.FindAsync(id);

        if (intern is null)
        {
            return NotFound(new
            {
                message = "Stajyer bulunamadı."
            });
        }

        string normalizedEmail = request.Email.Trim().ToLower();

        bool emailUsed = await _context.Interns
            .AnyAsync(existing =>
                existing.Email == normalizedEmail &&
                existing.Id != id);

        if (emailUsed)
        {
            return Conflict(new
            {
                message = "Bu e-posta başka bir stajyer tarafından kullanılıyor."
            });
        }

        intern.FullName = request.FullName.Trim();
        intern.Email = normalizedEmail;
        intern.Department = request.Department.Trim();

        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        Intern? intern = await _context.Interns.FindAsync(id);

        if (intern is null)
        {
            return NotFound(new
            {
                message = "Stajyer bulunamadı."
            });
        }

        _context.Interns.Remove(intern);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
