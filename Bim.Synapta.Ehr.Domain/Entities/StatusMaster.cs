using Bim.Synapta.Ehr.Domain.Entities.ClinicalNotesInformation;
using BIM.SynaptaEHR.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bim.Synapta.Ehr.Contracts.Constants.Enums;

namespace Bim.Synapta.Ehr.Domain.Entities
{
    public class StatusMaster:BaseEntity
    {
        [MaxLength(64)]
        public string Name { get; set; }

        [MaxLength(64)]
        [Required]
        public string Code { get; set; }
        [MaxLength(256)]
        public string Description { get; set; }
        public StatusTypeTypeEnum StatusType { get; set; }

        public Guid DischargeSummaryInformationId { get; set; }
        public virtual DischargeSummaryInformation DischargeSummaryInformation { get; set; }

        public Guid ReferralHistoryInformationId { get; set; }
        public virtual ReferralHistoryInformation ReferralHistoryInformation { get; set; }

    }
}
