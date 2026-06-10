using System;
using System.Collections.Generic;
using System.Text;

using HBYS.Entities;

namespace HBYS.DataAccess.Abstracts;

public interface IDoctorRepository
{
    List<Doctor> GetAll();
    Doctor? GetById(int id);
    void Add(Doctor doctor);
    void Update(Doctor doctor);
    void Delete(int id);
}