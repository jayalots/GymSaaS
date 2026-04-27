using System;
using GymSaaS.Core.Entities.Base;
using GymSaaS.Core.Enums;

namespace GymSaaS.Core.Entities
{
    public class FeePayment : BaseEntity, ITenantEntity
    {
        public Guid MembershipId { get; set; }
        public Guid GymId { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaidAt { get; set; } = DateTime.UtcNow;
        public PaymentMethod Method { get; set; }
        public string? TransactionId { get; set; }
        public string? ReceiptUrl { get; set; }
        public string? Notes { get; set; }

        // Navigation
        public GymMembership Membership { get; set; } = null!;
        public Gym Gym { get; set; } = null!;
    }
}