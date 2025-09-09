using System.ComponentModel.DataAnnotations;

namespace SkillSwap.Models
{
    public class KorisnikEditVM
    {
        [Display(Name = "Korisničko ime")]
        public string KorisnickoIme { get; set; } = string.Empty; // readonly u formi

        [Required, EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "Prikazno ime")]
        [StringLength(80)]
        public string? PrikaznoIme { get; set; }

        [Display(Name = "Lokacija")]
        [StringLength(100)]
        public string? Lokacija { get; set; }

        [Display(Name = "Biografija")]
        [StringLength(1000)]
        public string? Biografija { get; set; }
    }

    public class ChangePasswordVM
    {
        [Required, DataType(DataType.Password)]
        [Display(Name = "Trenutna lozinka")]
        public string CurrentPassword { get; set; } = string.Empty;

        [Required, DataType(DataType.Password)]
        [MinLength(6, ErrorMessage = "Lozinka mora imati barem 6 znakova.")]
        [Display(Name = "Nova lozinka")]
        public string NewPassword { get; set; } = string.Empty;

        [Required, DataType(DataType.Password)]
        [Compare(nameof(NewPassword), ErrorMessage = "Lozinke se ne podudaraju.")]
        [Display(Name = "Potvrda nove lozinke")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
