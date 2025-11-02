using System;
using System.Collections.Generic;

namespace ERP_Model.Models;

public partial class TblCity
{
    public int CityId { get; set; }

    public string CityName { get; set; } = null!;

    public int StateId { get; set; }

    public int Flag { get; set; }

    public virtual TblState State { get; set; } = null!;

    public virtual ICollection<TblLocation> TblLocations { get; set; } = new List<TblLocation>();

    public virtual ICollection<TblOwnerDetail> TblOwnerDetails { get; set; } = new List<TblOwnerDetail>();
}
