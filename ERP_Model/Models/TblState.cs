using System;
using System.Collections.Generic;

namespace ERP_Model.Models;

public partial class TblState
{
    public int StateId { get; set; }

    public string StateName { get; set; } = null!;

    public int Flag { get; set; }

    public virtual ICollection<TblCity> TblCities { get; set; } = new List<TblCity>();
}
