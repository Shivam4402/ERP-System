using System;
using System.Collections.Generic;

namespace ERP_Model.Models;

public partial class TblTrainingCourse
{
    public int CourseId { get; set; }

    public string CourseName { get; set; } = null!;

    public string? CourseCode { get; set; }

    public int TechnologyId { get; set; }

    public int Flag { get; set; }

    public virtual ICollection<TblStudentRegistrationDetail> TblStudentRegistrationDetails { get; set; } = new List<TblStudentRegistrationDetail>();

    public virtual ICollection<TblTrainingCourseFee> TblTrainingCourseFees { get; set; } = new List<TblTrainingCourseFee>();

    public virtual ICollection<TblTrainingCourseModule> TblTrainingCourseModules { get; set; } = new List<TblTrainingCourseModule>();

    public virtual ICollection<TblTrainingCourseTopic> TblTrainingCourseTopics { get; set; } = new List<TblTrainingCourseTopic>();

    public virtual TblTechnology Technology { get; set; } = null!;
}
