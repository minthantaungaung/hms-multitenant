using Bim.Synapta.Ehr.Domain.Entities.Patients_Visit_Infos;
using BIM.SynaptaEHR.Domain;
using System.ComponentModel.DataAnnotations;
using Bim.Synapta.Ehr.Contracts.Constants.Enums;

namespace Bim.Synapta.Ehr.Domain.Entities.ClinicalNotesInformation
{
    public class ClinicalNoteInformation : BaseEntity
    {
        public Guid VisitInformationId { get; set; }
        public virtual VisitInformation VisitInformation { get; set; }


        public Guid Session { get; set; }


        [MaxLength(1024 * 1024)]
        public string TextHtml { get; set; }


        public ClinicalNoteTypeEnum Type { get; set; }
        public ClinicalNoteCategoryEnum Category { get; set; }
        public List<string> Codes { get; set; }
    }
}
