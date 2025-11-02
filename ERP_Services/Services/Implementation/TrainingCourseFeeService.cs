using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ERP_Model.Models;
using ERP_Services.Services.Interface;
using Microsoft.EntityFrameworkCore;

namespace ERP_Services.Services.Implementation
{
    public class TrainingCourseFeeService : ITrainingCourseFeeService
    {
        private readonly ErpsystemDbContext _db;

        public TrainingCourseFeeService(ErpsystemDbContext db)
        {
            _db = db;
        }

        public List<TblTrainingCourseFee> GetAllCourseFees()
        {
            //return _db.TblTrainingCourseFees
            //    .Where(x => x.Flag == 0)
            //    .Include(x => x.Course)
            //    .Include(x => x.FeeMode)    
            //    .ToList();

            return _db.TblTrainingCourseFees.Include(x => x.Course)
                        .Include(x => x.FeeMode)
                        .ToList();
        }

        public TblTrainingCourseFee GetCourseFeeById(int id)
        {
            return _db.TblTrainingCourseFees
                .Include(x => x.Course)
                .Include(x => x.FeeMode)
                .FirstOrDefault(x => x.CourseFeeId == id && x.Flag == 0);
        }

        public void AddCourseFee(TblTrainingCourseFee courseFee)
        {
            courseFee.Course = null;
            courseFee.FeeMode = null;

            if (courseFee.Flag == 0)  // if not set, default to 0
                courseFee.Flag = 0;

            _db.TblTrainingCourseFees.Add(courseFee);
            _db.SaveChanges();
        }

        public void UpdateCourseFee(TblTrainingCourseFee courseFee)
        {
            _db.TblTrainingCourseFees.Update(courseFee);
            _db.SaveChanges();
        }

        public void DeleteCourseFee(int id)
        {
            var item = _db.TblTrainingCourseFees.Find(id);
            if (item != null)
            {
                //item.Flag = 1; // soft delete
                //_db.TblTrainingCourseFees.Update(item);
                //_db.SaveChanges();

                _db.TblTrainingCourseFees.Remove(item); // hard delete
                _db.SaveChanges();
            }
        }

        // Foreign key helpers
        public List<TblTrainingCourse> GetAllCourses()
        {
            return _db.TblTrainingCourses
                .Where(x => x.Flag == 0)
                .ToList();
        }

        public List<TblFeeMode> GetAllFeeModes()
        {
            return _db.TblFeeModes
                .Where(x => x.Flag == 0)
                .ToList();
        }

        public List<TblTrainingCourseFee> GetAllTrainingCourseFeeByID(int courseid)
        {
            return _db.TblTrainingCourseFees
                               .Include(x => x.FeeMode)
                               .Where(x => x.CourseId == courseid)
                               .AsNoTracking()
                               .Distinct()
                               .ToList();
        }
    }
}
