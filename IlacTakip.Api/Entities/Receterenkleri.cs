using System;
using System.Collections.Generic;

namespace IlacTakip.Api.Entities;

public partial class Receterenkleri
{
    public int Renkid { get; set; }

    public string Renkadi { get; set; } = null!;

    public bool Otomattanverilebilir { get; set; }

    public virtual ICollection<Ilaclar> Ilaclars { get; set; } = new List<Ilaclar>();
}
