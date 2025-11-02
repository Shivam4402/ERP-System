using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ERP_Model.Models
{
    public class CourseSyllabusViewModel
    {
        public int SelectedCourseId { get; set; }
        public SelectList CourseList { get; set; }
        public TblTrainingCourse Course { get; set; }
    }
}
