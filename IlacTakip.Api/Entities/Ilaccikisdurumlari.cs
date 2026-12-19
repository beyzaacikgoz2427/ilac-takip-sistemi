using System;
using System.Collections.Generic;

namespace IlacTakip.Api.Entities;

public partial class Ilaccikisdurumlari
{
    public int Ilaccikisdurumid { get; set; }

    public string Durumkodu { get; set; } = null!;

    public string Islemdurumadi { get; set; } = null!;

    public virtual ICollection<Ilaccikislari> Ilaccikislaris { get; set; } = new List<Ilaccikislari>();
}
