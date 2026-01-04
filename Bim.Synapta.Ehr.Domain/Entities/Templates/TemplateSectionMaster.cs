using Bim.Synapta.Ehr.Domain.Entities.TemplateDataInformations;
using BIM.SynaptaEHR.Domain;
using System.ComponentModel.DataAnnotations;

namespace Bim.Synapta.Ehr.Domain.Entities.Templates
{
    public class TemplateSectionMaster:BaseEntity
    {
        [MaxLength(256)]
        public string Name { get; set; }
        public string Description { get; set; }
        public int SequenceNo { get; set; }
        public Guid TemplateMasterId { get; set; }
        public TemplateMaster TemplateMaster { get; set; }
        public Guid ParentId { get; set; }
        public TemplateSectionMaster Parent {  get; set; }
        public ICollection<TemplateSectionMaster> Childerens { get; set; }=new List<TemplateSectionMaster>();

        public ICollection<TemplateSectionMaster> TemplateSectionMasters { get; set; } =new List<TemplateSectionMaster>();
        public ICollection<TemplateFieldMaster> TemplateFieldMasters { get; set; } = new List<TemplateFieldMaster>();
        public virtual ICollection<TemplateDataInformation> TemplateDataInformation { get; set; } = new List<TemplateDataInformation>();

    }
}
