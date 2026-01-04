using Bim.Synapta.Ehr.Domain.Entities.PrescriptionInformations;
using BIM.SynaptaEHR.Domain;
using System.ComponentModel.DataAnnotations;

namespace Bim.Synapta.Ehr.Domain.Entities.Medications
{
    public class MedicationFrequencyMaster:BaseEntity
    {
        [MaxLength(48)]
        public string Name { get; set; }

        [MaxLength(24)]
        [Required]
        public string Symbol { get; set; }

        [MaxLength(256)]
        public string Description { get; set; }
        public virtual ICollection<PrescriptionDataInformation> PrescriptionDataInformation { get; set; } = new List<PrescriptionDataInformation>();

    }
}
