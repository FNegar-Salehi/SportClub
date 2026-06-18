

namespace SportClubProject.Models.Entities
{
    public class Athlete
    {   
        public Guid Id { get; set; } = Guid.NewGuid();
        //public Guid BookingId { get; set; }

        public string UserName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;
        public DateTime RegisterDate { get; set; } = DateTime.UtcNow;

        public virtual ICollection<Booking> Bookings { get; set; } = new HashSet<Booking>();
        public virtual ICollection<TrainingPlan> TrainingPlans { get; set; } = new HashSet<TrainingPlan>();
        public virtual ICollection<AthletePlan> AthletePlans { get; set; } = new HashSet<AthletePlan>();

    

}
}
