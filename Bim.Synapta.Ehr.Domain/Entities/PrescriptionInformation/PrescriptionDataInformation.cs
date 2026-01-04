using Bim.Synapta.Ehr.Domain.Entities.Medications;
using Bim.Synapta.Ehr.Domain.Entities.UnitMeasurement;
using BIM.SynaptaEHR.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bim.Synapta.Ehr.Contracts.Constants.Enums;

namespace Bim.Synapta.Ehr.Domain.Entities.PrescriptionInformations
{
    public class PrescriptionDataInformation : BaseEntity
    {
        public Guid? PrescriptionInformationId { get; set; }
        public virtual PrescriptionInformation? PrescriptionInformation { get; set; }

        public Guid? RouteMedicationRouteMasterId { get; set; }
        public virtual MedicationRouteMaster? Route { get; set; }

        public bool IsVariableDose { get; set; }

        public bool IsInfusionDose { get; set; }

        public virtual ICollection<PrescriptionDoseInformation> PrescriptionDoseInformation { get; set; } = new HashSet<PrescriptionDoseInformation>();

        public Guid? MedicationFrequencyMasterId { get; set; }
        public virtual MedicationFrequencyMaster? MedicationFrequencyMaster { get; set; }

        public string? Duration { get; set; }

        public Guid? UnitMasterId { get; set; }
        public virtual UnitMaster? UnitMaster { get; set; }

        [StringLength(1024)]
        public string? Remark { get; set; }

        public FoodRelationEnum? FoodRelation { get; set; }

        public Guid? MedicationVariableDoseMasterId { get; set; }
        public virtual MedicationVariableDoseMaster? MedicationVariableDoseMaster { get; set; }
    }
}
