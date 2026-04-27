using System;
using GymSaaS.Core.Entities.Base;

namespace GymSaaS.Core.Entities
{
    public class GymSubscription : BaseEntity, ITenantEntity
    {
        public Guid GymId { get; set; }
        public string PlanTier { get; set; } = string.Empty; // Basic, Pro, Enterprise
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsActive { get; set; } = true;
        public string? RazorpaySubscriptionId { get; set; }
        public decimal MonthlyPrice { get; set; }

        // Navigation
        public Gym Gym { get; set; } = null!;
    }
}