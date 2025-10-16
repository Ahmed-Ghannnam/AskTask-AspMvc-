using System;
using System.Collections.Generic;

namespace Final_Project.Models
{
    public class Event : BaseEntity
    {
        public int Year { get; set; }
        public DateTime? From { get; set; }
        public DateTime? To { get; set; }
        public string? Location { get; set; }
        public string Title { get; set; }
        public bool IsCurrentPublished { get; set; } = false;
        public string? Description { get; set; }
        public string? ImagePath { get; set; }

        public ICollection<SubEvent> SubEvents { get; set; } = new List<SubEvent>();
    }
}
