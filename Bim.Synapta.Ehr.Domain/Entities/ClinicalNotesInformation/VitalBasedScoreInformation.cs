using Bim.Synapta.Ehr.Domain.Entities.Patients_Visit_Infos;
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
    public class VitalBasedScoreInformation:BaseEntity
    {
        public Guid VisitInformationId { get; set; }
        public virtual VisitInformation VisitInformation { get; set; }

        //public Guid Session { get; set; }
        public decimal Score { get; set; }
        public VitalBaseScoreTypeEnum ScoreType { get; set; }

        [MaxLength(256)]
        public string ActionTaken { get; set; }
        public List<string> ActionCodes { get; set; }
    }
}
