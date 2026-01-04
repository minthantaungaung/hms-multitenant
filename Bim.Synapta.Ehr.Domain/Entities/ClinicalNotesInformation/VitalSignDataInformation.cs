using Bim.Synapta.Ehr.Domain.Entities.Patients_Visit_Infos;
using Bim.Synapta.Ehr.Domain.Entities.UnitMeasurement;
using Bim.Synapta.Ehr.Domain.Entities.Vitals;
using BIM.SynaptaEHR.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bim.Synapta.Ehr.Domain.Entities.ClinicalNotesInformation
{
    public class VitalSignDataInformation:BaseEntity
    {
        public Guid VisitInformationId { get; set; }
        public virtual VisitInformation VisitInformation { get; set; }


        //public Guid Session { get; set; }


        [MaxLength(64)]
        public string ValueText { get; set; }


        public decimal? ValueNumber { get; set; }
        public DateTimeOffset? ValueDate { get; set; }


        public Guid VitalSignValueMasterId { get; set; }
        public virtual VitalSignValueMaster ValueItem { get; set; }


        public Guid VitalSignMasterId { get; set; }
        public virtual VitalSignMaster VitalSign { get; set; }


        public Guid UnitMasterId { get; set; }
        public virtual UnitMaster VitalSignUnit { get; set; }
    }
}
