using System;
using System.Collections.Generic;

namespace IlacTakip.Api.Entities;

public partial class Odemedurumlari
{
    public int Odemedurumid { get; set; }

    public string Durumadi { get; set; } = null!;

    public virtual ICollection<Ilaccikislari> Ilaccikislaris { get; set; } = new List<Ilaccikislari>();
}
