using System;
using System.ComponentModel.DataAnnotations;

namespace Final_Project.DTOs
{
    public class SubEventDto
    {
        public Guid? Id { get; set; }

        [Required(ErrorMessage = "SubEvent title is required")]
        [StringLength(200, ErrorMessage = "Title cannot exceed 200 characters")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Day is required")]
        public string Day { get; set; }

        [DataType(DataType.Date)]
        public DateTime? Date { get; set; }

        [Required(ErrorMessage = "Location is required")]
        [StringLength(200, ErrorMessage = "Location cannot exceed 200 characters")]
        public string Location { get; set; }

        public string? ExtraFields { get; set; }
    }
}
