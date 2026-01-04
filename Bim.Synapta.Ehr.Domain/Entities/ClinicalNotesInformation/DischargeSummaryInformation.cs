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

namespace Bim.Synapta.Ehr.Domain.Entities.ClinicalNotesInformation
{
    public class DischargeSummaryInformation : BaseEntity
    {
        public Guid VisitInformationId { get; set; }
        public virtual VisitInformation VisitInformation { get; set; }

        [MaxLength(1024 * 1024 * 10)]
        public string ValueHtml { get; set; }
        public virtual List<StatusMaster> StatusMaster { get; set; }
        public DateTimeOffset? DischargeDate { get; set; }
        public Guid JuniorDoctorId { get; set; }
        public virtual UserMaster JuniorDoctor { get; set; }

        public Guid SignatoryDoctorId { get; set; }
        public virtual UserMaster SignatoryDoctor { get; set; }
    }
}
