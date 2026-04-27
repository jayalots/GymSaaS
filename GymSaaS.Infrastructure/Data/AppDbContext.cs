using Microsoft.EntityFrameworkCore;
using GymSaaS.Core.Entities;
using GymSaaS.Core.Entities.Base;

namespace GymSaaS.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext() { }
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // DbSets
        public DbSet<User> Users { get; set; }
        public DbSet<Gym> Gyms { get; set; }
        public DbSet<Plan> Plans { get; set; }
        public DbSet<GymMembership> GymMemberships { get; set; }
        public DbSet<FeePayment> FeePayments { get; set; }
        public DbSet<Attendance> Attendances { get; set; }
        public DbSet<Notice> Notices { get; set; }
        public DbSet<AttendanceTarget> AttendanceTargets { get; set; }
        public DbSet<TrainerPlan> TrainerPlans { get; set; }
        public DbSet<PlanPurchase> PlanPurchases { get; set; }
        public DbSet<GymSubscription> GymSubscriptions { get; set; }
        public DbSet<NotificationLog> NotificationLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User Configuration
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.Phone).IsUnique();
                entity.HasIndex(e => e.Email);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Phone).IsRequired().HasMaxLength(15);
                entity.Property(e => e.Email).HasMaxLength(100);
            });

            // Gym Configuration
            modelBuilder.Entity<Gym>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.Code).IsUnique();
                entity.HasIndex(e => e.GymId);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Code).IsRequired().HasMaxLength(6);
                entity.Property(e => e.City).HasMaxLength(100);
                entity.Property(e => e.State).HasMaxLength(100);
                entity.Property(e => e.Pincode).HasMaxLength(10);

                // Owner relationship
                entity.HasOne(e => e.Owner)
                    .WithMany()
                    .HasForeignKey(e => e.OwnerId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Plan Configuration
            modelBuilder.Entity<Plan>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.GymId);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Price).HasPrecision(18, 2);

                entity.HasOne(e => e.Gym)
                    .WithMany(e => e.Plans)
                    .HasForeignKey(e => e.GymId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // GymMembership Configuration
            modelBuilder.Entity<GymMembership>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.UserId);
                entity.HasIndex(e => e.GymId);
                entity.HasIndex(e => e.Status);
                entity.HasIndex(e => e.EndDate);
                entity.HasIndex(e => e.JoinRequestStatus);

                entity.Property(e => e.DiscountAmount).HasPrecision(18, 2);
                entity.Property(e => e.Notes).HasMaxLength(500);

                entity.HasOne(e => e.User)
                    .WithMany(e => e.GymMemberships)
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Gym)
                    .WithMany(e => e.Memberships)
                    .HasForeignKey(e => e.GymId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Plan)
                    .WithMany(e => e.Memberships)
                    .HasForeignKey(e => e.PlanId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // FeePayment Configuration
            modelBuilder.Entity<FeePayment>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.MembershipId);
                entity.HasIndex(e => e.PaidAt);
                entity.Property(e => e.Amount).HasPrecision(18, 2);
                entity.Property(e => e.TransactionId).HasMaxLength(100);
                entity.Property(e => e.ReceiptUrl).HasMaxLength(500);

                entity.HasOne(e => e.Membership)
                    .WithMany(e => e.FeePayments)
                    .HasForeignKey(e => e.MembershipId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Attendance Configuration
            modelBuilder.Entity<Attendance>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.MembershipId);
                entity.HasIndex(e => e.CheckInDate);
                entity.HasIndex(e => new { e.MembershipId, e.CheckInDate }).IsUnique();

                entity.HasOne(e => e.Membership)
                    .WithMany(e => e.Attendances)
                    .HasForeignKey(e => e.MembershipId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Notice Configuration
            modelBuilder.Entity<Notice>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.GymId);
                entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Body).IsRequired();

                entity.HasOne(e => e.Gym)
                    .WithMany(e => e.Notices)
                    .HasForeignKey(e => e.GymId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // AttendanceTarget Configuration
            modelBuilder.Entity<AttendanceTarget>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => new { e.GymId, e.Year, e.Month }).IsUnique();

                entity.HasOne(e => e.Gym)
                    .WithMany(e => e.AttendanceTargets)
                    .HasForeignKey(e => e.GymId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // TrainerPlan Configuration
            modelBuilder.Entity<TrainerPlan>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.TrainerId);
                entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Price).HasPrecision(18, 2);
                entity.Property(e => e.ContentStructure).HasColumnType("nvarchar(max)");

                entity.HasOne(e => e.Trainer)
                    .WithMany(e => e.TrainerPlans)
                    .HasForeignKey(e => e.TrainerId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // PlanPurchase Configuration
            modelBuilder.Entity<PlanPurchase>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.BuyerUserId);
                entity.HasIndex(e => e.TrainerPlanId);
                entity.Property(e => e.PaidAmount).HasPrecision(18, 2);
                entity.Property(e => e.CommissionAmount).HasPrecision(18, 2);

                entity.HasOne(e => e.Buyer)
                    .WithMany(e => e.PlanPurchases)
                    .HasForeignKey(e => e.BuyerUserId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.TrainerPlan)
                    .WithMany(e => e.Purchases)
                    .HasForeignKey(e => e.TrainerPlanId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // GymSubscription Configuration
            modelBuilder.Entity<GymSubscription>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.GymId);
                entity.Property(e => e.PlanTier).IsRequired().HasMaxLength(50);
                entity.Property(e => e.MonthlyPrice).HasPrecision(18, 2);

                entity.HasOne(e => e.Gym)
                    .WithMany(e => e.Subscriptions)
                    .HasForeignKey(e => e.GymId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // NotificationLog Configuration
            modelBuilder.Entity<NotificationLog>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.GymId);
                entity.HasIndex(e => e.IsSent);
                entity.Property(e => e.Title).HasMaxLength(200);

                entity.HasOne(e => e.Gym)
                    .WithMany(e => e.NotificationLogs)
                    .HasForeignKey(e => e.GymId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }

        // Global Query Filter for Multi-tenancy
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Tenant filtering will be applied in the repository layer
            base.OnConfiguring(optionsBuilder);
        }
    }
}