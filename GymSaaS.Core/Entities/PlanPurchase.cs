using System;
using GymSaaS.Core.Entities.Base;

namespace GymSaaS.Core.Entities
{
    public class PlanPurchase : BaseEntity
    {
        public Guid BuyerUserId { get; set; }
        public Guid TrainerPlanId { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal CommissionAmount { get; set; }
        public string? PaymentTransactionId { get; set; }
        public DateTime PurchasedAt { get; set; } = DateTime.UtcNow;
        public int? Rating { get; set; }
        public string? Review { get; set; }

        // Navigation
        public User Buyer { get; set; } = null!;
        public TrainerPlan TrainerPlan { get; set; } = null!;
    }
}