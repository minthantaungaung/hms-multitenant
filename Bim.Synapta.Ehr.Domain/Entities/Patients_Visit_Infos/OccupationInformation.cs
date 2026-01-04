using Bim.Synapta.Ehr.Domain.Entities;
using BIM.SynaptaEHR.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bim.Synapta.Ehr.Domain.Entities.Patients_Visit_Infos
{
    public class OccupationInformation : BaseEntity
    {
        public Guid? PatientId { get; set; }
        public virtual PatientInformation? Patient { get; set; }

        [StringLength(256)]
        public string? Occupation { get; set; }
        public Guid? OccupationMasterId { get; set; }
        public virtual OccupationMaster? Occupations { get; set; }
        public DateTimeOffset? FromDate { get; set; }
        public DateTimeOffset? ToDate { get; set; }
        public bool IsCurrent { get; set; }
    }
}
