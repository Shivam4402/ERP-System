using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ERP_Model.Models;

namespace ERP_Services.Services.Interface
{
    public interface IExamLevelService
    {
        List<TblExamLevel> GetAllExamLevels();
        TblExamLevel GetExamLevelById(int id);
        void AddExamLevel(TblExamLevel level);
        void UpdateExamLevel(TblExamLevel level);
        void DeleteExamLevel(int id); 
    }
}
