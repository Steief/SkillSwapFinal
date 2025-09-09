using System;
using System.Collections.Generic;

namespace SkillSwap.Models;

public partial class korisnicki_bedzevi
{
    public int id { get; set; }

    public Guid korisnik_id { get; set; }

    public int bedz_id { get; set; }

    public DateTime? dodijeljen { get; set; }

    public virtual bedzevi bedz { get; set; } = null!;

    public virtual korisnici korisnik { get; set; } = null!;
}
