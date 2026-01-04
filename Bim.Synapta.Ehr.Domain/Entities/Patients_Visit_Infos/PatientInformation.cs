using Bim.Synapta.Ehr.Domain.Entities.AppointmentInformations;
using Bim.Synapta.Ehr.Domain.Entities.TemplateDataInformations;
using BIM.SynaptaEHR.Domain;
using System.ComponentModel.DataAnnotations;

namespace Bim.Synapta.Ehr.Domain.Entities.Patients_Visit_Infos
{
    public class PatientInformation : BaseEntity
    {
        public Guid? TitleId { get; set; }
        public virtual TitleMaster? Title { get; set; }

        [Required]
        [StringLength(48)]
        public string FirstName { get; set; } = string.Empty;

        [StringLength(48)]
        public string? MiddleName { get; set; }
        [StringLength(48)]
        public string? LastName { get; set; }

        public DateTimeOffset? FromDate { get; set; }

        public DateTimeOffset? IsDate { get; set; }

        public virtual ICollection<TitleInformation> TitleInformation { get; set; } = new HashSet<TitleInformation>();
        public virtual ICollection<AddressInformation> AddressInformation { get; set; } = new HashSet<AddressInformation>();
        public virtual ICollection<ContactInformation> ContactInformation { get; set; } = new HashSet<ContactInformation>();
        public virtual ICollection<CardInformation> CardInformation { get; set; } = new HashSet<CardInformation>();
        public virtual ICollection<MaritalStatusInformation> MaritalStatusInformation { get; set; } = new HashSet<MaritalStatusInformation>();
        public virtual ICollection<OccupationInformation> OccupationInformation { get; set; } = new HashSet<OccupationInformation>();
        public virtual ICollection<VisitInformation> VisitInformation { get; set; } = new HashSet<VisitInformation>();
        public virtual ICollection<TemplateDataInformation> TemplateDataInformation { get; set; } = new List<TemplateDataInformation>();
        public virtual ICollection<AppointmentInformation> AppointmentInformation { get; set; } = new List<AppointmentInformation>();


    }
}
