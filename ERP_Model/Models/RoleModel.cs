using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP_Model.Models
{
    public class RoleModel
    {
        [Required(ErrorMessage = "Please Enter RoleName")]
        public string RoleName { get; set; }
    }
}
