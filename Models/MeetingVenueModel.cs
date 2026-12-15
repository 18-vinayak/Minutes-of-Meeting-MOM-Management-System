using System.ComponentModel.DataAnnotations;

namespace PROJECT.Models
{
    public class MeetingVenueModel
    {
        public int MeetingVenueID { get; set; }

        [Required(ErrorMessage = "Meeting Venue Name Is Required")]
        [StringLength(100)]
        public string? MeetingVenueName { get; set; }

        public DateTime Created { get; set; }
        public DateTime Modified { get; set; }
    }
}