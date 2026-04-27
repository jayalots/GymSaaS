using System;
using System.Collections.Generic;
using GymSaaS.Core.Entities.Base;

namespace GymSaaS.Core.Entities
{
    public class TrainerPlan : BaseEntity
    {
        public Guid TrainerId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string? ThumbnailUrl { get; set; }
        public string? PdfUrl { get; set; }
        public string? ContentStructure { get; set; } // JSON for structured plans
        public bool IsActive { get; set; } = true;
        public int TotalPurchases { get; set; } = 0;
        public decimal AverageRating { get; set; } = 0;

        // Navigation
        public User Trainer { get; set; } = null!;
        public ICollection<PlanPurchase> Purchases { get; set; } = new List<PlanPurchase>();
    }
}