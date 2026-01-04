using Bim.Synapta.Ehr.Domain.Entities.ClinicalNotesInformation;
using BIM.SynaptaEHR.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bim.Synapta.Ehr.Domain.Entities
{
    public class FileInformation:BaseEntity
    {
        [MaxLength(265)]
        public string Name { get; set; }
        [MaxLength(64)]
        public string Category { get; set; }
        public int Size { get; set; }
        [MaxLength(256)]
        public string UUIDName { get; set; }
        [MaxLength(256)]
        public string CheckSum { get; set; }
        [MaxLength(5 * 1024 * 1024)]
        public string Description { get; set; }

        public Guid AttachmentDataInformationId { get; set; }
        public virtual AttachmentDataInformation AttachmentDataInformation { get; set; }
    }
}
