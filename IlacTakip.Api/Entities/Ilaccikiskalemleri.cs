using System;
using System.Collections.Generic;

namespace IlacTakip.Api.Entities;

public partial class Ilaccikiskalemleri
{
    public int Ilaccikiskalemid { get; set; }

    public int Ilaccikisid { get; set; }

    public int Partiid { get; set; }

    public int Adet { get; set; }

    public decimal Birimfiyat { get; set; }

    public virtual Ilaccikislari Ilaccikis { get; set; } = null!;

    public virtual Partiler Parti { get; set; } = null!;
}
