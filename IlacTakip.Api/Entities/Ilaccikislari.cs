using System;
using System.Collections.Generic;

namespace IlacTakip.Api.Entities;

public partial class Ilaccikislari
{
    public int Ilaccikisid { get; set; }

    public int Hastaid { get; set; }

    public int? Otomatid { get; set; }

    public int? Eczaneid { get; set; }

    public int? Receteid { get; set; }

    public int Ilaccikisdurumid { get; set; }

    public decimal Tutar { get; set; }

    public int Odemedurumid { get; set; }

    public DateTime Olusturulmatarihi { get; set; }

    public virtual Eczaneler? Eczane { get; set; }

    public virtual Hastalar Hasta { get; set; } = null!;

    public virtual Ilaccikisdurumlari Ilaccikisdurum { get; set; } = null!;

    public virtual ICollection<Ilaccikiskalemleri> Ilaccikiskalemleris { get; set; } = new List<Ilaccikiskalemleri>();

    public virtual Odemedurumlari Odemedurum { get; set; } = null!;

    public virtual Otomatlar? Otomat { get; set; }

    public virtual Receteler? Recete { get; set; }

    public virtual ICollection<Stokhareketleri> Stokhareketleris { get; set; } = new List<Stokhareketleri>();
}
