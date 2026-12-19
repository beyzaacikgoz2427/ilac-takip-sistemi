using System;
using System.Collections.Generic;

namespace IlacTakip.Api.Entities;

public partial class Dozdurumlari
{
    public int Dozdurumid { get; set; }

    public string Dozdurumadi { get; set; } = null!;

    public virtual ICollection<Dozkayitlari> Dozkayitlaris { get; set; } = new List<Dozkayitlari>();
}
