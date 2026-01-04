using Bim.Synapta.Ehr.Domain.Entities.PrescriptionInformations;
using Bim.Synapta.Ehr.Domain.Entities.PatientAllergies;
using BIM.SynaptaEHR.Domain;
using System.ComponentModel.DataAnnotations;

namespace Bim.Synapta.Ehr.Domain.Entities.DrugItems
{
    public class DrugItemMaster:BaseEntity
    {

        [MaxLength(128)]
        public string Name { get; set; }

        public string ItemCode { get; set; }//unique

        public List<string> CimCodes { get; set; } = new();

        [MaxLength(256)]
        public string Description { get; set; }

        public ICollection<DrugItemDescriptionMaster> DrugItemDescriptionMasters { get; set; } = new List<DrugItemDescriptionMaster>(); 
        public ICollection<DrugItemBatchMaster> DrugItemBatchMasters { get; set; } = new List<DrugItemBatchMaster>(); // have many relation need to revise
        public ICollection<DrugCompositionMaster> DrugCompositionMasters { get; set; } = new List<DrugCompositionMaster>();
        public ICollection<PatientAllergyMaster> PatientAllergyMasters { get; set; } = new List<PatientAllergyMaster>();
        public ICollection<PrescriptionInformation> PrescriptionInformation { get; set; } = new List<PrescriptionInformation>();
        
    }
}
