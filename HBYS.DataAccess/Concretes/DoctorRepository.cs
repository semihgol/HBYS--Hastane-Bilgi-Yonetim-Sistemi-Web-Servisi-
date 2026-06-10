using HBYS.DataAccess.Abstracts;
using HBYS.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace HBYS.DataAccess.Concretes;

public class DoctorRepository : IDoctorRepository
{
    private readonly HbysDbContext _context;

    public DoctorRepository(HbysDbContext context)
    {
        _context = context;
    }

    public List<Doctor> GetAll()
    {
        return _context.Doctors.ToList();
    }

    public Doctor? GetById(int id)
    {
        return _context.Doctors.Find(id);
    }

    public void Add(Doctor doctor)
    {
        _context.Doctors.Add(doctor);
        _context.SaveChanges();
    }

    public void Update(Doctor doctor)
    {
        _context.Doctors.Update(doctor);
        _context.SaveChanges();
    }

    public void Delete(int id)
    {
        var doctor = GetById(id);
        if (doctor != null)
        {
            _context.Doctors.Remove(doctor);
            _context.SaveChanges();
        }
    }
}