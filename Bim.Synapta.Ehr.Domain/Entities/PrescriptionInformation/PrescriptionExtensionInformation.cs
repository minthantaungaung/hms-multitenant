using Bim.Synapta.Ehr.Domain.Entities.UnitMeasurement;
using BIM.SynaptaEHR.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bim.Synapta.Ehr.Domain.Entities.PrescriptionInformations
{
    public class PrescriptionExtensionInformation : BaseEntity
    {
        public Guid? PrescriptionInformationId { get; set; }
        public virtual PrescriptionInformation? PrescriptionInformation { get; set; }

        public decimal? AddDuration { get; set; }

        public Guid? AddDurationUnitMasterId { get; set; }
        public virtual UnitMaster? AddDurationUnit { get; set; }

        public DateTimeOffset? PrevEndDate { get; set; }

        public DateTimeOffset? EndDate { get; set; }

        [StringLength(256)]
        public string? Remark { get; set; }
    }
}
