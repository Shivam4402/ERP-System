using System;
using System.Collections.Generic;

namespace ERP_Model.Models;

public partial class TblCenterDetail
{
    public int CenterId { get; set; }

    public string CenterCode { get; set; } = null!;

    public string CenterName { get; set; } = null!;

    public string? CenterType { get; set; }

    public string? CompanyName { get; set; }

    public string? GstNumber { get; set; }

    public string? Address { get; set; }

    public string? ContactNumber { get; set; }

    public string? EmailAddress { get; set; }

    public string? Password { get; set; }

    public int? Flag { get; set; }

    public virtual ICollection<TblEmployeeDetail> TblEmployeeDetails { get; set; } = new List<TblEmployeeDetail>();

    public virtual ICollection<TblOwnerDetail> TblOwnerDetails { get; set; } = new List<TblOwnerDetail>();

    public virtual ICollection<TblStudentDetail> TblStudentDetails { get; set; } = new List<TblStudentDetail>();

    public virtual ICollection<TblStudentDetails1> TblStudentDetails1s { get; set; } = new List<TblStudentDetails1>();
}
