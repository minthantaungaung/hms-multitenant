using Bim.Synapta.Ehr.Domain.Entities;
using Bim.Synapta.Ehr.Domain.Entities.Patients_Visit_Infos;
using Bim.Synapta.Ehr.Domain.Entities.Users;
using BIM.SynaptaEHR.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bim.Synapta.Ehr.Contracts.Constants.Enums;

namespace Bim.Synapta.Ehr.Domain.Entities.ClinicalNotesInformation
{
    public class ReferralHistoryInformation : BaseEntity
    {
        public Guid VisitInformationId { get; set; }
        public virtual VisitInformation VisitInformation { get; set; }


        public DateTimeOffset? ReferralDate { get; set; }


        public Guid ReferFromId { get; set; }
        public virtual UserMaster ReferFrom { get; set; }


        public Guid ReferToId { get; set; }
        public virtual UserMaster ReferTo { get; set; }


        public ReferTypeEnum ReferralType { get; set; }
        public ReferralPriorityEnum Priority { get; set; }


        public virtual ICollection<StatusMaster> ReferralStatuses { get; set; } = new List<StatusMaster>();


        [MaxLength(1024 * 1024 * 5)]
        public string ReferralNote { get; set; }


        [MaxLength(1024 * 1024)]
        public string ReceivedNote { get; set; }


        public DateTimeOffset? ReceivedDate { get; set; }
    }
}
