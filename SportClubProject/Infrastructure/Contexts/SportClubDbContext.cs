using Microsoft.EntityFrameworkCore;
using SportClubProject.Models.Entities;

namespace SportClubProject.Infrastructure.Contexts
{
    public class SportClubDbContext : DbContext
    {
        public SportClubDbContext(DbContextOptions options) : base(options)
        {
        }
        public DbSet<Athlete> Athletes => Set<Athlete>();
        public DbSet<Branch> Branches => Set<Branch>();
        public DbSet<Trainer> Trainers => Set<Trainer>();
        public DbSet<Booking> Bookings => Set<Booking>();
        public DbSet<TrainingSession> TrainingSessions => Set<TrainingSession>();
        public DbSet<User> Users => Set<User>();
        public DbSet<TrainingPlan> TrainingPlans => Set<TrainingPlan>();
        public DbSet<AthletePlan> AthletePlans => Set<AthletePlan>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>()
                .HasOne(u => u.Branch)
                .WithMany(b => b.Users)
                .HasForeignKey(u => u.BranchId);

            modelBuilder.Entity<TrainingSession>()
                .HasOne(ts => ts.Branch)
                .WithMany(b => b.TrainingSessions)
                .HasForeignKey(ts => ts.BranchId);

            modelBuilder.Entity<TrainingSession>()
                .HasOne(ts => ts.Trainer)
                .WithMany(t => t.TrainingSessions)
                .HasForeignKey(ts => ts.TrainerId);

            modelBuilder.Entity<Booking>()
                .HasOne(b => b.TrainingSession)
                .WithMany(ts => ts.Bookings)
                .HasForeignKey(b => b.TrainingSessionId);

            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Athlete)
                .WithMany(a => a.Bookings)
                .HasForeignKey(b => b.AthleteId);

            modelBuilder.Entity<AthletePlan>()
               .HasOne(ap => ap.Athlete)
               .WithMany(a => a.AthletePlans)
               .HasForeignKey(ap => ap.AthleteId);

            modelBuilder.Entity<AthletePlan>()
              .HasOne(ap => ap.TrainingPlan)
              .WithMany(tp => tp.AthletePlans)
              .HasForeignKey(ap => ap.TrainingPlanId);

            modelBuilder.Entity<TrainingPlan>()
              .HasOne(tp => tp.Trainer)
              .WithMany(t => t.TrainingPlans)
              .HasForeignKey(tp => tp.TrainerId);


        }

    }
}
