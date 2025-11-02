using System;
using System.Collections.Generic;

namespace ERP_Model.Models;

public partial class TblSpecialization
{
    public int SpecializationId { get; set; }

    public string SpecializationName { get; set; } = null!;

    public int QualificationId { get; set; }

    public int Flag { get; set; }

    public virtual TblQualification Qualification { get; set; } = null!;

    public virtual ICollection<TblOwnerDetail> TblOwnerDetails { get; set; } = new List<TblOwnerDetail>();

    public virtual ICollection<TblStudentQualification> TblStudentQualifications { get; set; } = new List<TblStudentQualification>();
}
