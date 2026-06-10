using HBYS.Business.Abstracts;
using HBYS.Entities;
using Microsoft.AspNetCore.Mvc;

namespace HBYS.WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PatientsController : ControllerBase
{
    private readonly IPatientService _patientService;

    public PatientsController(IPatientService patientService)
    {
        _patientService = patientService;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        var result = _patientService.GetAllPatients();
        return Ok(result);
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var result = _patientService.GetPatientById(id);
        if (result == null) return NotFound("Hasta bulunamadı.");
        return Ok(result);
    }

    [HttpPost]
    public IActionResult Create(Patient patient)
    {
        try
        {
            _patientService.CreatePatient(patient);
            return CreatedAtAction(nameof(GetById), new { id = patient.Id }, patient);
        }
        catch (FluentValidation.ValidationException ex)
        {
            return BadRequest(new { Error = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { Error = "Sistemsel bir hata oluştu: " + ex.Message });
        }
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, Patient patient)
    {
        patient.Id = id; // URL'den gelen id'yi entity'ye eşitliyoruz
        _patientService.UpdatePatient(patient);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        _patientService.RemovePatient(id);
        return NoContent();
    }
}