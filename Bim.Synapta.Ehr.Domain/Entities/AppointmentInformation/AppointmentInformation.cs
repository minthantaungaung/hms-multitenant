using Bim.Synapta.Ehr.Domain.Entities;
using Bim.Synapta.Ehr.Domain.Entities.Patients_Visit_Infos;
using Bim.Synapta.Ehr.Domain.Entities.Users;
using BIM.SynaptaEHR.Domain;
using System.ComponentModel.DataAnnotations;
using Bim.Synapta.Ehr.Contracts.Constants.Enums;

namespace Bim.Synapta.Ehr.Domain.Entities.AppointmentInformations
{
    public class AppointmentInformation:BaseEntity
    {
        public Guid? PatientInformationId { get; set; }
        public virtual PatientInformation? PatientInformation { get; set; }

        public Guid? TitleMasterId { get; set; }
        public virtual TitleMaster? TitleMaster { get; set; }

        [StringLength(64)]
        public string? MyanmarName { get; set; }

        [StringLength(64)]
        public string? FirstName { get; set; }

        [StringLength(64)]
        public string? MiddleName { get; set; }

        [StringLength(64)]
        public string? LastName { get; set; }

        public DateTime? DateOfBirth { get; set; }

        public int? AgeYear { get; set; }

        public int? AgeMonth { get; set; }

        public int? AgeDay { get; set; }

        public int? AgeHour { get; set; }

        public GenderEnum? Gender { get; set; }

        [StringLength(256)]
        public string? Address { get; set; }

        [StringLength(256)]
        public string? Address2 { get; set; }

        [StringLength(256)]
        public string? Phone { get; set; }

        [StringLength(256)]
        public string? Email { get; set; }

        public virtual ICollection<AppointmentStatusInformation> AppointmentStatusInformation { get; set; } = new HashSet<AppointmentStatusInformation>();

        public DateTimeOffset? FromDate { get; set; }

        public DateTimeOffset? ToDate { get; set; }

        public string? AppointmentNo { get; set; }

        public Guid? ProviderId { get; set; }
        public virtual UserMaster? Provider { get; set; }

        //public Guid? OpdRoomMasterId { get; set; }
        //public virtual OpdRoomMaster? OpdRoom { get; set; }

        public Guid? ReferFromId { get; set; }
        public virtual UserMaster? ReferFrom { get; set; }

        public string? ReferFromName { get; set; }

        public bool IsTeleConsultation { get; set; } = false;

        [StringLength(1048576)]
        public string? AppointmentNote { get; set; }

        //public virtual ICollection<McuPackage> Packages { get; set; } = new HashSet<McuPackage>();
    }
}
