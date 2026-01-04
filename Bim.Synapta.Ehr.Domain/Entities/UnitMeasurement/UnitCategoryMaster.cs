using Bim.Synapta.Ehr.Domain.Entities;
using BIM.SynaptaEHR.Domain;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bim.Synapta.Ehr.Domain.Entities.UnitMeasurement
{
    public class UnitCategoryMaster : BaseEntity
    {
        public Guid UnitMasterId { get; set; }
        public Guid CategoryMasterId { get; set; }

        public CategoryMaster CategoryMaster { get; set; }

        public UnitMaster UnitMaster { get; set; }
    }
}
