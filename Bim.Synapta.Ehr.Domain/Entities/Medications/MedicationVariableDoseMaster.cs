using Bim.Synapta.Ehr.Domain.Entities.PrescriptionInformations;
using Bim.Synapta.Ehr.Domain.Entities.UnitMeasurement;
using BIM.SynaptaEHR.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bim.Synapta.Ehr.Domain.Entities.Medications
{
    public class MedicationVariableDoseMaster:BaseEntity
    {
        public string Condition { get; set; }
        public int? Dose { get; set; }

        public Guid? DoseUnitMasterId { get; set; }
        public UnitMaster? DoseUnitMaster { get; set; }

        public Guid? FlowRateUnitMasterId { get; set; }
        public UnitMaster? FlowRateUnitMaster { get; set; }
        [MaxLength(256)]
        public string Description { get; set; }
        public virtual ICollection<PrescriptionDataInformation> PrescriptionDataInformation { get; set; } = new List<PrescriptionDataInformation>();

    }
}
