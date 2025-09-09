using System;
using System.Collections.Generic;

namespace SkillSwap.Models;

public partial class korisnici
{
    public Guid id { get; set; }

    public string korisnicko_ime { get; set; } = null!;

    public string email { get; set; } = null!;

    public string lozinka { get; set; } = null!;

    public string? prikazno_ime { get; set; }

    public string? biografija { get; set; }

    public string? lokacija { get; set; }

    public DateTime? datum_kreiranja { get; set; }

    public virtual ICollection<korisnicke_vjestine> korisnicke_vjestines { get; set; } = new List<korisnicke_vjestine>();

    public virtual ICollection<korisnicki_bedzevi> korisnicki_bedzevis { get; set; } = new List<korisnicki_bedzevi>();

    public virtual ICollection<recenzije> recenzijeocijenjenis { get; set; } = new List<recenzije>();

    public virtual ICollection<recenzije> recenzijeocjenjivacs { get; set; } = new List<recenzije>();

    public virtual ICollection<sesije> sesijementors { get; set; } = new List<sesije>();

    public virtual ICollection<sesije> sesijepolazniks { get; set; } = new List<sesije>();
}
