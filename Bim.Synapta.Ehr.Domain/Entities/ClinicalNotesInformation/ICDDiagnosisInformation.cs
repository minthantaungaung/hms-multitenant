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
    public class ICDDiagnosisInformation : BaseEntity
    {
        public Guid DiagnosisInformationId { get; set; }
        public DiagnosisInformation DiagnosisInformation { get; set; }
        public ICDVersionEnum Version { get; set; }
        [StringLength(255)]
        public string Code { get; set; }
    }
}
