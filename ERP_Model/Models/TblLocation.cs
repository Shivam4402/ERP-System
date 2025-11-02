using System;
using System.Collections.Generic;

namespace ERP_Model.Models;

public partial class TblLocation
{
    public int LocationId { get; set; }

    public string LocationName { get; set; } = null!;

    public int CityId { get; set; }

    public int Flag { get; set; }

    public virtual TblCity City { get; set; } = null!;

    public virtual ICollection<TblEmployeeDetail> TblEmployeeDetails { get; set; } = new List<TblEmployeeDetail>();

    public virtual ICollection<TblStudentDetail> TblStudentDetails { get; set; } = new List<TblStudentDetail>();

    public virtual ICollection<TblStudentDetails1> TblStudentDetails1s { get; set; } = new List<TblStudentDetails1>();
}
