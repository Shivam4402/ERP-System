using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP_Model.Models
{
    public class EmployeeRegistrationViewModel
    {
        // Identity User fields
        [Required(ErrorMessage = "Enter Email")]
        [EmailAddress(ErrorMessage = "Please Enter Valid Email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Enter Password")]
        [MinLength(8, ErrorMessage = "Password Should be 8 Characters Long")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Enter Confirm Password")]
        [Compare("Password", ErrorMessage = "Password Not Matched")]
        public string ConfirmPassword { get; set; }

        // Employee Details fields
        public int EmployeeId { get; set; }

        public string EmployeeCode { get; set; } = null!;

        public string FirstName { get; set; } = null!;

        public string? MiddleName { get; set; }

        public string? LastName { get; set; }

        public DateOnly? BirthDate { get; set; }

        public DateOnly? JoiningDate { get; set; }

        public string? MobileNumber { get; set; }

        public string? Photo { get; set; }

        public int? DesignationId { get; set; }

        public int? LocationId { get; set; }

        public string? PermanentAddress { get; set; }

        public string? LocalAddress { get; set; }

        public int? CenterId { get; set; }

        public int? Flag { get; set; }


    }

}
