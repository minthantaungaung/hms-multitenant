using Bim.Synapta.Ehr.Contracts.Constants.Enums;
using Bim.Synapta.Ehr.Domain.Entities.TemplateDataInformations;
using BIM.SynaptaEHR.Domain;
using System.ComponentModel.DataAnnotations;

namespace Bim.Synapta.Ehr.Domain.Entities.Templates
{
    public class TemplateFieldMaster:BaseEntity
    {
        [MaxLength(256)]
        public string Name { get; set; }

        public TemplateFieldTypeEnum TemplateFieldType { get; set; }

        public Guid TemplateSectionMasterId { get; set; }
        public TemplateSectionMaster TemplateSectionMaster { get; set; }
        public int ColumnCount { get; set; }
        public int SequenceNo { get; set; }
        public ICollection<TemplateValueMaster> TemplateValueMasters {  get; set; }=new List<TemplateValueMaster>();
        public virtual ICollection<TemplateDataInformation> TemplateDataInformation { get; set; } = new List<TemplateDataInformation>();


    }
}
