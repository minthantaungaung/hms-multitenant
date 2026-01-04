using Bim.Synapta.Ehr.Domain.Entities.PrescriptionInformations;
using Bim.Synapta.Ehr.Domain.Entities.ClinicalNotesInformation;
using Bim.Synapta.Ehr.Domain.Entities.DrugItems;
using Bim.Synapta.Ehr.Domain.Entities.Medications;
using BIM.SynaptaEHR.Domain;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bim.Synapta.Ehr.Domain.Entities.UnitMeasurement
{
    public class UnitMaster:BaseEntity
    {

        [MaxLength(48)]
        public string Name { get; set; }

        [MaxLength(64)]
        [Required]
        public string Symbol { get; set; }

        [MaxLength(256)]
        public string Description { get; set; }
        public ICollection<UnitCategoryMaster> UnitCategoryMasters { get; set; }=new HashSet<UnitCategoryMaster>();
        public ICollection<UnitConversionMaster> UnitAConversionsMaster { get; set; } = new HashSet<UnitConversionMaster>();
        public ICollection<UnitConversionMaster> UnitBConversionsMaster { get; set; } = new HashSet<UnitConversionMaster>();

        public ICollection<DrugItemBatchMaster> DrugItemBatchMasters { get; set; } = new List<DrugItemBatchMaster>();
        public ICollection<DrugCompositionMaster> DrugCompositionMasters { get; set; } = new List<DrugCompositionMaster>();
        public ICollection<MedicationVariableDoseMaster> FlowRate_MedicationVariableDoseMasters { get; set; }=new List<MedicationVariableDoseMaster>();
        public ICollection<MedicationVariableDoseMaster> Dose_MedicationVariableDoseMasters { get; set; }=new List<MedicationVariableDoseMaster>();
        public ICollection<VitalSignDataInformation> VitalSignDataInformation { get; set; }=new List<VitalSignDataInformation>();
        public virtual ICollection<PrescriptionDataInformation> PrescriptionDataInformation { get; set; } = new List<PrescriptionDataInformation>();
        public virtual ICollection<PrescriptionDoseInformation> DosePrescriptionDoseInformation { get; set; } = new List<PrescriptionDoseInformation>();
        public virtual ICollection<PrescriptionDoseInformation> FlowRatePrescriptionDoseInformation { get; set; } = new List<PrescriptionDoseInformation>();
        public virtual ICollection<PrescriptionDoseInformation> WithinDurationPrescriptionDoseInformation { get; set; } = new List<PrescriptionDoseInformation>();
        public virtual ICollection<PrescriptionExtensionInformation> PrescriptionExtensionInformations { get; set; } = new List<PrescriptionExtensionInformation>();

    }
}
