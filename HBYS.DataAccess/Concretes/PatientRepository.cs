using HBYS.DataAccess.Abstracts;
using HBYS.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace HBYS.DataAccess.Concretes;

public class PatientRepository : IPatientRepository
{
    private readonly HbysDbContext _context;

    // Depedency Injection ile DbContext'imizi içeri alıyoruz
    public PatientRepository(HbysDbContext context)
    {
        _context = context;
    }

    public List<Patient> GetAll()
    {
        return _context.Patients.ToList();
    }

    public Patient? GetById(int id)
    {
        return _context.Patients.Find(id);
    }

    public void Add(Patient patient)
    {
        _context.Patients.Add(patient);
        _context.SaveChanges(); // SQL'e kaydetme emri (Transaction mantığı)
    }

    public void Update(Patient patient)
    {
        _context.Patients.Update(patient);
        _context.SaveChanges();
    }

    public void Delete(int id)
    {
        var patient = GetById(id);
        if (patient != null)
        {
            _context.Patients.Remove(patient);
            _context.SaveChanges();
        }
    }
}