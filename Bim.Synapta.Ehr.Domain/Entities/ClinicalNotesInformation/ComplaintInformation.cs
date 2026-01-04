using Bim.Synapta.Ehr.Contracts.Constants.Enums;
using BIM.SynaptaEHR.Domain;
using System.ComponentModel.DataAnnotations;

namespace Bim.Synapta.Ehr.Domain.Entities.ClinicalNotesInformation
{
    public class ComplaintInformation : BaseEntity
    {
        //public Guid Session { get; set; }


        [MaxLength(255)]
        public string Text { get; set; }


        public List<string> Codes { get; set; }
        public SeverityLevel4Enum Severity { get; set; }


        [MaxLength(24)]
        public string SeverityCode { get; set; }

        public SeverityLevelEnum? SeverityLevel { get; set; }
        public OnSetNatureEnum OnsetNature { get; set; }
        public OnsetTypeEnum OnsetType { get; set; }
        public DateTimeOffset OnsetDateTime { get; set; }
        public DateTimeOffset EndDateTime { get; set; }
        public int OnsetAge { get; set; }
        public AgeUnitEnum OnsetAgeUnit { get; set; }
    }
}
