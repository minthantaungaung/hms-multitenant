using Bim.Synapta.Ehr.Domain.Entities.Patients_Visit_Infos;
using Bim.Synapta.Ehr.Domain.Entities.Users;
using BIM.SynaptaEHR.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bim.Synapta.Ehr.Domain.Entities.ClinicalNotesInformation
{
    public class NonDrugOrderInformation:BaseEntity
    {
        public Guid VisitInformationId { get; set; }
        public virtual VisitInformation VisitInformation { get; set; }

        [MaxLength(1024 * 1024)]
        public string OrderText { get; set; }

        [MaxLength(1024 * 1024)]
        public string ResponseText { get; set; }
        public Guid OrderedById { get; set; }
        public virtual UserMaster OrderedBy { get; set; }
        public DateTimeOffset? OrderedDate { get; set; }
        public Guid RespondedById { get; set; }
        public virtual UserMaster RespondedBy { get; set; }
        public DateTimeOffset? RespondedDate { get; set; }
    }
}
