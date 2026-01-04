using Bim.Synapta.Ehr.Domain.Entities;
using BIM.SynaptaEHR.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bim.Synapta.Ehr.Contracts.Constants.Enums;

namespace Bim.Synapta.Ehr.Domain.Entities.Patients_Visit_Infos
{
    public class AddressInformation : BaseEntity
    {
        public AddressTypeEnum Type { get; set; }
        public AddressUseEnum Use { get; set; }
        [MaxLength(256)]
        public string Address { get; set; }
        [MaxLength(256)]
        public string Address2 { get; set; }
        public int PostalCode { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }

        public Guid? PatientId { get; set; }
        public virtual PatientInformation? Patient { get; set; }
        public Guid? CountryMasterId { get; set; }
        public virtual CountryMaster? Country { get; set; }
        public Guid? StateMasterId { get; set; }
        public virtual StateMaster? State { get; set; }
        public Guid? TownshipMasterId { get; set; }
        public virtual TownshipMaster? Township { get; set; }
        public Guid? CityMasterId { get; set; }
        public virtual CityMaster? City { get; set; }

    }
}
