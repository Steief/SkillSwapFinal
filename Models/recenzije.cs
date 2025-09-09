using System;
using System.Collections.Generic;

namespace SkillSwap.Models;

public partial class recenzije
{
    public int id { get; set; }

    public int sesija_id { get; set; }

    public Guid ocjenjivac_id { get; set; }

    public Guid ocijenjeni_id { get; set; }

    public int ocjena { get; set; }

    public string? komentar { get; set; }

    public DateTime? datum { get; set; }

    public virtual korisnici ocijenjeni { get; set; } = null!;

    public virtual korisnici ocjenjivac { get; set; } = null!;

    public virtual sesije sesija { get; set; } = null!;
}
