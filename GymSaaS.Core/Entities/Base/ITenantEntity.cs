using System;

namespace GymSaaS.Core.Entities.Base
{
    public interface ITenantEntity
    {
        Guid GymId { get; set; }
    }
}