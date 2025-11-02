using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ERP_Model.Models;

namespace ERP_Services.Services.Interface
{
    public interface ITrainingCourseTopicService
    {
        public void AddCourseTopic(TblTrainingCourseTopic ct);
        List<TblTrainingCourseTopic> GetAllCourseTopic();
        void AddCourseTopicFee(TblTrainingCourseFee cf);

        List<TblTrainingCourseTopic> GetAllCourseTopicbyId(int courseid);


        //List<Tbltrainingcoursetopic> GetCourseWiseCourseTopic(int courseid);
        //List<Tbltrainingcoursetopic> GetTopicWiseCourseTopic(int topicid);

    }
}
