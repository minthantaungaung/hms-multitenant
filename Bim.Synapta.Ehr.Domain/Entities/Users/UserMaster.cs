using Bim.Synapta.Ehr.Domain.Entities.AppointmentInformations;
using Bim.Synapta.Ehr.Domain.Entities.ClinicalNotesInformation;
using BIM.SynaptaEHR.Domain;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bim.Synapta.Ehr.Domain.Entities.Users
{
    [Table("Users")]
    public class UserMaster : BaseEntity
    {

        [MaxLength(48)]
        [Required]
        public string FirstName { get; set; }
        [MaxLength(48)]
        public string LastName { get; set; }
        [MaxLength(48)]
        public string MiddleName { get; set; }
        [MaxLength(64)]
        [Required]
        public string UserName { get; set; }
        [MaxLength(128)]
        [Required]
        public string Email { get; set; }
        public bool? IsEmailVerified { get; set; } = false;
        [Required]
        public byte[]? PasswordHash { get; set; }
        public byte[]? PasswordSalt { get; set; }
        public string PhotoUrl { get; set; }

        public string WSO2UserId { get; set; }
        public virtual ICollection<UserTitleMaster> UserTitleMasters { get; set; } = new List<UserTitleMaster>();
        //public virtual ICollection<UserRoleMaster> UserRoleMasters { get; set; }= new HashSet<UserRoleMaster>();
        
        public virtual ICollection<DischargeSummaryInformation> SignatoryDoctorDischargeSummaryInformations { get; set; } = new List<DischargeSummaryInformation>();
        public virtual ICollection<DischargeSummaryInformation> JuniorDoctorDischargeSummaryInformations { get; set; } = new List<DischargeSummaryInformation>();
        
        public virtual ICollection<HandOverInformation> GivenByHandOverInformation { get; set; } = new List<HandOverInformation>();
        public virtual ICollection<HandOverInformation> ReceivedByHandOverInformation { get; set; } = new List<HandOverInformation>();
        
        public virtual ICollection<NonDrugOrderInformation> RespondedByNonDrugOrderInformation { get; set; } = new List<NonDrugOrderInformation>();
        public virtual ICollection<NonDrugOrderInformation> OrderedByByNonDrugOrderInformation { get; set; } = new List<NonDrugOrderInformation>();
        
        public virtual ICollection<ReferralHistoryInformation> ReferToHistoryInformation { get; set; } = new List<ReferralHistoryInformation>();
        public virtual ICollection<ReferralHistoryInformation> ReferFromHistoryInformation { get; set; } = new List<ReferralHistoryInformation>();
        
        public virtual ICollection<AppointmentInformation> ProviderAppointmentInformation { get; set; } = new List<AppointmentInformation>();
        public virtual ICollection<AppointmentInformation> ReferFromAppointmentInformation { get; set; } = new List<AppointmentInformation>();
    }
}
