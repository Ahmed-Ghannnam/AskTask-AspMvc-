using System;

namespace Final_Project.Models
{
    public class SubEvent : BaseEntity
    {
        public Guid EventId { get; set; }
        public Event Event { get; set; }

        public string Title { get; set; }
        public string Day { get; set; }
        public DateTime? Date { get; set; }
        public string Location { get; set; }
        public string? ExtraFields { get; set; }
    }
}
