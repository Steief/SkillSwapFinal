namespace SkillSwap.Models
{
    public partial class bedzevi
    {
        public int id { get; set; }
        public string kod { get; set; } = null!;
        public string naziv { get; set; } = null!;
        public string? opis { get; set; }

        public ICollection<korisnicki_bedzevi> korisnicki_bedzevis { get; set; } = new List<korisnicki_bedzevi>();
    }
}
