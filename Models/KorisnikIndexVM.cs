using System;

namespace SkillSwap.Models
{
    public class KorisnikIndexVM
    {
        public Guid Id { get; set; }
        public string KorisnickoIme { get; set; } = "";
        public string Email { get; set; } = "";
        public string? Lokacija { get; set; }
        public string? PrikaznoIme { get; set; }

        public int Nudi { get; set; }                
        public int Trazi { get; set; }               
        public int SesijeMentor { get; set; }
        public int SesijePolaznik { get; set; }
        public int RecenzijeNapisane { get; set; }
        public int RecenzijePrimljene { get; set; }
    }
}
