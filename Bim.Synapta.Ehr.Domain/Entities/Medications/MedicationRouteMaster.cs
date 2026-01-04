using Bim.Synapta.Ehr.Contracts.Constants.Enums;
using Bim.Synapta.Ehr.Domain.Entities.PrescriptionInformations;
using BIM.SynaptaEHR.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bim.Synapta.Ehr.Domain.Entities.Medications
{
    public class MedicationRouteMaster:BaseEntity
    {
        [MaxLength(48)]
        public string Name { get; set; }

        [MaxLength(24)]
        [Required]
        public string Symbol { get; set; }

        public MedicationRouteGroupEnum Group { get; set; }  //need to ask enum

        [MaxLength(256)]
        public string Description { get; set; }
        public virtual ICollection<PrescriptionDataInformation> PrescriptionDataInformation { get; set; } = new List<PrescriptionDataInformation>();

    }
}
