using System;
using System.Collections.Generic;

namespace ERP_Model.Models;

public partial class TblStudentQualification
{
    public int StudentQualificationId { get; set; }

    public int StudentId { get; set; }

    public int SpecializationId { get; set; }

    public string? Medium { get; set; }

    public int? PassingYear { get; set; }

    public double? Percentage { get; set; }

    public string? University { get; set; }

    public string Status { get; set; } = null!;

    public virtual TblSpecialization Specialization { get; set; } = null!;

    public virtual TblStudentDetails1 Student { get; set; } = null!;
}
