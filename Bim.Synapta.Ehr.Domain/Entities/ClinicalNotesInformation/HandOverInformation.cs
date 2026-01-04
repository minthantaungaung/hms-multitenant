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
    public class HandOverInformation : BaseEntity
    {
        public Guid VisitInformationId { get; set; }
        public virtual VisitInformation VisitInformation { get; set; }


        //public Guid Session { get; set; }


        [MaxLength(1024 * 1024)]
        public string ValueSituation { get; set; }


        [MaxLength(1024 * 1024)]
        public string ValueBackground { get; set; }


        [MaxLength(1024 * 1024)]
        public string ValueAssessment { get; set; }


        [MaxLength(1024 * 1024)]
        public string ValueRecommendation { get; set; }


        [MaxLength(1024 * 1024)]
        public string ValueNote { get; set; }


        public Guid GivenById { get; set; }
        public virtual UserMaster GivenBy { get; set; }


        public DateTimeOffset? GivenDate { get; set; }


        public Guid ReceivedById { get; set; }
        public virtual UserMaster ReceivedBy { get; set; }


        public DateTimeOffset? ReceivedDate { get; set; }
    }
}
