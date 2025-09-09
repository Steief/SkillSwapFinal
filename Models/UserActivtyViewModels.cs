// Models/UserActivityViewModels.cs
using System;
using System.Collections.Generic;
using System.Linq;

namespace SkillSwap.Models
{
    public class UserListItemVM
    {
        public Guid Id { get; set; }              // <-- Guid!
        public string PrikaznoIme { get; set; } = null!;
        public string KorisnickoIme { get; set; } = null!;
        public string? Lokacija { get; set; }
        public int NudiVjestine { get; set; }
        public int TraziVjestine { get; set; }
        public int SesijeMentor { get; set; }
        public int SesijePolaznik { get; set; }
        public int RecenzijeNapisane { get; set; }
        public int RecenzijePrimljene { get; set; }
    }

    public class UserDetailsVM
    {
        public korisnici Korisnik { get; set; } = null!;
        public IEnumerable<korisnicke_vjestine> VjestineNudi { get; set; } = Enumerable.Empty<korisnicke_vjestine>();
        public IEnumerable<korisnicke_vjestine> VjestineTrazi { get; set; } = Enumerable.Empty<korisnicke_vjestine>();
        public IEnumerable<sesije> SesijeKaoMentor { get; set; } = Enumerable.Empty<sesije>();
        public IEnumerable<sesije> SesijeKaoPolaznik { get; set; } = Enumerable.Empty<sesije>();
        public IEnumerable<recenzije> RecenzijeNapisane { get; set; } = Enumerable.Empty<recenzije>();
        public IEnumerable<recenzije> RecenzijePrimljene { get; set; } = Enumerable.Empty<recenzije>();
    }
}
