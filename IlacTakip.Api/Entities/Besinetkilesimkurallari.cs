using System;
using System.Collections.Generic;

namespace IlacTakip.Api.Entities;

public partial class Besinetkilesimkurallari
{
    public int Besinkuralid { get; set; }

    public int Etkenmaddeid { get; set; }

    public string Besinadi { get; set; } = null!;

    public string? Aciklama { get; set; }

    public virtual Etkenmaddeler Etkenmadde { get; set; } = null!;

    public virtual ICollection<Etkilesimuyarilari> Etkilesimuyarilaris { get; set; } = new List<Etkilesimuyarilari>();
}
