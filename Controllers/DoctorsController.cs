using ClinicAPI.Domain;
using ClinicAPI.DTOs;
using ClinicAPI.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClinicAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DoctorsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public DoctorsController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateDoctorDto dto)
    {
        var doctor = new Doctor
        {
            FullName = dto.FullName,
            SpecialtyId = dto.SpecialtyId
        };

        _context.Doctors.Add(doctor);
        await _context.SaveChangesAsync();

        return Ok(doctor);
    }

    [HttpGet]
    public async Task<IActionResult> GetBySpecialty(int specialtyId)
    {
        var doctors = await _context.Doctors
            .Where(d => d.SpecialtyId == specialtyId)
            .ToListAsync();

        return Ok(doctors);
    }
}