using System.ComponentModel.DataAnnotations;

namespace BookStorageAPI.DTOs
{
    public class LoginDto
    {
        [Required(ErrorMessage = "El. paštas yra privalomas")]
        [EmailAddress(ErrorMessage = "Neteisingas el. pašto formatas")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Slaptažodis yra privalomas")]
        public string Password { get; set; } = string.Empty;
    }

    public class RegisterDto
    {
        [Required(ErrorMessage = "El. paštas yra privalomas")]
        [EmailAddress(ErrorMessage = "Neteisingas el. pašto formatas")]
        [StringLength(100, ErrorMessage = "El. paštas negali būti ilgesnis nei 100 simbolių")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Slaptažodis yra privalomas")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Slaptažodis turi būti nuo 6 iki 100 simbolių")]
        public string Password { get; set; } = string.Empty;

        [StringLength(100, ErrorMessage = "Vardas negali būti ilgesnis nei 100 simbolių")]
        public string? FirstName { get; set; }

        [StringLength(100, ErrorMessage = "Pavardė negali būti ilgesnė nei 100 simbolių")]
        public string? LastName { get; set; }
    }

    public class AuthResponseDto
    {
        public string Token { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
    }
}