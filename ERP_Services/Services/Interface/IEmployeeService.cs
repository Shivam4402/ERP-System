using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ERP_Model.Models;

namespace ERP_Services.Services.Interface
{
    public interface IEmployeeService
    {
        Task<List<TblEmployeeDetail>> GetAllEmployeesAsync();
        Task<TblEmployeeDetail> GetEmployeeByIdentityIdAsync(int id);
        Task AddEmployeeAsync(TblEmployeeDetail employee);
        Task UpdateEmployeeAsync(TblEmployeeDetail employee);
        Task DeleteEmployeeAsync(int id);
    }
}
