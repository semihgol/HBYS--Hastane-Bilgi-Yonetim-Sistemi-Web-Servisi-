using System;
using System.Collections.Generic;
using System.Linq;
using HBYS.Business.Abstracts;
using HBYS.Entities.Concrete;

namespace HBYS.Business.Concretes
{
    public class EmergencyManager : IEmergencyService
    {
        
        public List<EmergencyPatient> GetQueue()
        {
            ;
            throw new NotImplementedException();
        }

        public void AddToTriage(EmergencyPatient emergencyPatient)
        {
        
            throw new NotImplementedException();
        }

        public void ProcessPatient(int id)
        {
         
            throw new NotImplementedException();
        }
    }
}