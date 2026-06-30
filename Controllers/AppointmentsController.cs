using ClinicAPI.DTOs;
using ClinicAPI.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ClinicAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AppointmentsController : ControllerBase
{
    private readonly IAppointmentService _service;

    public AppointmentsController(IAppointmentService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateAppointmentDto dto)
    {
        await _service.CreateAppointmentAsync(dto);

        return Ok("Запись успешно создана");
    }

    [HttpGet("patient/{patientId}")]
    public async Task<IActionResult> GetByPatient(int patientId)
    {
        var result = await _service.GetAppointmentsByPatientAsync(patientId);

        return Ok(result);
    }
}