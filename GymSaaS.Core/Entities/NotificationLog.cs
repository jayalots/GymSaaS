using System;
using GymSaaS.Core.Entities.Base;
using GymSaaS.Core.Enums;

namespace GymSaaS.Core.Entities
{
    public class NotificationLog : BaseEntity, ITenantEntity
    {
        public Guid GymId { get; set; }
        public Guid? UserId { get; set; }
        public NotificationType Type { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;
        public string? Channel { get; set; } // "WhatsApp", "SMS", "Push", "Email"
        public bool IsSent { get; set; }
        public DateTime? SentAt { get; set; }
        public string? ErrorMessage { get; set; }

        // Navigation
        public Gym Gym { get; set; } = null!;
    }
}