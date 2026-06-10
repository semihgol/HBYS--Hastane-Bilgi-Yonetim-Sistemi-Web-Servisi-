using System;
using System.Collections.Generic;
using System.Text;

using HBYS.Entities;

namespace HBYS.Business.Abstracts;

public interface IPatientService
{
    List<Patient> GetAllPatients();
    Patient? GetPatientById(int id);
    void CreatePatient(Patient patient);
    void UpdatePatient(Patient patient);
    void RemovePatient(int id);
}