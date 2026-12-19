using System;
using System.Collections.Generic;

namespace IlacTakip.Api.Entities;

public partial class Recetekalemleri
{
    public int Recetekalemid { get; set; }

    public int Receteid { get; set; }

    public int Ilacid { get; set; }

    public string Doz { get; set; } = null!;

    public int Adet { get; set; }

    public string Siklik { get; set; } = null!;

    public virtual Ilaclar Ilac { get; set; } = null!;

    public virtual ICollection<Kullaniciilaclari> Kullaniciilaclaris { get; set; } = new List<Kullaniciilaclari>();

    public virtual Receteler Recete { get; set; } = null!;
}
