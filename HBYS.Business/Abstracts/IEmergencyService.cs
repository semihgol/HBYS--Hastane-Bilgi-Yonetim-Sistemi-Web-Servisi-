using System.Collections.Generic;
using HBYS.Entities.Concrete; 

namespace HBYS.Business.Abstracts
{
    public interface IEmergencyService
    {
        List<EmergencyPatient> GetQueue();
        void AddToTriage(EmergencyPatient emergencyPatient);
        void ProcessPatient(int id);
    }
}