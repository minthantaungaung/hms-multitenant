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
    public class RelationshipInformation : BaseEntity
    {
        public Guid? PatientId { get; set; }
        public virtual PatientInformation? Patient { get; set; }
        public Guid? TitleMasterId { get; set; }
        public virtual TitleMaster? Title { get; set; }

        [Required]
        [StringLength(48)]
        public string FirstName { get; set; } = string.Empty;

        [StringLength(48)]
        public string? MiddleName { get; set; }

        [StringLength(48)]
        public string? LastName { get; set; }
        public Guid? RelationshipMasterId { get; set; }
        public virtual RelationMaster? Relationship { get; set; }
        public Guid? PersonAId { get; set; }
        public virtual PatientInformation? PersonA { get; set; }
        public Guid? PersonBId { get; set; }
        public virtual PatientInformation? PersonB { get; set; }
        public Guid? RelationA2BId { get; set; }
        public virtual RelationMaster? RelationA2B { get; set; }
        public Guid? RelationB2AId { get; set; }
        public virtual RelationMaster? RelationB2A { get; set; }
    }
}
