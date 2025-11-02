using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ERP_Model.Models;

namespace ERP_Services.Services.Interface
{
    public interface IQualificationService
    {
        List<TblQualification> GetAllQualifications();
        TblQualification GetQualificationById(int id);
        void AddQualification(TblQualification qualification);
        void UpdateQualification(TblQualification qualification);
        void DeleteQualification(int id);
    }
}
