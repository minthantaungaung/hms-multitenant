using System.ComponentModel.DataAnnotations;

namespace Bim.Synapta.Ehr.Contracts.DTOs.UserMaster
{
    public class CreateUserMasterDTO
    {
        [Required]
        [MaxLength(48)]
        public string FirstName { get; set; }

        [MaxLength(48)]
        public string LastName { get; set; }

        [MaxLength(48)]
        public string MiddleName { get; set; }

        [Required]
        [MaxLength(64)]
        public string UserName { get; set; }

        [Required]
        [MaxLength(128)]
        public string Email { get; set; }

        public string PhotoUrl { get; set; }

        public byte[]? PasswordHash { get; set; }

        public byte[]? PasswordSalt { get; set; }

        public string WSO2UserId { get; set; }
    }
}

