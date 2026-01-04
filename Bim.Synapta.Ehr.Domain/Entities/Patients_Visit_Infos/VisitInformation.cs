using Bim.Synapta.Ehr.Domain.Entities.PrescriptionInformations;
using Bim.Synapta.Ehr.Domain.Entities.TemplateDataInformations;
using Bim.Synapta.Ehr.Domain.Entities.ClinicalNotesInformation;
using BIM.SynaptaEHR.Domain;
using System.ComponentModel.DataAnnotations;
using Bim.Synapta.Ehr.Contracts.Constants.Enums;

namespace Bim.Synapta.Ehr.Domain.Entities.Patients_Visit_Infos
{
    public class VisitInformation : BaseEntity
    {
        public Guid? PatientId { get; set; }
        public virtual PatientInformation? Patient { get; set; }

        [StringLength(24)]
        public string? VisitId { get; set; }

        public OpIpEdEnum? Type { get; set; }
        public VisitSubTypeEnum? SubType { get; set; }

        public TriAgeLevelEnum? TriageLevel { get; set; }

        public virtual ICollection<ProviderInformation> ProviderInformation { get; set; } = new List<ProviderInformation>();
        public virtual ICollection<VisitStatusInformation> VisitStatusInformation { get; set; } = new List<VisitStatusInformation>();
        public virtual ICollection<DischargeSummaryInformation> DischargeSummaryInformation { get; set; } = new List<DischargeSummaryInformation>();
        public virtual ICollection<AttachmentDataInformation> AttachmentDataInformation { get; set; } = new List<AttachmentDataInformation>();
        public virtual ICollection<ClinicalNoteInformation> ClinicalNoteInformation { get; set; } = new List<ClinicalNoteInformation>();
        public virtual ICollection<DiagnosisInformation> DiagnosisInformation { get; set; } = new List<DiagnosisInformation>();
        public virtual ICollection<HandOverInformation> HandOverInformation { get; set; } = new List<HandOverInformation>();
        public virtual ICollection<NonDrugOrderInformation> NonDrugOrderInformation { get; set; } = new List<NonDrugOrderInformation>();
        public virtual ICollection<PatientAllergyInformation> PatientAllergyInformation { get; set; } = new List<PatientAllergyInformation>();
        public virtual ICollection<ProgressNoteInformation> ProgressNoteInformation { get; set; } = new List<ProgressNoteInformation>();
        public virtual ICollection<ReferralHistoryInformation> ReferralHistoryInformation { get; set; } = new List<ReferralHistoryInformation>();
        public virtual ICollection<VitalBasedScoreInformation> VitalBasedScoreInformation { get; set; } = new List<VitalBasedScoreInformation>();
        public virtual ICollection<VitalSignDataInformation> VitalSignDataInformation { get; set; } = new List<VitalSignDataInformation>();
        public virtual ICollection<TemplateDataInformation> TemplateDataInformation { get; set; } = new List<TemplateDataInformation>();
        public virtual ICollection<PrescriptionInformation> PrescriptionInformation { get; set; } = new List<PrescriptionInformation>();

    }
}
