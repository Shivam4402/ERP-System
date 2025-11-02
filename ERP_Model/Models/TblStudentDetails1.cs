using System;
using System.Collections.Generic;

namespace ERP_Model.Models;

public partial class TblStudentDetails1
{
    public int StudentId { get; set; }

    public string StudentCode { get; set; } = null!;

    public string? FirstName { get; set; }

    public string? MiddleName { get; set; }

    public string? LastName { get; set; }

    public string? EmailAddress { get; set; }

    public string? MobileNumber { get; set; }

    public string? AlternativeNumber { get; set; }

    public string? Photo { get; set; }

    public DateOnly? BirthDate { get; set; }

    public string Password { get; set; } = null!;

    public int? LocationId { get; set; }

    public string? LocalAddress { get; set; }

    public string? PermanentAddress { get; set; }

    public int? CenterId { get; set; }

    public string? Status { get; set; }

    public virtual TblCenterDetail? Center { get; set; }

    public virtual TblLocation? Location { get; set; }

    public virtual ICollection<TblStudentQualification> TblStudentQualifications { get; set; } = new List<TblStudentQualification>();

    public virtual ICollection<TblStudentRegistrationDetail> TblStudentRegistrationDetails { get; set; } = new List<TblStudentRegistrationDetail>();
}
