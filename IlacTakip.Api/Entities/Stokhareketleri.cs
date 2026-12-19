using System;
using System.Collections.Generic;

namespace IlacTakip.Api.Entities;

public partial class Stokhareketleri
{
    public long Stokhareketleriid { get; set; }

    public int? Ilaccikisid { get; set; }

    public int? Otomatid { get; set; }

    public int? Eczaneid { get; set; }

    public int Partiid { get; set; }

    public string Hareketturu { get; set; } = null!;

    public int Miktar { get; set; }

    public DateTime Tarih { get; set; }

    public virtual Eczaneler? Eczane { get; set; }

    public virtual Ilaccikislari? Ilaccikis { get; set; }

    public virtual Otomatlar? Otomat { get; set; }

    public virtual Partiler Parti { get; set; } = null!;
}
