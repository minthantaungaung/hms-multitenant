using Bim.Synapta.Ehr.Domain.Entities;
using Bim.Synapta.Ehr.Domain.Entities.OrgEntities;
using Bim.Synapta.Ehr.Domain.Entities.Patients_Visit_Infos;
using BIM.SynaptaEHR.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bim.Synapta.Ehr.Domain.Entities.ClinicalNotesInformation
{
    public class AttachmentDataInformation : BaseEntity
    {
        public Guid VisitInformationId { get; set; }
        public virtual VisitInformation VisitInformation { get; set; }
        public virtual ICollection<FileInformation> Files { get; set; } = new List<FileInformation>();
        public Guid StatusMasterId { get; set; }
        public virtual StatusMaster StatusMaster { get; set; }
        public Guid DepartmentId { get; set; }
        public virtual DepartmentMaster DepartmentMaster { get; set; }

        [MaxLength(1024)]
        public string Description { get; set; }
    }
}
