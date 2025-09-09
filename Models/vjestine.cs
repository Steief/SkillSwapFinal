using System;
using System.Collections.Generic;

namespace SkillSwap.Models;

public partial class vjestine
{
    public int id { get; set; }

    public string naziv { get; set; } = null!;

    public int kategorija_id { get; set; }

    public virtual kategorije_vjestina kategorija { get; set; } = null!;

    public virtual ICollection<korisnicke_vjestine> korisnicke_vjestines { get; set; } = new List<korisnicke_vjestine>();

    public virtual ICollection<sesije> sesijes { get; set; } = new List<sesije>();
}
