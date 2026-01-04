using BIM.SynaptaEHR.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bim.Synapta.Ehr.Domain.Entities.PatientAllergies
{
    public class PatientAllergyTypeMaster:BaseEntity
    {
        [MaxLength(128)]
        public string Name { get; set; }

        [MaxLength(256)]
        public string Description { get; set; }

        public Guid PatientAllergyMasterId { get; set; }
        public PatientAllergyMaster PatientAllergyMaster { get; set; }
    }
}
