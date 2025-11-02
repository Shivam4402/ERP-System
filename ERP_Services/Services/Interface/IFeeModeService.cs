using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ERP_Model.Models;

namespace ERP_Services.Services.Interface
{
    public interface IFeeModeService
    {
        List<TblFeeMode> GetAllFeeModes();
        TblFeeMode GetFeeModeById(int id);
        void AddFeeMode(TblFeeMode feeMode);
        void UpdateFeeMode(TblFeeMode feeMode);
        void DeleteFeeMode(int id); 
    }
}
