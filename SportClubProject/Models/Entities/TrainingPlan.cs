namespace SportClubProject.Models.Entities
{
    public class TrainingPlan
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid AthleteId { get; set; }
        public Guid TrainerId { get; set; }

        public string Title { get; set; } = string.Empty;
        public string Level { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        public virtual ICollection<AthletePlan> AthletePlans { get; set; } = null!;
        public virtual Trainer Trainer { get; set; } = null!;
    }
}
