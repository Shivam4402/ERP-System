using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ERP_Model.Models;

namespace ERP_Services.Services.Interface
{
    public interface IStudentService
    {
        Task<List<TblStudentDetail>> GetAllStudentsAsync();

        Task<TblStudentDetail> GetStudentByIdentityIdAsync(string userId);

        Task AddStudentAsync(TblStudentDetail student);
        Task UpdateStudentAsync(TblStudentDetail student);
        Task DeleteStudentAsync(int id);
    }
}
