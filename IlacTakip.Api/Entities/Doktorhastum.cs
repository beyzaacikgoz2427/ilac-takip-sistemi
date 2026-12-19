using System;
using System.Collections.Generic;

namespace IlacTakip.Api.Entities;

public partial class Doktorhastum
{
    public int Doktorid { get; set; }

    public int Hastaid { get; set; }

    public DateOnly Baslangictarihi { get; set; }

    public bool Aktifmi { get; set; }

    public bool Erisimonayi { get; set; }

    public virtual Doktorlar Doktor { get; set; } = null!;

    public virtual Hastalar Hasta { get; set; } = null!;

    public virtual ICollection<Receteler> Recetelers { get; set; } = new List<Receteler>();
}
