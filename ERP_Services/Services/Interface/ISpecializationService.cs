using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ERP_Model.Models;

namespace ERP_Services.Services.Interface
{
    public interface ISpecializationService
    {
        List<TblSpecialization> GetSpecializationsByQualificationId(int qualificationId);
        TblSpecialization GetSpecializationById(int id);
        void AddSpecialization(TblSpecialization specialization);
        void UpdateSpecialization(TblSpecialization specialization);
        void DeleteSpecialization(int id);
        List<TblSpecialization> GetAllSpecializations();

    }
}
