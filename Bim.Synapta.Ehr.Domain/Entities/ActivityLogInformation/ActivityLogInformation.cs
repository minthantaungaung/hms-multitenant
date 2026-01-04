using Bim.Synapta.Ehr.Contracts.Constants.Enums;
using BIM.SynaptaEHR.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bim.Synapta.Ehr.Domain.Entities.ActivityLogInformation
{
    public class ActivityLogInformation:BaseEntity
    {
        public Guid SubjectId { get; set; }

        public VerbEnum Verb { get; set; }

        [Required]
        [MaxLength(128)]
        public string Object { get; set; }

        public Guid ObjectId { get; set; }

        public LogLevelEnum Level { get; set; }

        [Required]
        [MaxLength(1024)]
        public string Message { get; set; }

        [MaxLength(5 * 1024 * 1024)]
        public string Trace { get; set; }
    }
}
