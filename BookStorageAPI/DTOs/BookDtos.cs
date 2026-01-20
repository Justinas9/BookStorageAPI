using System.ComponentModel.DataAnnotations;

namespace BookStorageAPI.DTOs
{
    public class BookDto
    {
        public int Id { get; set; }
        public string ISBN { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public int Pages { get; set; }
        public string? Description { get; set; }
        public List<AuthorDto> Authors { get; set; } = new();
    }

    public class CreateBookDto
    {
        [Required(ErrorMessage = "ISBN yra privalomas")]
        [StringLength(20, ErrorMessage = "ISBN negali būti ilgesnis nei 20 simbolių")]
        public string ISBN { get; set; } = string.Empty;

        [Required(ErrorMessage = "Pavadinimas yra privalomas")]
        [StringLength(200, ErrorMessage = "Pavadinimas negali būti ilgesnis nei 200 simbolių")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Puslapių skaičius yra privalomas")]
        [Range(1, 10000, ErrorMessage = "Puslapių skaičius turi būti nuo 1 iki 10000")]
        public int Pages { get; set; }

        [StringLength(5000, ErrorMessage = "Aprašymas negali būti ilgesnis nei 5000 simbolių")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Knyga turi turėti bent vieną autorių")]
        [MinLength(1, ErrorMessage = "Knyga turi turėti bent vieną autorių")]
        public List<CreateAuthorDto> Authors { get; set; } = new();
    }

    public class UpdateBookDto
    {
        [Required(ErrorMessage = "ISBN yra privalomas")]
        [StringLength(20, ErrorMessage = "ISBN negali būti ilgesnis nei 20 simbolių")]
        public string ISBN { get; set; } = string.Empty;

        [Required(ErrorMessage = "Pavadinimas yra privalomas")]
        [StringLength(200, ErrorMessage = "Pavadinimas negali būti ilgesnis nei 200 simbolių")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Puslapių skaičius yra privalomas")]
        [Range(1, 10000, ErrorMessage = "Puslapių skaičius turi būti nuo 1 iki 10000")]
        public int Pages { get; set; }

        [StringLength(5000, ErrorMessage = "Aprašymas negali būti ilgesnis nei 5000 simbolių")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Knyga turi turėti bent vieną autorių")]
        [MinLength(1, ErrorMessage = "Knyga turi turėti bent vieną autorių")]
        public List<CreateAuthorDto> Authors { get; set; } = new();
    }

    public class AuthorDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Surname { get; set; } = string.Empty;
        public string FullName => $"{Name} {Surname}";
    }

    public class CreateAuthorDto
    {
        [Required(ErrorMessage = "Vardas yra privalomas")]
        [StringLength(100, ErrorMessage = "Vardas negali būti ilgesnis nei 100 simbolių")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Pavardė yra privaloma")]
        [StringLength(100, ErrorMessage = "Pavardė negali būti ilgesnė nei 100 simbolių")]
        public string Surname { get; set; } = string.Empty;
    }
}