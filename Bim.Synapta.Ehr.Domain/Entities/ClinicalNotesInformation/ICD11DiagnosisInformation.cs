using Bim.Synapta.Ehr.Contracts.Constants.Enums;
using BIM.SynaptaEHR.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bim.Synapta.Ehr.Domain.Entities.ClinicalNotesInformation
{
    public class ICD11DiagnosisInformation:BaseEntity
    {
        [StringLength(8)]
        public string Code { get; set; }
        public ICD11CodeTypeEnum Type { get; set; }
        [StringLength(256)]
        public string Description { get; set; }
    }
}
