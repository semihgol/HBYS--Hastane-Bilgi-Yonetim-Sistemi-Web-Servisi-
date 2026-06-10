using HBYS.Business.Abstracts;
using HBYS.Business.ValidationRules;
using HBYS.DataAccess.Abstracts;
using HBYS.Entities;
using System.ComponentModel.DataAnnotations;

namespace HBYS.Business.Concretes;

public class PatientService : IPatientService
{
    private readonly IPatientRepository _patientRepository;

    public PatientService(IPatientRepository patientRepository)
    {
        _patientRepository = patientRepository;
    }

    public List<Patient> GetAllPatients()
    {
        return _patientRepository.GetAll();
    }

    public Patient? GetPatientById(int id)
    {
        if (id <= 0) return null;
        return _patientRepository.GetById(id);
    }

    public void CreatePatient(Patient patient)
    {
        var validator = new PatientValidator();
        var validationResult = validator.Validate(patient);

        if (!validationResult.IsValid)
        {
            var errors = string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage));
            throw new ValidationException(errors);
        }

        _patientRepository.Add(patient);
    }

    public void UpdatePatient(Patient patient)
    {
        _patientRepository.Update(patient);
    }

    public void RemovePatient(int id)
    {
        _patientRepository.Delete(id);
    }
}