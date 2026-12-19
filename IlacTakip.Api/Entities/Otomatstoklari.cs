using System;
using System.Collections.Generic;

namespace IlacTakip.Api.Entities;

public partial class Otomatstoklari
{
    public int Otomatid { get; set; }

    public int Partiid { get; set; }

    public int Miktar { get; set; }

    public int Rezervemiktar { get; set; }

    public int Kritikseviye { get; set; }

    public virtual Otomatlar Otomat { get; set; } = null!;

    public virtual Partiler Parti { get; set; } = null!;
}
