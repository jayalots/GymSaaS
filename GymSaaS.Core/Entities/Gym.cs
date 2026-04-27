using System;
using System.Collections.Generic;
using GymSaaS.Core.Entities.Base;
using GymSaaS.Core.Enums;

namespace GymSaaS.Core.Entities
{
    public class Gym : BaseEntity, ITenantEntity
    {
        public Guid OwnerId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty; // 6-digit unique code
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Pincode { get; set; }
        public string? LogoUrl { get; set; }
        public string? WorkingHours { get; set; }
        public bool IsActive { get; set; } = true;
        public GymTier Tier { get; set; } = GymTier.Basic;

        // Tenant discriminator (same as Id for main gym)
        public Guid GymId { get; set; }

        // Navigation properties
        public User Owner { get; set; } = null!;
        public ICollection<GymMembership> Memberships { get; set; } = new List<GymMembership>();
        public ICollection<Plan> Plans { get; set; } = new List<Plan>();
        public ICollection<Notice> Notices { get; set; } = new List<Notice>();
        public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
        public ICollection<AttendanceTarget> AttendanceTargets { get; set; } = new List<AttendanceTarget>();
        public ICollection<GymSubscription> Subscriptions { get; set; } = new List<GymSubscription>();
        public ICollection<NotificationLog> NotificationLogs { get; set; } = new List<NotificationLog>();
    }
}