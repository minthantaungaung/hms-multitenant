using Bim.Synapta.Ehr.Domain.Entities.TemplateDataInformations;
using BIM.SynaptaEHR.Domain;
using System.ComponentModel.DataAnnotations;

namespace Bim.Synapta.Ehr.Domain.Entities.Templates
{
    public class TemplateValueMaster:BaseEntity
    {
        [MaxLength(256)]
        public string Name { get; set; }

        public Guid TemplateFieldMasterId { get; set; }
        public TemplateFieldMaster TemplateFieldMaster { get; set; }
        public int Score { get; set; }
        public int SequenceNo { get; set; }
        public virtual ICollection<TemplateDataInformation> TemplateDataInformation { get; set; } = new List<TemplateDataInformation>();

    }
}
