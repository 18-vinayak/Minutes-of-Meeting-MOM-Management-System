using System.ComponentModel.DataAnnotations;

namespace PROJECT.Models
{
    public class MeetingMembers
    {
        public int MeetingMemberID { get; set; }

        public int MeetingID { get; set; }

        [Required(ErrorMessage = "Staff is required")]
        public int StaffID { get; set; }

        [Required(ErrorMessage = "Please select attendance status")]
        public bool IsPresent { get; set; }

        [StringLength(250, ErrorMessage = "Remarks cannot exceed 250 characters")]
        public string? Remarks { get; set; }

        public DateTime Created { get; set; }

        public DateTime? Modified { get; set; }

        // For display in List
        public string? StaffName { get; set; }

        public DateTime MeetingDate { get; set; }
    }
}