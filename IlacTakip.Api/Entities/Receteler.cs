using System;
using System.Collections.Generic;

namespace IlacTakip.Api.Entities;

public partial class Receteler
{
    public int Receteid { get; set; }

    public string Ereceteno { get; set; } = null!;

    public int Doktorid { get; set; }

    public int Hastaid { get; set; }

    public DateOnly Gecerliliktarihi { get; set; }

    public DateTime Olusturmatarihi { get; set; }

    public virtual Doktorhastum Doktorhastum { get; set; } = null!;

    public virtual ICollection<Ilaccikislari> Ilaccikislaris { get; set; } = new List<Ilaccikislari>();

    public virtual ICollection<Recetekalemleri> Recetekalemleris { get; set; } = new List<Recetekalemleri>();
}
