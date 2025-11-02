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
    public class TrainingCourseTopicService : ITrainingCourseTopicService
    {
        private readonly ErpsystemDbContext _context;

        public TrainingCourseTopicService(ErpsystemDbContext context)
        {
            _context = context;
        }

        public void AddCourseTopic(TblTrainingCourseTopic ct)
        {
            _context.TblTrainingCourseTopics.Add(ct);
            _context.SaveChanges();
        }

        public void AddCourseTopicFee(TblTrainingCourseFee cf)
        {
            _context.Add(cf);
            _context.SaveChanges();
        }
        public List<TblTrainingCourseTopic> GetAllCourseTopic()
        {
            return _context.TblTrainingCourseTopics.ToList();

        }

        public List<TblTrainingCourseTopic> GetAllCourseTopicbyId(int courseid)
        {
            return _context.TblTrainingCourseTopics
                           .Include(u => u.Topic)
                           .Where(x => x.CourseId == courseid)
                           .AsNoTracking()
                              .Distinct()
                           .ToList();
        }
    }
}
