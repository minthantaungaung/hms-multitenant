using Bim.Synapta.Ehr.Contracts.Constants.Enums;
using BIM.SynaptaEHR.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bim.Synapta.Ehr.Domain.Entities.Patients_Visit_Infos
{
    public class ContactInformation:BaseEntity
    {
        public Guid? PatientId { get; set; }
        public virtual PatientInformation? Patient { get; set; }

        [StringLength(24)]
        public string? PhoneNumber { get; set; }

        [StringLength(64)]
        public string? Email { get; set; }
        public ContactTypeEnum? Type { get; set; }

        public bool IsEmergency { get; set; }

        [StringLength(128)]
        public string? EmergencyContactName { get; set; }
    }
}
