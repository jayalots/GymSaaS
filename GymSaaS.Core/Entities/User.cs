using System;
using System.Collections.Generic;
using GymSaaS.Core.Entities.Base;
using GymSaaS.Core.Enums;

namespace GymSaaS.Core.Entities
{
    public class User : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        
        public string? Email { get; set; }
        public string? ProfilePicUrl { get; set; }
        public UserRole Role { get; set; } = UserRole.Member;
        public DateTime? DateOfBirth { get; set; }
        public bool IsPhoneVerified { get; set; } = false;
        public DateTime? LastLoginAt { get; set; }
        public string? RefreshToken { get; set; }
        public DateTime? RefreshTokenExpiryTime { get; set; }

        // Navigation properties
        public ICollection<GymMembership> GymMemberships { get; set; } = new List<GymMembership>();
        public ICollection<TrainerPlan> TrainerPlans { get; set; } = new List<TrainerPlan>();
        public ICollection<PlanPurchase> PlanPurchases { get; set; } = new List<PlanPurchase>();
    }
}