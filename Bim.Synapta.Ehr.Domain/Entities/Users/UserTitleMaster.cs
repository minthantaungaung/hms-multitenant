using Bim.Synapta.Ehr.Domain.Entities;
using BIM.SynaptaEHR.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bim.Synapta.Ehr.Domain.Entities.Users
{
    public class UserTitleMaster : BaseEntity
    {
        public Guid TitleMasterId { get; set; }
        public Guid UserMasterId { get; set; }
        public virtual UserMaster UserMaster { get; set; }
        public virtual TitleMaster TitleMaster { get; set; }
    }
}
