using HBYS.Business.Abstracts;
using HBYS.DataAccess.Abstracts;
using HBYS.Entities;

namespace HBYS.Business.Concretes;

public class DoctorService : IDoctorService
{
    private readonly IDoctorRepository _doctorRepository;

    public DoctorService(IDoctorRepository doctorRepository)
    {
        _doctorRepository = doctorRepository;
    }

    public List<Doctor> GetAllDoctors()
    {
        return _doctorRepository.GetAll();
    }

    public Doctor? GetDoctorById(int id)
    {
        return _doctorRepository.GetById(id);
    }

    public void CreateDoctor(Doctor doctor)
    {
        _doctorRepository.Add(doctor);
    }

    public void UpdateDoctor(Doctor doctor)
    {
        _doctorRepository.Update(doctor);
    }

    public void RemoveDoctor(int id)
    {
        _doctorRepository.Delete(id);
    }
}