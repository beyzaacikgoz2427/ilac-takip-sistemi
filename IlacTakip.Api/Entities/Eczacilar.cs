using System;
using System.Collections.Generic;

namespace IlacTakip.Api.Entities;

public partial class Eczacilar
{
    public int Kullaniciid { get; set; }

    public string Eczaneodasicilno { get; set; } = null!;

    public virtual ICollection<Eczaneler> Eczanelers { get; set; } = new List<Eczaneler>();

    public virtual Kullanicilar Kullanici { get; set; } = null!;
}
