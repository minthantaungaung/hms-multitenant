using Bim.Synapta.Ehr.Domain.Entities.Patients_Visit_Infos;
using BIM.SynaptaEHR.Domain;
using System.ComponentModel.DataAnnotations;
using Bim.Synapta.Ehr.Contracts.Constants.Enums;

namespace Bim.Synapta.Ehr.Domain.Entities.ClinicalNotesInformation
{
    public class DiagnosisInformation : BaseEntity
    {
        public Guid? VisitInformationId { get; set; }
        public virtual VisitInformation? VisitInformation { get; set; }

        //public Guid? SessionId { get; set; }
        public ClinicalNoteCategoryEnum? Category { get; set; }

        [StringLength(512)]
        public string? Text { get; set; }

        public DiagnosisTypeEnum? Type { get; set; }

        public SecondaryDiagnosisTypeEnum? SecondaryType { get; set; }

        public virtual ICollection<ICDDiagnosisInformation> ICDDiagnosisInformation { get; set; } = new HashSet<ICDDiagnosisInformation>();
    }
}
