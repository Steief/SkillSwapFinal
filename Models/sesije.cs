using System;
using System.Collections.Generic;

namespace SkillSwap.Models
{
    public partial class sesije
    {
        public int id { get; set; }

        
        public Guid mentor_id { get; set; }
        public Guid polaznik_id { get; set; }
        public int vjestina_id { get; set; }

        
        public DateTime? pocetak { get; set; }
        public DateTime? kraj { get; set; }

        public string? status { get; set; }
        public string? biljeske { get; set; }

        
        public virtual korisnici mentor { get; set; } = null!;
        public virtual korisnici polaznik { get; set; } = null!;
        public virtual vjestine vjestina { get; set; } = null!;

        
        public virtual ICollection<recenzije> recenzijes { get; set; } = new List<recenzije>();
    }
}
