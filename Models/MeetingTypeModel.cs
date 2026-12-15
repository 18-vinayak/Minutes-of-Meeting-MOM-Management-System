using System.ComponentModel.DataAnnotations;

namespace PROJECT.Models
{
    public class MeetingTypeModel
    {
        public int MeetingTypeID { get; set; }

        [Required(ErrorMessage = "Meeting Type Name Is Required")]
        [StringLength(100)]
        public string? MeetingTypeName { get; set; }

        [Required(ErrorMessage = "Remarks is required")]
        public string? Remarks { get; set; }

        public DateTime Created { get; set; }
        public DateTime? Modified { get; set; }
    }
}