using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ERP_Model.Models;
using ERP_Services.Services.Interface;
//using iText.Commons.Actions.Contexts;
using Microsoft.EntityFrameworkCore;

namespace ERP_Services.Services.Implementation
{
    public class TrainingCourseService : ITrainingCourseService
    {
        private readonly ErpsystemDbContext _db;

        public TrainingCourseService(ErpsystemDbContext db)
        {
            _db = db;
        }

        public List<TblTrainingCourse> GetAllCourses()
        {
            //return _db.TblTrainingCourses
            //    .Where(x => x.Flag == 0)
            //    .Include(x => x.Technology)
            //    .Include(x => x.TblTrainingCourseFees)
            //    .Include(x => x.TblTrainingCourseModules)
            //    .ToList();
            return _db.TblTrainingCourses.ToList();
        }

        public TblTrainingCourse GetCourseById(int id)
        {

            //return _db.TblTrainingCourses
            //    .Include(x => x.Technology)
            //    .Include(x => x.TblTrainingCourseFees)
            //    .Include(x => x.TblTrainingCourseModules)
            //    .FirstOrDefault(x => x.CourseId == id && x.Flag == 0);

            
            return _db.TblTrainingCourses.FirstOrDefault(x => x.CourseId == id && x.Flag == 0);



        }

        public void AddCourse(TblTrainingCourse course)
        {
            _db.TblTrainingCourses.Add(course);
            _db.SaveChanges();
        }

        public void UpdateCourse(TblTrainingCourse course)
        {
            _db.TblTrainingCourses.Update(course);
            _db.SaveChanges();
        }

        public void DeleteCourse(int id)
        {
            //var item = _db.TblTrainingCourses.Find(id);
            //if (item != null)
            //{
            
            //    _db.TblTrainingCourses.Remove(item); // Hard delete
            //    _db.SaveChanges();
            //}


            var course = _db.TblTrainingCourses
                         .Include(c => c.TblTrainingCourseTopics)
                         .Include(c => c.TblTrainingCourseFees)
                         .FirstOrDefault(c => c.CourseId == id);

            if (course != null)
            {
                _db.TblTrainingCourseTopics.RemoveRange(course.TblTrainingCourseTopics);
                _db.TblTrainingCourseFees.RemoveRange(course.TblTrainingCourseFees);
                _db.TblTrainingCourses.Remove(course);
                _db.SaveChanges();
            }


        }

        public List<TblTechnology> GetAllTechnologies()
        {
            return _db.TblTechnologies.Where(x => x.Flag == 0).ToList();
        }

        public int getFeeMode(string feemode)
        {
            return _db.TblFeeModes.Where(x => x.FeeModeName == feemode).FirstOrDefault().FeeModeId;
        }
    }
}
