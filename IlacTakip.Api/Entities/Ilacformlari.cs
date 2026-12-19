using System;
using System.Collections.Generic;

namespace IlacTakip.Api.Entities;

public partial class Ilacformlari
{
    public int Formid { get; set; }

    public string Formadi { get; set; } = null!;

    public virtual ICollection<Ilaclar> Ilaclars { get; set; } = new List<Ilaclar>();
}
