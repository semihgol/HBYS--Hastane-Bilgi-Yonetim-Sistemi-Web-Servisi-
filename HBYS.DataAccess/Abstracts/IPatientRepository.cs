using System;
using System.Collections.Generic;
using System.Text;

using HBYS.Entities;

namespace HBYS.DataAccess.Abstracts;

public interface IPatientRepository
{
    List<Patient> GetAll(); 
    Patient? GetById(int id);    
    void Add(Patient patient);   
    void Update(Patient patient);
    void Delete(int id);         
}