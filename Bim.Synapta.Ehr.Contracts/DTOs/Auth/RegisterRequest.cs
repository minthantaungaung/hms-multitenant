namespace Bim.Synapta.Ehr.Contracts.DTOs.AuthDTOs
{
    public class RegisterRequest
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        // Business fields (for your local DB)
        //public string JobTitle { get; set; } = string.Empty;
        //public string Race { get; set; } = string.Empty;
        //public string Nationality { get; set; } = string.Empty;
        //public string Currency { get; set; } = string.Empty;
    }
}
