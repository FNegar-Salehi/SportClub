

namespace SportClubProject.Models.Entities
{
    public class TrainingSession
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid BranchId { get; set; }
        public Guid TrainerId { get; set; }
        //public Guid BookingId { get; set; }

        public string Title { get; set; } = string.Empty;
        public int Capacity { get; set; }
        public DateTime StartTime { get; set; } 
        public DateTime EndTime { get; set; }
        

        public virtual Branch Branch { get; set; } = null!;
        public virtual Trainer Trainer { get; set; } = null!;
        public virtual ICollection<Booking> Bookings { get; set; } = new HashSet<Booking>();

    }
}
