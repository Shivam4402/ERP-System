using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ERP_Model.Models;

namespace ERP_Services.Services.Interface
{
    public interface ITrainingCourseService
    {
        List<TblTrainingCourse> GetAllCourses();
        TblTrainingCourse GetCourseById(int id);
        void AddCourse(TblTrainingCourse course);
        void UpdateCourse(TblTrainingCourse course);
        void DeleteCourse(int id);

        List<TblTechnology> GetAllTechnologies();

        int getFeeMode(string feemode);
    }
}
