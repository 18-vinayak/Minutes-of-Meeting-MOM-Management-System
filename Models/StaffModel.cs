using System.ComponentModel.DataAnnotations;

namespace PROJECT.Models
{
    public class StaffModel
    {
        public int StaffID { get; set; }

        [Required(ErrorMessage = "Staff Name is required")]
        public string? StaffName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mobile Number is required")]
        [RegularExpression(@"^[0-9]{10}$", ErrorMessage = "Enter valid 10 digit mobile number")]
        public string? MobileNo { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email Address is required")]
        [EmailAddress(ErrorMessage = "Enter valid email address")]
        public string? EmailAddress { get; set; } = string.Empty;

        [Required(ErrorMessage = "Department is required")]
        public int DepartmentID { get; set; }

        [Required(ErrorMessage = "Depaerment Name is required")]
        public string? DepartmentName { get; set; }

        public string? RoleName { get; set; }

        public string? Remarks { get; set; }

        public DateTime Created { get; set; }

        public DateTime? Modified { get; set; }
    }
}