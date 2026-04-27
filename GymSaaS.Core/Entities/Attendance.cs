using System;
using GymSaaS.Core.Entities.Base;

namespace GymSaaS.Core.Entities
{
    public class Attendance : BaseEntity, ITenantEntity
    {
        public Guid MembershipId { get; set; }
        public Guid GymId { get; set; }
        public DateTime CheckInDate { get; set; }
        public TimeSpan CheckInTime { get; set; }
        public string? CheckInMethod { get; set; } // "Manual", "QR", "NFC"
        public string? CheckedInBy { get; set; }

        // Navigation
        public GymMembership Membership { get; set; } = null!;
        public Gym Gym { get; set; } = null!;
    }
}