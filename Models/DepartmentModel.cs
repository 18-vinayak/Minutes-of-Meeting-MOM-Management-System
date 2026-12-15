using System.ComponentModel.DataAnnotations;

namespace PROJECT.Models
{
    public class DepartmentModel
    {
        public int DepartmentID { get; set; }

        [Required(ErrorMessage = "Department Name Is Required")]
        [StringLength(100)]
        public string? DepartmentName { get; set; }

        public DateTime Created { get; set; }

        public DateTime? Modified { get; set; }
    }
}