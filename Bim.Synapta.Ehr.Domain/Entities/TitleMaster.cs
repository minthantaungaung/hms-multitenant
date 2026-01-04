using Bim.Synapta.Ehr.Domain.Entities.AppointmentInformations;
using Bim.Synapta.Ehr.Domain.Entities.Users;
using BIM.SynaptaEHR.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bim.Synapta.Ehr.Domain.Entities
{
    public class TitleMaster : BaseEntity
    {
        [MaxLength(12)]
        [Required]
        public string Name { get; set; }
        [MaxLength(256)]
        public string Description { get; set; }

        public virtual ICollection<UserTitleMaster> UserTitleMasters { get; set; } = new HashSet<UserTitleMaster>();
        public virtual ICollection<AppointmentInformation> AppointmentInformation { get; set; } = new List<AppointmentInformation>();
    }
}
