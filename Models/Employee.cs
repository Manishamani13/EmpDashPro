using System;
using System.ComponentModel.DataAnnotations;

namespace EmpDashPro.Models
{
    public class Employee
    {
        [Key]
        public int EmpId { get; set; }

        [Required(ErrorMessage = "Name is required.")]
        [RegularExpression(@"^(?!\s*$).+", ErrorMessage = "Name cannot be empty or whitespace.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Gender is required")]
        public string Gender { get; set; }


        [Required(ErrorMessage = "Designation is required.")]
        public string Designation { get; set; }

        [Required(ErrorMessage = "Date of Joining is required.")]
        [DataType(DataType.Date)]
        public DateTime DateOfJoining { get; set; }

        [Required(ErrorMessage = "UAN is required.")]
        [RegularExpression(@"^\d{12}$", ErrorMessage = "UAN must be 12 digits.")]
        public string UAN { get; set; }

        [RegularExpression(@"^[a-zA-Z0-9]*$", ErrorMessage = "Bank Account Number must be alphanumeric.")]
        public string BankAccountNo { get; set; }

        public bool IsActive { get; set; }

        [DataType(DataType.Date)]
        public DateTime? RelievedOn { get; set; }

        public string ImagePath { get; set; }

        [Display(Name = "Created On")]
        public DateTime CreatedOn { get; set; } = DateTime.Now;

        [Display(Name = "Updated On")]
        public DateTime? UpdatedOn { get; set; }
    }
}