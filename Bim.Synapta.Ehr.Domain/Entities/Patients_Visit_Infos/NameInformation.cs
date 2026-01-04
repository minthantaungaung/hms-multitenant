using BIM.SynaptaEHR.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bim.Synapta.Ehr.Domain.Entities.Patients_Visit_Infos
{
    public class NameInformation : BaseEntity
    {
        [StringLength(48)]
        public string FirstName { get; set; }
        [StringLength(48)]
        public string MiddleName { get; set; }
        [StringLength(128)]
        public string MyanName { get; set; }
        [StringLength(48)]
        public string LastName { get; set; }
        public Guid? PatientId { get; set; }
        public virtual PatientInformation? Patient { get; set; }
    }
}
