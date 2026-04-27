using System;
using System.Collections.Generic;
using GymSaaS.Core.Entities.Base;

namespace GymSaaS.Core.Entities
{
    public class Plan : BaseEntity, ITenantEntity
    {
        public Guid GymId { get; set; }
        public string Name { get; set; } = string.Empty; // Monthly, Quarterly, Annual
        public int DurationDays { get; set; }
        public decimal Price { get; set; }
        public string? Description { get; set; }
        public bool IsActive { get; set; } = true;
        public int? DiscountPercent { get; set; }

        // Navigation
        public Gym Gym { get; set; } = null!;
        public ICollection<GymMembership> Memberships { get; set; } = new List<GymMembership>();
    }
}