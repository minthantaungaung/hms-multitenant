using Bim.Synapta.Ehr.Domain.Entities.Templates;
using BIM.SynaptaEHR.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bim.Synapta.Ehr.Domain.Entities.TemplateDataInformations
{
    public class TemplateSessionInformation : BaseEntity
    {
        public Guid? TemplateMasterId { get; set; }
        public virtual TemplateMaster? TemplateMaster { get; set; }

        public string? Name { get; set; }

        public virtual ICollection<TemplateDataInformation> TemplateDataInformations { get; set; } = new HashSet<TemplateDataInformation>();
        public virtual ICollection<TemplateDataInformation> TemplateDataInformation { get; set; } = new List<TemplateDataInformation>();

    }
}
