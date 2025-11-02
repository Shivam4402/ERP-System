using System;
using System.Collections.Generic;

namespace ERP_Model.Models;

public partial class TblOwnerDetail
{
    public int OwnerId { get; set; }

    public string OwnerName { get; set; } = null!;

    public int CenterId { get; set; }

    public string? Address { get; set; }

    public string? MobileNumber { get; set; }

    public int? SpecializationId { get; set; }

    public int? CityId { get; set; }

    public string? EmailAddress { get; set; }

    public string? Photo { get; set; }

    public int? Flag { get; set; }

    public virtual TblCenterDetail Center { get; set; } = null!;

    public virtual TblCity? City { get; set; }

    public virtual TblSpecialization? Specialization { get; set; }
}
