

namespace SportClubProject.Models.Entities
{
    public class Branch
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        //public Guid UserId { get; set; }
        //public Guid TrainingSessionId { get; set; }

        public string Name { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Address { get; set; }=string.Empty;

        public virtual ICollection<User> Users { get; set; }=new HashSet<User>();
        public virtual ICollection<TrainingSession> TrainingSessions { get; set; }=new HashSet<TrainingSession>();
    }
}
