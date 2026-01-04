using Bim.Synapta.Ehr.Domain.Entities.Users;
using BIM.SynaptaEHR.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bim.Synapta.Ehr.Domain.Entities.Patients_Visit_Infos
{
    public class ProviderInformation : BaseEntity
    {
        public Guid? VisitId { get; set; }
        public virtual VisitInformation? VisitInformation { get; set; }
        public Guid? ProviderId { get; set; }
        public virtual UserMaster? Provider { get; set; }
        public bool IsPrimary { get; set; } = false;
        public bool VisitPk { get; set; } = false;
        public DateTimeOffset? FromDate { get; set; }
        public DateTimeOffset? IsDate { get; set; }
    }
}
