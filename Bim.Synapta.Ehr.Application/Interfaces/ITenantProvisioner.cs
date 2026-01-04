using Bim.Synapta.Ehr.Domain.Entities.Master;
using System;
using System.Collections.Generic;
using System.Text;

namespace Bim.Synapta.Ehr.Application.Interfaces
{
    public interface ITenantProvisioner
    {
        Task ProvisionAsync(Tenant tenant, CancellationToken ct);
    }
}
