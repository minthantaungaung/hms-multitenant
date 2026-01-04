using Bim.Synapta.Ehr.Domain.Entities.ClinicalNotesInformation;
using BIM.SynaptaEHR.Domain;
using System.ComponentModel.DataAnnotations;

namespace Bim.Synapta.Ehr.Domain.Entities.Vitals
{
    public class VitalSignValueMaster:BaseEntity
    {
        [MaxLength(128)]
        public string Name { get; set; }

        [MaxLength(12)]
        [Required]
        public string Symbol { get; set; }
       
        [MaxLength(256)]
        public string Description { get; set; }

        public Guid VitalSignMasterId { get; set; }
        public VitalSignMaster VitalSignMaster { get; set; }

        public virtual List<VitalSignDataInformation> VitalSignDataInformation { get; set; } = new List<VitalSignDataInformation>();

    }
}
