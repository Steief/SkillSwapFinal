using System;
using System.Collections.Generic;

namespace SkillSwap.Models;

public partial class korisnicke_vjestine
{
    public int id { get; set; }

    public Guid korisnik_id { get; set; }

    public int vjestina_id { get; set; }

    public int razina { get; set; }

    public int strana { get; set; }

    public virtual korisnici korisnik { get; set; } = null!;

    public virtual vjestine vjestina { get; set; } = null!;
}
