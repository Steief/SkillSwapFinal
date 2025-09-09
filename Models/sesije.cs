using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SkillSwap.Models
{
    public class sesije
    {
        [Key]
        public int id { get; set; }

        // FK → korisnici (mentor)
        [Required]
        public Guid mentor_id { get; set; }
        public korisnici? mentor { get; set; }

        // FK → korisnici (polaznik)
        [Required]
        public Guid polaznik_id { get; set; }
        public korisnici? polaznik { get; set; }

        // FK → vještina
        [Required]
        public int vjestina_id { get; set; }
        public vjestine? vjestina { get; set; }

        [Required(ErrorMessage = "Početak je obavezan.")]
        [Display(Name = "Početak sesije")]
        public DateTime pocetak { get; set; }

        [Display(Name = "Kraj sesije")]
        public DateTime? kraj { get; set; }

        [Required]
        [Display(Name = "Status")]
        [Range(1, 4, ErrorMessage = "Status mora biti između 1 i 4.")]
        public int status { get; set; } // 1=Predloženo, 2=Potvrđeno, 3=Završeno, 4=Otkazano

        [Display(Name = "Bilješke")]
        [StringLength(500)]
        public string? biljeske { get; set; }

        // Navigacija – recenzije povezane sa sesijom
        public ICollection<recenzije>? recenzijes { get; set; }
    }
}
