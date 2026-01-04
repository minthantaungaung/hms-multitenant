using Bim.Synapta.Ehr.Domain.Entities;
using BIM.SynaptaEHR.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bim.Synapta.Ehr.Domain.Entities.Patients_Visit_Infos
{
    public class VisitStatusInformation : BaseEntity
    {
        public Guid? VisitId { get; set; }
        public virtual VisitInformation? Visit { get; set; }
        public Guid? StatusMasterId { get; set; }
        public virtual StatusMaster? Status { get; set; }
        public DateTimeOffset? FromDate { get; set; }
        public DateTimeOffset? IsDate { get; set; }
    }
}
