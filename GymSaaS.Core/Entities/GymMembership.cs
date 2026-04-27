using System;
using System.Collections.Generic;
using GymSaaS.Core.Entities.Base;
using GymSaaS.Core.Enums;

namespace GymSaaS.Core.Entities
{
    public class GymMembership : BaseEntity, ITenantEntity
    {
        public Guid UserId { get; set; }
        public Guid GymId { get; set; }
        public Guid PlanId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public MembershipStatus Status { get; set; } = MembershipStatus.Active;
        public JoinRequestStatus JoinRequestStatus { get; set; } = JoinRequestStatus.Pending;
        public decimal? DiscountAmount { get; set; }
        public string? Notes { get; set; }

        // Navigation properties
        public User User { get; set; } = null!;
        public Gym Gym { get; set; } = null!;
        public Plan Plan { get; set; } = null!;
        public ICollection<FeePayment> FeePayments { get; set; } = new List<FeePayment>();
        public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
    }
}