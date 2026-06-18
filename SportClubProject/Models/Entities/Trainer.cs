

namespace SportClubProject.Models.Entities
{
    public class Trainer
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public string UserName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Speciality { get; set; } = string.Empty;

        public virtual ICollection<TrainingSession> TrainingSessions { get; set; } = new HashSet<TrainingSession>();
        public virtual ICollection<TrainingPlan> TrainingPlans { get; set; } = new HashSet<TrainingPlan>();
        public virtual ICollection<AthletePlan> AthletePlans { get; set; } = new HashSet<AthletePlan>();
    }
}
