using Bim.Synapta.Ehr.Domain.Entities;
using BIM.SynaptaEHR.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bim.Synapta.Ehr.Domain.Entities.AppointmentInformations
{
    public class AppointmentStatusInformation : BaseEntity
    {
        public Guid? AppointmentInformationId { get; set; }
        public virtual AppointmentInformation? AppointmentInformation { get; set; }

        public Guid? StatusMasterId { get; set; }
        public virtual StatusMaster? Status { get; set; }

        public DateTimeOffset? StatusDate { get; set; }

        [StringLength(256)]
        public string? Remark { get; set; }
    }
}
