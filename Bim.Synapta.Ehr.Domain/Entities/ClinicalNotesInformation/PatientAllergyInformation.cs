using Bim.Synapta.Ehr.Domain.Entities.PatientAllergies;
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
    public class PatientAllergyInformation : BaseEntity
    {
        public Guid VisitInformationId { get; set; }
        public virtual VisitInformation VisitInformation { get; set; }
        public Guid PatientAllergyMasterId { get; set; }
        public virtual PatientAllergyMaster Allergiclient { get; set; }
        public SeverityLevelEnum Severity { get; set; }
        public DateTimeOffset? EventDate { get; set; }

        [MaxLength(512)]
        public string Description { get; set; }

    }
}
