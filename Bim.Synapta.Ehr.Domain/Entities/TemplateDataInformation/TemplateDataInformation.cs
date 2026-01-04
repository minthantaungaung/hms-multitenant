using Bim.Synapta.Ehr.Domain.Entities.Patients_Visit_Infos;
using Bim.Synapta.Ehr.Domain.Entities.Templates;
using BIM.SynaptaEHR.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bim.Synapta.Ehr.Domain.Entities.TemplateDataInformations
{
    public class TemplateDataInformation : BaseEntity
    {
        public Guid? PatientInformationId { get; set; }
        public virtual PatientInformation? PatientInformation { get; set; }

        public Guid? VisitInformationId { get; set; }
        public virtual VisitInformation? VisitInformation { get; set; }

        public Guid? TemplateMasterId { get; set; }
        public virtual TemplateMaster? TemplateMaster { get; set; }

        public Guid? TemplateSessionInformationId { get; set; }
        public virtual TemplateSessionInformation? TemplateSessionInformation { get; set; }

        public Guid? TemplateSectionMasterId { get; set; }
        public virtual TemplateSectionMaster? TemplateSectionMaster { get; set; }

        public Guid? TemplateFieldMasterId { get; set; }
        public virtual TemplateFieldMaster? TemplateFieldMaster { get; set; }

        public Guid? TemplateValueMasterId { get; set; }
        public virtual TemplateValueMaster? TemplateValueMaster { get; set; }

        [MaxLength]
        public string? ValueText { get; set; }

        [Column(TypeName = "decimal(18, 2)")]
        public decimal? ValueNumber { get; set; }

        [MaxLength]
        public string? ValueHtml { get; set; }

        public bool? ValueBoolean { get; set; }

        public DateTimeOffset? ValueDate { get; set; }
    }
}
