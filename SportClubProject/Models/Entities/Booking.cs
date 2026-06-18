

namespace SportClubProject.Models.Entities
{
    public class Booking
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid AthleteId { get; set; }
        public Guid TrainingSessionId { get; set; }

        public DateTime BookingDate { get; set; }

        // relationships
        public virtual Athlete Athlete { get; set; } = null!;
        public virtual TrainingSession TrainingSession { get; set; } = null!;
    }
}
