using Bim.Synapta.Ehr.Domain.Entities.ClinicalNotesInformation;
using Bim.Synapta.Ehr.Domain.Entities.DrugItems;
using BIM.SynaptaEHR.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bim.Synapta.Ehr.Domain.Entities.PatientAllergies
{
    public class PatientAllergyMaster:BaseEntity
    {
        [MaxLength(128)]
        public string Name {  get; set; }

        public Guid? DrugItemMastersId { get; set; }
        public DrugItemMaster? DrugItemMaster { get; set; } 

        public List<string> CimCodes { get; set; } = new();

        public ICollection<PatientAllergyTypeMaster> PatientAllergyTypeMasters { get; set; }=new List<PatientAllergyTypeMaster>();
        public ICollection<PatientAllergyInformation> PatientAllergyInformation { get; set; }=new List<PatientAllergyInformation>();
    }
}
