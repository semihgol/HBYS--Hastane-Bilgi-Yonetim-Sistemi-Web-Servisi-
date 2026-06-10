using System;
using System.Collections.Generic;
using System.Text;
using HBYS.Entities;

namespace HBYS.Business.Abstracts;

public interface IDoctorService
{
    List<Doctor> GetAllDoctors();
    Doctor? GetDoctorById(int id);
    void CreateDoctor(Doctor doctor);
    void UpdateDoctor(Doctor doctor);
    void RemoveDoctor(int id);
}