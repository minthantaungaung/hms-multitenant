using System;
using System.ComponentModel.DataAnnotations;

namespace Bim.Synapta.Ehr.Contracts.DTOs.UserMaster
{
    public class UpdateUserMasterDTO
    {
        [Required]
        public Guid Id { get; set; }

        [MaxLength(48)]
        public string FirstName { get; set; }

        [MaxLength(48)]
        public string LastName { get; set; }

        [MaxLength(48)]
        public string MiddleName { get; set; }

        [MaxLength(64)]
        public string UserName { get; set; }

        [MaxLength(128)]
        public string Email { get; set; }

        public string PhotoUrl { get; set; }

        public string UpdatedBy { get; set; }
    }
}

