using System;
using GymSaaS.Core.Entities.Base;

namespace GymSaaS.Core.Entities
{
    public class Notice : BaseEntity, ITenantEntity
    {
        public Guid GymId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;
        public bool IsPublic { get; set; } = true;
        public DateTime? ExpiresAt { get; set; }
        public string? ImageUrl { get; set; }

        // Navigation
        public Gym Gym { get; set; } = null!;
    }
}