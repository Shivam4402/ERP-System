using System;
using System.Collections.Generic;

namespace ERP_Model.Models;

public partial class TblStudentRegistrationDetail
{
    public int RegistrationId { get; set; }

    public string RegistrationCode { get; set; } = null!;

    public int StudentId { get; set; }

    public int CourseId { get; set; }

    public DateOnly? JoiningDate { get; set; }

    public int? CourseFeeId { get; set; }

    public double? Discount { get; set; }

    public string? DiscountReason { get; set; }

    public string? CurrentStatus { get; set; }

    public int? EmployeeId { get; set; }

    public string? Status { get; set; }

    public virtual TblTrainingCourse Course { get; set; } = null!;

    public virtual TblTrainingCourseFee? CourseFee { get; set; }

    public virtual TblEmployeeDetail? Employee { get; set; }

    public virtual TblStudentDetails1 Student { get; set; } = null!;

    public virtual ICollection<TblStudentPaymentDetail> TblStudentPaymentDetails { get; set; } = new List<TblStudentPaymentDetail>();
}
