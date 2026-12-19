using System;
using System.Collections.Generic;

namespace IlacTakip.Api.Entities;

public partial class Alerjenler
{
    public int Alerjenid { get; set; }

    public string Alerjenadi { get; set; } = null!;

    public virtual ICollection<Etkenmaddeler> Etkenmaddes { get; set; } = new List<Etkenmaddeler>();

    public virtual ICollection<Hastalar> Hasta { get; set; } = new List<Hastalar>();
}
