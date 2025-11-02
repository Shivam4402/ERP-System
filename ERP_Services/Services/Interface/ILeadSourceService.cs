using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ERP_Model.Models;

namespace ERP_Services.Services.Interface
{
    public interface ILeadSourceService
    {
        List<TblLeadSource> GetAllLeadSources();
        TblLeadSource GetLeadSourceById(int id);
        void AddLeadSource(TblLeadSource leadSource);
        void UpdateLeadSource(TblLeadSource leadSource);
        void DeleteLeadSource(int id); 
    }
}
