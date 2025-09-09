using System.ComponentModel.DataAnnotations;

namespace SkillSwap.Models
{
    public class LoginVM
    {
        [Required(ErrorMessage = "Korisničko ime ili email je obavezan.")]
        [Display(Name = "Korisničko ime ili email")]
        public string KorisnickoImeIliEmail { get; set; } = string.Empty;

        [Required(ErrorMessage = "Lozinka je obavezna.")]
        [DataType(DataType.Password)]
        [Display(Name = "Lozinka")]
        public string Lozinka { get; set; } = string.Empty;

        [Display(Name = "Zapamti me")]
        public bool ZapamtiMe { get; set; }
    }

    public class RegisterVM
    {
        [Required(ErrorMessage = "Korisničko ime je obavezno.")]
        [StringLength(50)]
        [Display(Name = "Korisničko ime")]
        public string KorisnickoIme { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email je obavezan.")]
        [EmailAddress(ErrorMessage = "Neispravan email format.")]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Lozinka je obavezna.")]
        [DataType(DataType.Password)]
        [MinLength(6, ErrorMessage = "Lozinka mora imati najmanje 6 znakova.")]
        [Display(Name = "Lozinka")]
        public string Lozinka { get; set; } = string.Empty;

        [Required(ErrorMessage = "Potvrda lozinke je obavezna.")]
        [DataType(DataType.Password)]
        [Compare("Lozinka", ErrorMessage = "Lozinke se ne podudaraju.")]
        [Display(Name = "Potvrdi lozinku")]
        public string PotvrdaLozinke { get; set; } = string.Empty;

        [Display(Name = "Prikazno ime (opcionalno)")]
        public string? PrikaznoIme { get; set; }

        [Display(Name = "Lokacija (opcionalno)")]
        public string? Lokacija { get; set; }

        [Display(Name = "Biografija (opcionalno)")]
        public string? Biografija { get; set; }
    }
}
