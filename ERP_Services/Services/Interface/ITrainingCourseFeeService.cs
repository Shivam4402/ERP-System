using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ERP_Model.Models;

namespace ERP_Services.Services.Interface
{
    public interface ITrainingCourseFeeService
    {
        List<TblTrainingCourseFee> GetAllCourseFees();
        TblTrainingCourseFee GetCourseFeeById(int id);
        void AddCourseFee(TblTrainingCourseFee courseFee);

        List<TblTrainingCourseFee> GetAllTrainingCourseFeeByID(int courseid);

        void UpdateCourseFee(TblTrainingCourseFee courseFee);
        void DeleteCourseFee(int id);

        // Foreign key helpers
        List<TblTrainingCourse> GetAllCourses();
        List<TblFeeMode> GetAllFeeModes();
    }
}
