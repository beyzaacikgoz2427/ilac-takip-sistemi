using System;
using System.Collections.Generic;

namespace IlacTakip.Api.Entities;

public partial class Otomatdurumlari
{
    public int Otomatdurumid { get; set; }

    public string Otomatdurumadi { get; set; } = null!;

    public virtual ICollection<Otomatlar> Otomatlars { get; set; } = new List<Otomatlar>();
}
