using System;
using System.Collections.Generic;

namespace ERP_Model.Models;

public partial class TblStudentPaymentDetail
{
    public int PaymentId { get; set; }

    public int RegistrationId { get; set; }

    public DateOnly? PaymentDate { get; set; }

    public string? PaymentFor { get; set; }

    public double? PaymentAmount { get; set; }

    public string? PaymentMode { get; set; }

    public string? Description { get; set; }

    public int? EmployeeId { get; set; }

    public string? Status { get; set; }

    public virtual TblEmployeeDetail? Employee { get; set; }

    public virtual TblStudentRegistrationDetail Registration { get; set; } = null!;
}
