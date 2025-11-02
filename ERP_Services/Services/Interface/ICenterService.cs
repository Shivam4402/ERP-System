using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ERP_Model.Models;

namespace ERP_Services.Services.Interface
{
    public interface ICenterService
    {
        Task<List<TblCenterDetail>> GetAllCentersAsync();
        Task<TblCenterDetail?> GetCenterByIdAsync(int id);
        Task AddCenterAsync(TblCenterDetail center);
        Task UpdateCenterAsync(TblCenterDetail center);
        Task DeleteCenterAsync(int id);
    }
}
