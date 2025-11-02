using System;
using System.Collections.Generic;

namespace ERP_Model.Models;

public partial class TblEmployeeDetail
{
    public int EmployeeId { get; set; }

    public string EmployeeCode { get; set; } = null!;

    public string FirstName { get; set; } = null!;

    public string? MiddleName { get; set; }

    public string? LastName { get; set; }

    public DateOnly? BirthDate { get; set; }

    public DateOnly? JoiningDate { get; set; }

    public string? MobileNumber { get; set; }

    public string? EmailAddress { get; set; }

    public string? Photo { get; set; }

    public int? DesignationId { get; set; }

    public int? LocationId { get; set; }

    public string? PermanentAddress { get; set; }

    public string? LocalAddress { get; set; }

    public int? CenterId { get; set; }

    public string? Password { get; set; }

    public string? Id { get; set; }

    public int Flag { get; set; }

    public virtual TblCenterDetail? Center { get; set; }

    public virtual TblDesignation? Designation { get; set; }

    public virtual AspNetUser? IdNavigation { get; set; }

    public virtual TblLocation? Location { get; set; }

    public virtual ICollection<TblStudentPaymentDetail> TblStudentPaymentDetails { get; set; } = new List<TblStudentPaymentDetail>();

    public virtual ICollection<TblStudentRegistrationDetail> TblStudentRegistrationDetails { get; set; } = new List<TblStudentRegistrationDetail>();
}
