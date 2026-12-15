using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace PROJECT.Models
{
    public class MeetingModel
    {
        public int MeetingID { get; set; }

        [Required(ErrorMessage = "Meeting Date is required")]
        public DateTime MeetingDate { get; set; }

        [Required(ErrorMessage = "Meeting Venue is required")]
        public int MeetingVenueID { get; set; }

        [Required(ErrorMessage = "Meeting Type is required")]
        public int MeetingTypeID { get; set; }

        [Required(ErrorMessage = "Department is required")]
        public int DepartmentID { get; set; }

        public string? MeetingVenueName { get; set; }
        public string? MeetingTypeName { get; set; }
        public string? DepartmentName { get; set; }

        [Required(ErrorMessage = "Meeting Description is required")]
        public string? MeetingDescription { get; set; }

        [Required(ErrorMessage = "Document Path is required")]
        public string? DocumentPath { get; set; }

        public bool IsCancelled { get; set; }

        public DateTime? CancellationDateTime { get; set; }

        public string? CancellationReason { get; set; }

        public List<SelectListItem>? VenueList { get; set; }
        public List<SelectListItem>? TypeList { get; set; }
        public List<SelectListItem>? DepartmentList { get; set; }
    }
}