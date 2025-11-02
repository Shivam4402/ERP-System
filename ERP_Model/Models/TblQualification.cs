using System;
using System.Collections.Generic;

namespace ERP_Model.Models;

public partial class TblQualification
{
    public int QualificationId { get; set; }

    public string QualificationName { get; set; } = null!;

    public int Flag { get; set; }

    public virtual ICollection<TblSpecialization> TblSpecializations { get; set; } = new List<TblSpecialization>();
}
