using System;
using System.Collections.Generic;

namespace SkillSwap.Models;

public partial class kategorije_vjestina
{
    public int id { get; set; }

    public string naziv { get; set; } = null!;

    public virtual ICollection<vjestine> vjestines { get; set; } = new List<vjestine>();
}
