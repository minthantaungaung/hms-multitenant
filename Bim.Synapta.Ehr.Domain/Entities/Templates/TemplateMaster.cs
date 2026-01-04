using Bim.Synapta.Ehr.Contracts.Constants.Enums;
using Bim.Synapta.Ehr.Domain.Entities.TemplateDataInformations;
using BIM.SynaptaEHR.Domain;
using System.ComponentModel.DataAnnotations;

namespace Bim.Synapta.Ehr.Domain.Entities.Templates
{
    public class TemplateMaster:BaseEntity
    {

        [MaxLength(256)]
        public string Name { get; set; }
        public string Description { get; set; }

        public TemplateTypeEnum TemplateType { get; set; }

        public ICollection<TemplateSectionMaster> TemplateSectionMasters { get; set; } = new List<TemplateSectionMaster>();
        public virtual ICollection<TemplateDataInformation> TemplateDataInformation { get; set; } = new List<TemplateDataInformation>();

    }
}
