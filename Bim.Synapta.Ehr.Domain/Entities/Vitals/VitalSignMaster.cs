using Bim.Synapta.Ehr.Domain.Entities.ClinicalNotesInformation;
using BIM.SynaptaEHR.Domain;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bim.Synapta.Ehr.Contracts.Constants.Enums;

namespace Bim.Synapta.Ehr.Domain.Entities.Vitals
{
    public class VitalSignMaster:BaseEntity
    {
        [MaxLength(48)]
        public string Name { get; set; }

        [MaxLength(12)]
        [Required]
        public string Symbol { get; set; }

        public VitalSignInputTypeEnum InputType { get; set; }

        [MaxLength(256)]
        public string Description { get; set; }

        public ICollection<VitalSignValueMaster> VitalSignValueMasters { get; set; }=new List<VitalSignValueMaster>();
        public ICollection<VitalSignDataInformation> VitalSignDataInformation { get; set; }=new List<VitalSignDataInformation>();
    }
}
