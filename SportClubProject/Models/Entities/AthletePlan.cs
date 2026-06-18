using SportClubProject.Migrations;

namespace SportClubProject.Models.Entities
{
    public class AthletePlan
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid AthleteId { get; set; }
        public Guid TrainingPlanId { get; set; }

        public DateTime CreateDate { get; set; } 

        public virtual Athlete Athlete { get; set; } = null!;
        public virtual TrainingPlan TrainingPlan { get; set; } = null!;
    }
}
