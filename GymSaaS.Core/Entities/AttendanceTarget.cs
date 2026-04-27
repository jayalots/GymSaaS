using System;
using GymSaaS.Core.Entities.Base;

namespace GymSaaS.Core.Entities
{
    public class AttendanceTarget : BaseEntity, ITenantEntity
    {
        public Guid GymId { get; set; }
        public int Year { get; set; }
        public int Month { get; set; }
        public int TargetDays { get; set; }

        // Navigation
        public Gym Gym { get; set; } = null!;
    }
}