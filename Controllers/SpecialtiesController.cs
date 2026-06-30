using ClinicAPI.Domain;
using ClinicAPI.DTOs;
using ClinicAPI.Infrastructure;
using Microsoft.AspNetCore.Mvc;

namespace ClinicAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SpecialtiesController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public SpecialtiesController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateSpecialtyDto dto)
    {
        var specialty = new Specialty
        {
            Name = dto.Name
        };

        _context.Specialties.Add(specialty);
        await _context.SaveChangesAsync();

        return Ok(specialty);
    }
}