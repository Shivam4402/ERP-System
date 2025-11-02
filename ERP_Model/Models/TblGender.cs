using System;
using System.Collections.Generic;

namespace ERP_Model.Models;

public partial class TblGender
{
    public int GenderId { get; set; }

    public string GenderName { get; set; } = null!;

    public int Flag { get; set; }
}
