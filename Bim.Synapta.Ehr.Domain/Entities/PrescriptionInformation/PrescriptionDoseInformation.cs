using Bim.Synapta.Ehr.Domain.Entities.UnitMeasurement;
using BIM.SynaptaEHR.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bim.Synapta.Ehr.Domain.Entities.PrescriptionInformations
{
    public class PrescriptionDoseInformation : BaseEntity
    {
        public Guid? PrescriptionDataInformationId { get; set; }
        public virtual PrescriptionDataInformation? PrescriptionDataInformation { get; set; }

        public decimal? Dose { get; set; }

        public Guid? DoseUnitMasterId { get; set; }
        public virtual UnitMaster? DoseUnit { get; set; }

        public decimal? FlowRate { get; set; }

        public Guid? FlowRateUnitMasterId { get; set; }
        public virtual UnitMaster? FlowRateUnit { get; set; }

        public decimal? WithinDuration { get; set; }

        public Guid? WithinDurationUnitMasterId { get; set; }
        public virtual UnitMaster? WithinDurationUnit { get; set; }
    }
}
