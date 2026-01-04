using BIM.SynaptaEHR.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bim.Synapta.Ehr.Domain.Entities
{
    public class CurrencyMaster:BaseEntity
    {
        [MaxLength(48)]
        [Required]
        public string Name { get; set; }
        [MaxLength(8)]
        [Required]
        public string Symbol { get; set; }
        public int Conversion { get; set; } = 1;
        [MaxLength(256)]
        public string Description { get; set; }
    }
}
